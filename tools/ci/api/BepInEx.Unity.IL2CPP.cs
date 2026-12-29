// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("6.0.0.0")]
namespace BepInEx.Unity.IL2CPP
{
    public class BasePlugin
    {
        public extern BasePlugin();
        public extern T AddComponent<T>();
        public extern global::BepInEx.Logging.ManualLogSource Log { get; }
        public virtual extern void Load();
    }
    public class IL2CPPChainloader : global::BepInEx.Bootstrap.BaseChainloader<global::BepInEx.Unity.IL2CPP.BasePlugin>
    {
        public static extern global::BepInEx.Unity.IL2CPP.IL2CPPChainloader Instance { get; }
    }
}
