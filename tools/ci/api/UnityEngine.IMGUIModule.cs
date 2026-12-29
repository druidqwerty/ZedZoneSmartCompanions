// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("0.0.0.0")]
namespace UnityEngine
{
    public sealed class Event : global::Il2CppSystem.Object
    {
        public extern global::UnityEngine.EventType rawType { get; }
        public extern global::UnityEngine.EventType type { get; }
        public extern global::UnityEngine.Vector2 delta { get; }
        public extern global::UnityEngine.Vector2 mousePosition { get; }
        public extern int button { get; }
        public extern void Use();
        public static extern global::UnityEngine.Event current { get; }
    }
    public enum EventType : int
    {
        MouseDown = 0,
        MouseDrag = 3,
        MouseUp = 1,
        Repaint = 7,
        ScrollWheel = 6,
    }
    public class GUI : global::Il2CppSystem.Object
    {
        public static extern bool Button(global::UnityEngine.Rect position, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle style);
        public static extern bool Button(global::UnityEngine.Rect position, string text, global::UnityEngine.GUIStyle style);
        public static extern bool enabled { get; set; }
        public static extern global::UnityEngine.Color backgroundColor { get; set; }
        public static extern global::UnityEngine.Color color { get; set; }
        public static extern global::UnityEngine.Color contentColor { get; set; }
        public static extern global::UnityEngine.GUISkin skin { get; }
        public static extern global::UnityEngine.Matrix4x4 matrix { get; set; }
        public static extern string tooltip { get; set; }
        public static extern void BeginGroup(global::UnityEngine.Rect position, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle style);
        public static extern void Box(global::UnityEngine.Rect position, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle style);
        public static extern void Box(global::UnityEngine.Rect position, string text, global::UnityEngine.GUIStyle style);
        public static extern void EndGroup();
        public static extern void Label(global::UnityEngine.Rect position, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle style);
        public static extern void Label(global::UnityEngine.Rect position, string text, global::UnityEngine.GUIStyle style);
    }
    public class GUIContent : global::Il2CppSystem.Object
    {
        public extern GUIContent(string text);
        public extern GUIContent(string text, global::UnityEngine.Texture image, string tooltip);
        public static extern global::UnityEngine.GUIContent none { get; }
    }
    public sealed class GUISkin : global::UnityEngine.ScriptableObject
    {
        public extern global::UnityEngine.Font font { get; }
        public extern global::UnityEngine.GUIStyle box { get; }
        public extern global::UnityEngine.GUIStyle button { get; }
        public extern global::UnityEngine.GUIStyle label { get; }
    }
    public sealed class GUIStyle : global::Il2CppSystem.Object
    {
        public extern GUIStyle(global::UnityEngine.GUIStyle other);
        public extern bool wordWrap { get; set; }
        public extern float CalcHeight(global::UnityEngine.GUIContent content, float width);
        public extern global::UnityEngine.Font font { set; }
        public extern global::UnityEngine.FontStyle fontStyle { set; }
        public extern global::UnityEngine.GUIStyleState active { get; }
        public extern global::UnityEngine.GUIStyleState hover { get; }
        public extern global::UnityEngine.GUIStyleState normal { get; }
        public extern global::UnityEngine.RectOffset padding { set; }
        public extern global::UnityEngine.TextAnchor alignment { set; }
        public extern global::UnityEngine.TextClipping clipping { set; }
        public extern global::UnityEngine.Vector2 CalcSize(global::UnityEngine.GUIContent content);
        public extern int fontSize { set; }
        public static extern global::UnityEngine.GUIStyle none { get; }
    }
    public sealed class GUIStyleState : global::Il2CppSystem.Object
    {
        public extern global::UnityEngine.Color textColor { set; }
        public extern global::UnityEngine.Texture2D background { set; }
    }
    public class GUIUtility : global::Il2CppSystem.Object
    {
        public static extern int keyboardControl { get; }
        public static extern string systemCopyBuffer { set; }
    }
    public enum TextClipping : int
    {
        Clip = 1,
    }
}
