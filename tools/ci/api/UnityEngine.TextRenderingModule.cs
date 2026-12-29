// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("0.0.0.0")]
namespace UnityEngine
{
    public sealed class Font : global::UnityEngine.Object
    {
        public extern Font(global::System.IntPtr pointer);
        public extern bool HasCharacter(char c);
        public static extern void Internal_CreateDynamicFont(global::UnityEngine.Font self, global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray _names, int size);
    }
    public enum FontStyle : int
    {
        Bold = 1,
    }
    public enum TextAnchor : int
    {
        MiddleCenter = 4,
        MiddleLeft = 3,
    }
}
