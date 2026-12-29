// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("0.0.0.0")]
namespace UnityEngine
{
    public class Application : global::Il2CppSystem.Object
    {
        public static extern bool isBatchMode { get; }
        public static extern global::UnityEngine.SystemLanguage systemLanguage { get; }
        public static extern string unityVersion { get; }
    }
    public class Behaviour : global::UnityEngine.Component
    {
        public extern bool enabled { get; }
    }
    public sealed class Camera : global::UnityEngine.Behaviour
    {
        public extern global::UnityEngine.Vector3 ScreenToWorldPoint(global::UnityEngine.Vector3 position);
        public static extern global::UnityEngine.Camera main { get; }
    }
    public struct Color
    {
        public extern Color(float r, float g, float b);
        public extern Color(float r, float g, float b, float a);
        public static extern global::UnityEngine.Color white { get; }
    }
    public class Component : global::UnityEngine.Object
    {
        public extern T GetComponent<T>();
        public extern T GetComponentInChildren<T>();
        public extern global::UnityEngine.GameObject gameObject { get; }
        public extern global::UnityEngine.Transform transform { get; }
    }
    public class Cursor : global::Il2CppSystem.Object
    {
        public static extern bool visible { get; set; }
        public static extern global::UnityEngine.CursorLockMode lockState { get; set; }
    }
    public enum CursorLockMode : int
    {
        Confined = 2,
        Locked = 1,
        None = 0,
    }
    public sealed class GameObject : global::UnityEngine.Object
    {
        public extern bool activeInHierarchy { get; }
        public extern bool activeSelf { get; }
        public extern void SetActive(bool value);
    }
    public enum HideFlags : int
    {
        HideAndDontSave = 61,
    }
    public enum KeyCode : int
    {
        Backspace = 8,
        Delete = 127,
        Escape = 27,
        LeftAlt = 308,
        LeftControl = 306,
        LeftShift = 304,
        None = 0,
        RightAlt = 307,
        RightControl = 305,
        RightShift = 303,
    }
    public struct LayerMask
    {
        public static extern implicit operator int(global::UnityEngine.LayerMask mask);
    }
    public struct Mathf
    {
        public const float Deg2Rad = 0.017453292f;
        public const float PI = 3.1415927f;
        public static extern bool Approximately(float a, float b);
        public static extern float Abs(float f);
        public static extern float Atan2(float y, float x);
        public static extern float Clamp(float value, float min, float max);
        public static extern float Clamp01(float value);
        public static extern float Cos(float f);
        public static extern float Lerp(float a, float b, float t);
        public static extern float Max(float a, float b);
        public static extern float Min(float a, float b);
        public static extern float Sin(float f);
        public static extern float Sqrt(float f);
        public static extern int Clamp(int value, int min, int max);
        public static extern int FloorToInt(float f);
        public static extern int Max(int a, int b);
        public static extern int Min(int a, int b);
        public static extern int RoundToInt(float f);
    }
    public struct Matrix4x4
    {
        public static extern global::UnityEngine.Matrix4x4 Scale(global::UnityEngine.Vector3 vector);
    }
    public class MonoBehaviour : global::UnityEngine.Behaviour
    {
        public extern MonoBehaviour(global::System.IntPtr pointer);
    }
    public class Object : global::Il2CppSystem.Object
    {
        public extern global::UnityEngine.HideFlags hideFlags { set; }
        public extern int GetInstanceID();
        public extern string name { get; }
        public static extern bool operator !=(global::UnityEngine.Object x, global::UnityEngine.Object y);
        public static extern bool operator ==(global::UnityEngine.Object x, global::UnityEngine.Object y);
        public static extern global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<T> FindObjectsOfType<T>();
        public static extern implicit operator bool(global::UnityEngine.Object exists);
        public static extern void Destroy(global::UnityEngine.Object obj);
    }
    public static class Random
    {
        public static extern float value { get; }
    }
    public struct Rect
    {
        public extern Rect(float x, float y, float width, float height);
        public extern bool Contains(global::UnityEngine.Vector2 point);
        public extern float height { get; }
        public extern float width { get; set; }
        public extern float x { get; set; }
        public extern float xMax { get; }
        public extern float xMin { get; }
        public extern float y { get; set; }
        public extern float yMax { get; }
        public extern float yMin { get; }
        public static extern global::UnityEngine.Rect zero { get; }
    }
    public class RectOffset : global::Il2CppSystem.Object
    {
        public extern RectOffset(int left, int right, int top, int bottom);
    }
    public sealed class Screen : global::Il2CppSystem.Object
    {
        public static extern int height { get; }
        public static extern int width { get; }
    }
    public class ScriptableObject : global::UnityEngine.Object
    {
    }
    public enum SystemLanguage : int
    {
        Belarusian = 3,
        Chinese = 6,
        ChineseSimplified = 40,
        ChineseTraditional = 41,
        English = 10,
        Russian = 30,
        Ukrainian = 38,
    }
    public class Texture : global::UnityEngine.Object
    {
    }
    public sealed class Texture2D : global::UnityEngine.Texture
    {
        public extern Texture2D(int width, int height, global::UnityEngine.TextureFormat textureFormat, bool mipChain);
        public extern void Apply();
        public extern void SetPixels(global::Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<global::UnityEngine.Color> colors);
    }
    public enum TextureFormat : int
    {
        RGBA32 = 4,
    }
    public class Time : global::Il2CppSystem.Object
    {
        public static extern float realtimeSinceStartup { get; }
        public static extern float time { get; }
        public static extern float timeScale { get; }
        public static extern float unscaledTime { get; }
        public static extern int frameCount { get; }
    }
    public class Transform : global::UnityEngine.Component
    {
        public extern global::UnityEngine.Transform GetChild(int index);
        public extern global::UnityEngine.Vector3 position { get; }
        public extern global::UnityEngine.Vector3 right { get; }
        public extern int childCount { get; }
    }
    public struct Vector2
    {
        public extern Vector2(float x, float y);
        public extern float magnitude { get; }
        public extern float sqrMagnitude { get; }
        public extern global::UnityEngine.Vector2 normalized { get; }
        public extern void Normalize();
        public float x;
        public float y;
        public static extern float Distance(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b);
        public static extern float Dot(global::UnityEngine.Vector2 lhs, global::UnityEngine.Vector2 rhs);
        public static extern global::UnityEngine.Vector2 Lerp(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, float t);
        public static extern global::UnityEngine.Vector2 left { get; }
        public static extern global::UnityEngine.Vector2 operator *(global::UnityEngine.Vector2 a, float d);
        public static extern global::UnityEngine.Vector2 operator +(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b);
        public static extern global::UnityEngine.Vector2 operator -(global::UnityEngine.Vector2 a);
        public static extern global::UnityEngine.Vector2 operator -(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b);
        public static extern global::UnityEngine.Vector2 operator /(global::UnityEngine.Vector2 a, float d);
        public static extern global::UnityEngine.Vector2 right { get; }
        public static extern global::UnityEngine.Vector2 zero { get; }
        public static extern implicit operator global::UnityEngine.Vector2(global::UnityEngine.Vector3 v);
    }
    public struct Vector2Int
    {
        public extern int x { get; }
        public extern int y { get; }
    }
    public struct Vector3
    {
        public extern Vector3(float x, float y, float z);
        public extern float sqrMagnitude { get; }
        public float x;
        public float y;
        public float z;
        public static extern global::UnityEngine.Vector3 operator -(global::UnityEngine.Vector3 a, global::UnityEngine.Vector3 b);
    }
}
namespace UnityEngine.SceneManagement
{
    public struct Scene
    {
        public extern string name { get; }
    }
    public class SceneManager : global::Il2CppSystem.Object
    {
        public static extern global::UnityEngine.SceneManagement.Scene GetActiveScene();
    }
}
