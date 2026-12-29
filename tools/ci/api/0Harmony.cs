// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("2.10.2.0")]
namespace HarmonyLib
{
    public static class AccessTools
    {
        public static extern global::System.Reflection.ConstructorInfo Constructor(global::System.Type type, global::System.Type[] parameters = default, bool searchForStatic = false);
        public static extern global::System.Reflection.ConstructorInfo DeclaredConstructor(global::System.Type type, global::System.Type[] parameters = default, bool searchForStatic = false);
        public static extern global::System.Reflection.MethodInfo DeclaredMethod(global::System.Type type, string name, global::System.Type[] parameters = default, global::System.Type[] generics = default);
        public static extern global::System.Reflection.MethodInfo DeclaredPropertyGetter(global::System.Type type, string name);
        public static extern global::System.Reflection.MethodInfo DeclaredPropertySetter(global::System.Type type, string name);
        public static extern global::System.Reflection.MethodInfo EnumeratorMoveNext(global::System.Reflection.MethodBase enumerator);
        public static extern global::System.Reflection.MethodInfo Method(global::System.Type type, string name, global::System.Type[] parameters = default, global::System.Type[] generics = default);
        public static extern global::System.Reflection.MethodInfo PropertyGetter(global::System.Type type, string name);
        public static extern global::System.Reflection.MethodInfo PropertySetter(global::System.Type type, string name);
        public static extern global::System.Reflection.PropertyInfo DeclaredProperty(global::System.Type type, string name);
        public static extern global::System.Reflection.PropertyInfo Property(global::System.Type type, string name);
    }
    public class Harmony
    {
        public extern Harmony(string id);
        public extern global::HarmonyLib.PatchClassProcessor CreateClassProcessor(global::System.Type type);
        public extern global::HarmonyLib.PatchProcessor CreateProcessor(global::System.Reflection.MethodBase original);
        public extern global::HarmonyLib.ReversePatcher CreateReversePatcher(global::System.Reflection.MethodBase original, global::HarmonyLib.HarmonyMethod standin);
        public extern global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodBase> GetPatchedMethods();
    }
    public class HarmonyAttribute : global::System.Attribute
    {
    }
    public class HarmonyFinalizer : global::System.Attribute
    {
        public extern HarmonyFinalizer();
    }
    public class HarmonyILManipulator : global::System.Attribute
    {
    }
    public class HarmonyMethod
    {
        public bool? debug;
        public extern HarmonyMethod();
        public extern HarmonyMethod(global::System.Reflection.MethodInfo method);
        public global::HarmonyLib.MethodType? methodType;
        public global::System.Type declaringType;
        public global::System.Type[] argumentTypes;
        public int priority;
        public static extern global::HarmonyLib.HarmonyMethod Merge(global::System.Collections.Generic.List<global::HarmonyLib.HarmonyMethod> attributes);
        public string methodName;
        public string[] after;
        public string[] before;
    }
    public static class HarmonyMethodExtensions
    {
        public static extern global::System.Collections.Generic.List<global::HarmonyLib.HarmonyMethod> GetFromMethod(global::System.Reflection.MethodBase method);
        public static extern global::System.Collections.Generic.List<global::HarmonyLib.HarmonyMethod> GetFromType(global::System.Type type);
    }
    public class HarmonyPatch : global::HarmonyLib.HarmonyAttribute
    {
        public extern HarmonyPatch();
        public extern HarmonyPatch(global::System.Type declaringType, string methodName);
        public extern HarmonyPatch(global::System.Type declaringType, string methodName, global::HarmonyLib.MethodType methodType);
        public extern HarmonyPatch(global::System.Type declaringType, string methodName, params global::System.Type[] argumentTypes);
    }
    public class HarmonyPatchAll : global::HarmonyLib.HarmonyAttribute
    {
    }
    public class HarmonyPostfix : global::System.Attribute
    {
        public extern HarmonyPostfix();
    }
    public class HarmonyPrefix : global::System.Attribute
    {
        public extern HarmonyPrefix();
    }
    public class HarmonyReversePatch : global::HarmonyLib.HarmonyAttribute
    {
    }
    public enum HarmonyReversePatchType : int
    {
    }
    public class HarmonyTargetMethod : global::System.Attribute
    {
    }
    public class HarmonyTargetMethods : global::System.Attribute
    {
    }
    public class HarmonyTranspiler : global::System.Attribute
    {
    }
    public enum MethodType : int
    {
        Constructor = 3,
        Enumerator = 5,
        Getter = 1,
        Normal = 0,
        Setter = 2,
        StaticConstructor = 4,
    }
    public class PatchClassProcessor
    {
        public extern global::System.Collections.Generic.List<global::System.Reflection.MethodInfo> Patch();
    }
    public class PatchProcessor
    {
        public extern global::HarmonyLib.PatchProcessor AddFinalizer(global::HarmonyLib.HarmonyMethod finalizer);
        public extern global::HarmonyLib.PatchProcessor AddILManipulator(global::HarmonyLib.HarmonyMethod ilmanipulator);
        public extern global::HarmonyLib.PatchProcessor AddPostfix(global::HarmonyLib.HarmonyMethod postfix);
        public extern global::HarmonyLib.PatchProcessor AddPrefix(global::HarmonyLib.HarmonyMethod prefix);
        public extern global::HarmonyLib.PatchProcessor AddTranspiler(global::HarmonyLib.HarmonyMethod transpiler);
        public extern global::System.Reflection.MethodInfo Patch();
    }
    public class ReversePatcher
    {
        public extern global::System.Reflection.MethodInfo Patch(global::HarmonyLib.HarmonyReversePatchType type = (global::HarmonyLib.HarmonyReversePatchType)0);
    }
}
