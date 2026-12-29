// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("1.5.3.0")]
namespace Il2CppInterop.Runtime
{
    public static class IL2CPP
    {
        public static extern global::System.IntPtr il2cpp_object_new(global::System.IntPtr klass);
        public static extern global::System.IntPtr il2cpp_value_box(global::System.IntPtr klass, global::System.IntPtr data);
    }
    public static class Il2CppClassPointerStore<T>
    {
        public static global::System.IntPtr NativeClassPtr;
    }
}
namespace Il2CppInterop.Runtime.InteropTypes
{
    public class Il2CppObjectBase
    {
        public extern T TryCast<T>();
        public extern global::System.IntPtr Pointer { get; }
    }
}
namespace Il2CppInterop.Runtime.InteropTypes.Arrays
{
    public class Il2CppArrayBase : global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
    }
    public class Il2CppArrayBase<T> : global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase
    {
        public extern int Length { get; }
        public virtual extern T this[int index] { get; set; }
    }
    public class Il2CppReferenceArray<T> : global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<T>
    {
    }
    public class Il2CppStringArray : global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<string>
    {
        public extern Il2CppStringArray(string[] arr);
    }
    public class Il2CppStructArray<T> : global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<T>
    {
        public extern Il2CppStructArray(long size);
    }
}
