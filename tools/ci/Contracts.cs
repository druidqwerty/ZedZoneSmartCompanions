// Local: bind the mod against installed dependencies. Public: emit metadata only from declarations.
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using static Microsoft.CodeAnalysis.CSharp.SymbolDisplay;

var (mode, src, contracts, refs, framework) = (args[0], args[1], args[2], args[3], args[4]);
var libraries = Directory.GetFiles(framework, "*.dll").Select(p => MetadataReference.CreateFromFile(p)).ToList();
var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, deterministic: true, optimizationLevel: OptimizationLevel.Release);
if (mode == "emit")
{
    Directory.CreateDirectory(refs);
    var pending = Directory.GetFiles(contracts, "*.cs").Order(StringComparer.Ordinal).ToList();
    while (pending.Count != 0)
    {
        int before = pending.Count;
        var errors = new List<Diagnostic>();
        foreach (var path in pending.ToArray())
        {
            var name = Path.GetFileNameWithoutExtension(path);
            var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path);
            if (tree.GetRoot().DescendantNodes().Any(n => n is BlockSyntax or ArrowExpressionClauseSyntax or GlobalStatementSyntax))
                throw new InvalidDataException($"Expected only declarations in {name}");
            var c = CSharpCompilation.Create(name, [tree], libraries, options);
            using var image = new MemoryStream();
            var result = c.Emit(image, options: new EmitOptions(metadataOnly: true, includePrivateMembers: false));
            if (!result.Success) { errors.AddRange(result.Diagnostics.Where(x => x.Severity == DiagnosticSeverity.Error)); continue; }
            var dll = Path.Combine(refs, name + ".dll");
            File.WriteAllBytes(dll, image.ToArray());
            libraries.Add(MetadataReference.CreateFromFile(dll));
            pending.Remove(path);
        }
        if (before == pending.Count) throw new Exception(string.Join("\n", errors.GroupBy(e => (e.Location.SourceTree?.FilePath,e.Id)).Select(g => g.First()).Take(30)));
    }
    return;
}
if (mode != "extract") throw new ArgumentException(mode);
var names = new HashSet<string>();
foreach (var item in XDocument.Load(Path.Combine(src, "SmartCompanions.csproj")).Descendants("Reference"))
{
    string name = item.Attribute("Include").Value;
    names.Add(name);
    string folder = item.Element("HintPath").Value.StartsWith("$(InteropDir)") ? "interop" : "core";
    libraries.Add(MetadataReference.CreateFromFile(Path.Combine(refs, folder, name + ".dll")));
}
var trees = Directory.GetFiles(src, "*.cs").Order(StringComparer.Ordinal).Select(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), path: p));
var mod = CSharpCompilation.Create("SmartCompanions", trees, libraries, options);
var diagnostics = mod.GetDiagnostics().Where(x => x.Severity == DiagnosticSeverity.Error).ToList();
if (diagnostics.Count > 0) throw new Exception(string.Join("\n", diagnostics.Take(12)));
var types = new Dictionary<INamedTypeSymbol, HashSet<ISymbol>>(SymbolEqualityComparer.Default);
void Type(ITypeSymbol type)
{
    if (type is IArrayTypeSymbol a) Type(a.ElementType);
    if (type is IPointerTypeSymbol p) Type(p.PointedAtType);
    if (type is not INamedTypeSymbol t) return;
    foreach (var arg in t.TypeArguments) Type(arg);
    t = t.OriginalDefinition;
    if (!names.Contains(t.ContainingAssembly?.Name) || !types.TryAdd(t, new(SymbolEqualityComparer.Default))) return;
    Type(t.ContainingType);
    Type(t.BaseType);
    if (t.TypeKind == TypeKind.Delegate) Member(t.DelegateInvokeMethod);
}
var reads = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
var writes = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
void Member(ISymbol symbol, ExpressionSyntax use = null)
{
    if (symbol is IMethodSymbol { MethodKind: MethodKind.BuiltinOperator }) return;
    if (symbol is ITypeSymbol type) { Type(type); return; }
    if (symbol is IMethodSymbol { ReducedFrom: {} reduced }) symbol = reduced;
    if (symbol is IMethodSymbol { AssociatedSymbol: {} associated }) symbol = associated;
    // Virtual calls are encoded against the original slot, not the derived declaration.
    while (symbol is IPropertySymbol { OverriddenProperty: {} baseProp }) symbol = baseProp;
    while (symbol is IMethodSymbol { OverriddenMethod: {} baseMethod }) symbol = baseMethod;
    if (symbol?.ContainingType is not {} owner || !names.Contains(owner.ContainingAssembly.Name)) return;
    Type(owner);
    symbol = symbol.OriginalDefinition;
    if (symbol is IPropertySymbol)
    {
        if (use?.Parent is MemberAccessExpressionSyntax access && access.Name == use) use = access;
        var assignment = use?.Parent as AssignmentExpressionSyntax;
        bool target = assignment != null && assignment.Left == use;
        if (!target || !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)) reads.Add(symbol);
        if (target || use?.Parent is PostfixUnaryExpressionSyntax || use?.Parent is PrefixUnaryExpressionSyntax prefix &&
            (prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression))) writes.Add(symbol);
    }
    if (!types[owner.OriginalDefinition].Add(symbol)) return;
    switch (symbol)
    {
        case IMethodSymbol m: Type(m.ReturnType); foreach (var p in m.Parameters) Type(p.Type); break;
        case IPropertySymbol prop: Type(prop.Type); foreach (var p in prop.Parameters) Type(p.Type); break;
        case IFieldSymbol field: Type(field.Type); break;
        default: throw new Exception($"Unexpected {symbol.Kind}: {symbol}");
    }
}
foreach (var tree in mod.SyntaxTrees)
{
    var model = mod.GetSemanticModel(tree);
    foreach (var n in tree.GetRoot().DescendantNodes())
    {
        if (n is ExpressionSyntax e)
        {
            var binding = model.GetSymbolInfo(e);
            Member(binding.Symbol, e);
            // nameof(method group) only needs one visible overload, never the entire group.
            if (binding.Symbol == null && e.Parent is ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } })
                Member(binding.CandidateSymbols.FirstOrDefault());
            Member(model.GetConversion(e).MethodSymbol);
            if (e is InvocationExpressionSyntax && binding.Symbol is IMethodSymbol called && names.Contains(called.ContainingAssembly?.Name) && model.GetOperation(e) is {} call)
            {
                foreach (var op in Microsoft.CodeAnalysis.Operations.OperationExtensions.Descendants(call).Where(o => o.IsImplicit))
                {
                    if (op is Microsoft.CodeAnalysis.Operations.IObjectCreationOperation creation) Member(creation.Constructor);
                    if (op is Microsoft.CodeAnalysis.Operations.IInvocationOperation invocation) Member(invocation.TargetMethod);
                }
            }
        }
        if (n is ConstructorInitializerSyntax init) Member(model.GetSymbolInfo(init).Symbol);
        if (n is AttributeSyntax attr) Member(model.GetSymbolInfo(attr).Symbol);
        if (n is MethodDeclarationSyntax method) Member(model.GetDeclaredSymbol(method)?.OverriddenMethod);
        if (n is ForEachStatementSyntax loop)
        {
            var info = model.GetForEachStatementInfo(loop);
            Member(info.GetEnumeratorMethod); Member(info.MoveNextMethod); Member(info.CurrentProperty);
        }
        if (n is ClassDeclarationSyntax cls && !cls.Members.OfType<ConstructorDeclarationSyntax>().Any(x => x.Initializer != null) && model.GetDeclaredSymbol(cls)?.BaseType is {} b)
            Member(b.InstanceConstructors.FirstOrDefault(x => x.Parameters.IsEmpty));
    }
}
string Id(string s) => SyntaxFacts.GetKeywordKind(s) != SyntaxKind.None ? "@" + s : s;
string Show(ITypeSymbol t) => t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
string Literal(ITypeSymbol type, object value) => value == null ? "default" : (type.TypeKind == TypeKind.Enum ? "(" + Show(type) + ")" : "") + FormatPrimitive(value, true, false) + (value is float ? "f" : "");
string Param(IParameterSymbol p) => (p.IsParams ? "params " : p.RefKind == RefKind.Ref ? "ref " : p.RefKind == RefKind.Out ? "out " : "") + Show(p.Type) + " " + Id(p.Name) + (p.HasExplicitDefaultValue ? " = " + Literal(p.Type, p.ExplicitDefaultValue) : "");
string Generic(IEnumerable<ITypeParameterSymbol> args) => !args.Any() ? "" : "<" + string.Join(", ", args.Select(x => Id(x.Name))) + ">";
string Render(ISymbol s)
{
    string head = "public " + (s.IsStatic ? "static " : !s.ContainingType.IsSealed && (s.IsVirtual || s.IsAbstract || s.IsOverride) ? "virtual " : "");
    string id = Id(s.Name);
    if (s is IMethodSymbol m)
    {
        string args = "(" + (m.IsExtensionMethod ? "this " : "") + string.Join(", ", m.Parameters.Select(Param)) + ");";
        if (m.MethodKind == MethodKind.Constructor) return head + "extern " + Id(m.ContainingType.Name) + args;
        if (m.MethodKind == MethodKind.Conversion) return head + "extern " + (m.Name == "op_Implicit" ? "implicit" : "explicit") + " operator " + Show(m.ReturnType) + args;
        if (m.MethodKind == MethodKind.UserDefinedOperator) id = "operator " + m.ToDisplayString().Split("operator ").Last().Split('(')[0];
        return head + "extern " + Show(m.ReturnType) + " " + id + Generic(m.TypeParameters) + args;
    }
    if (s is IPropertySymbol p)
    {
        if (p.IsIndexer) id = "this[" + string.Join(", ", p.Parameters.Select(Param)) + "]";
        return head + "extern " + Show(p.Type) + " " + id + " { " + (reads.Contains(p) ? "get; " : "") + (writes.Contains(p) ? "set; " : "") + "}";
    }
    if (s is IFieldSymbol f)
    {
        if (f.ContainingType.TypeKind == TypeKind.Enum) return id + " = " + FormatPrimitive(f.ConstantValue, true, false) + ",";
        if (f.IsConst) return "public const " + Show(f.Type) + " " + id + " = " + Literal(f.Type, f.ConstantValue) + ";";
        return head + Show(f.Type) + " " + id + ";";
    }
    throw new Exception(s.ToString());
}
void WriteType(INamedTypeSymbol t, string indent, TextWriter output)
{
    string name = Id(t.Name) + Generic(t.TypeParameters);
    if (t.DelegateInvokeMethod is {} invoke)
    {
        output.WriteLine(indent + "public delegate " + Show(invoke.ReturnType) + " " + name + "(" + string.Join(", ", invoke.Parameters.Select(Param)) + ");");
        return;
    }
    if (t.GetAttributes().Any(a => a.AttributeClass?.ToString() == "System.Runtime.CompilerServices.InterpolatedStringHandlerAttribute"))
        output.WriteLine(indent + "[global::System.Runtime.CompilerServices.InterpolatedStringHandler]");
    string kind = t.IsStatic ? "static class" : t.IsSealed && t.TypeKind == TypeKind.Class ? "sealed class" : t.TypeKind.ToString().ToLowerInvariant();
    string parent = t.EnumUnderlyingType != null ? " : " + Show(t.EnumUnderlyingType) : !t.IsStatic && t.TypeKind == TypeKind.Class && t.BaseType?.SpecialType != SpecialType.System_Object ? " : " + Show(t.BaseType) : "";
    output.WriteLine($"{indent}public {kind} {name}{parent}\n{indent}{{");
    foreach (var line in types[t].Select(Render).Order(StringComparer.Ordinal)) output.WriteLine(indent + "    " + line);
    foreach (var child in types.Keys.Where(c => t.Equals(c.ContainingType, SymbolEqualityComparer.Default)).OrderBy(c => c.MetadataName, StringComparer.Ordinal)) WriteType(child, indent + "    ", output);
    output.WriteLine(indent + "}");
}
Directory.CreateDirectory(contracts);
foreach (var group in types.Keys.Where(t => t.ContainingType == null).GroupBy(t => t.ContainingAssembly.Identity))
{
    using var output = new StreamWriter(Path.Combine(contracts, group.Key.Name + ".cs")) { NewLine = "\n" };
    output.WriteLine("// Generated compile-time declarations only; not a runtime library.");
    output.WriteLine($"[assembly: System.Reflection.AssemblyVersion(\"{group.Key.Version}\")]");
    foreach (var ns in group.GroupBy(t => t.ContainingNamespace.IsGlobalNamespace ? "" : t.ContainingNamespace.ToDisplayString()).OrderBy(g => g.Key, StringComparer.Ordinal))
    {
        if (ns.Key != "") output.WriteLine("namespace " + ns.Key + "\n{");
        foreach (var t in ns.OrderBy(t => t.MetadataName, StringComparer.Ordinal)) WriteType(t, ns.Key == "" ? "" : "    ", output);
        if (ns.Key != "") output.WriteLine("}");
    }
}
Console.WriteLine($"{types.Count} types, {types.Values.Sum(x => x.Count)} symbols");
