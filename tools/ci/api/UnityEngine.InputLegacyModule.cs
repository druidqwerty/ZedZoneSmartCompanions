// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("0.0.0.0")]
namespace UnityEngine
{
    public class Input : global::Il2CppSystem.Object
    {
        public static extern bool GetKey(global::UnityEngine.KeyCode key);
        public static extern bool GetKeyDown(global::UnityEngine.KeyCode key);
        public static extern bool GetMouseButton(int button);
        public static extern bool anyKeyDown { get; }
        public static extern global::UnityEngine.Vector3 mousePosition { get; }
    }
}
