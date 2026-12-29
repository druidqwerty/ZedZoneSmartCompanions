// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("6.0.0.0")]
namespace BepInEx
{
    public class BepInPlugin : global::System.Attribute
    {
        public extern BepInPlugin(string GUID, string Name, string Version);
        public extern string Name { get; }
    }
    public static class Paths
    {
        public static extern string ConfigPath { get; }
    }
    public class PluginInfo
    {
        public extern global::BepInEx.BepInPlugin Metadata { get; }
    }
}
namespace BepInEx.Bootstrap
{
    public class BaseChainloader<TPlugin>
    {
        public extern global::System.Collections.Generic.Dictionary<string, global::BepInEx.PluginInfo> Plugins { get; }
    }
}
namespace BepInEx.Core.Logging.Interpolation
{
    [global::System.Runtime.CompilerServices.InterpolatedStringHandler]
    public class BepInExInfoLogInterpolatedStringHandler : global::BepInEx.Core.Logging.Interpolation.BepInExLogInterpolatedStringHandler
    {
        public extern BepInExInfoLogInterpolatedStringHandler(int literalLength, int formattedCount, out bool isEnabled);
    }
    [global::System.Runtime.CompilerServices.InterpolatedStringHandler]
    public class BepInExLogInterpolatedStringHandler
    {
        public extern void AppendFormatted<T>(T t);
        public extern void AppendLiteral(string s);
    }
}
namespace BepInEx.Logging
{
    public class ManualLogSource
    {
        public extern void LogError(object data);
        public extern void LogInfo(global::BepInEx.Core.Logging.Interpolation.BepInExInfoLogInterpolatedStringHandler logHandler);
        public extern void LogInfo(object data);
        public extern void LogWarning(object data);
    }
}
