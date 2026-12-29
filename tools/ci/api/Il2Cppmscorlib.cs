// Generated compile-time declarations only; not a runtime library.
[assembly: System.Reflection.AssemblyVersion("4.0.0.0")]
namespace Il2CppSystem
{
    public sealed class Action : global::Il2CppSystem.MulticastDelegate
    {
    }
    public class Delegate : global::Il2CppSystem.Object
    {
    }
    public sealed class Func<TResult> : global::Il2CppSystem.MulticastDelegate
    {
    }
    public class MulticastDelegate : global::Il2CppSystem.Delegate
    {
    }
    public class Object : global::Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public extern Object(global::System.IntPtr pointer);
        public extern global::Il2CppSystem.Type GetIl2CppType();
    }
    public class Type : global::Il2CppSystem.Reflection.MemberInfo
    {
    }
    public sealed class ValueTuple<T1, T2> : global::Il2CppSystem.ValueType
    {
    }
    public class ValueType : global::Il2CppSystem.Object
    {
    }
}
namespace Il2CppSystem.Collections.Generic
{
    public class Dictionary<TKey, TValue> : global::Il2CppSystem.Object
    {
        public extern global::Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue>.Enumerator GetEnumerator();
        public virtual extern bool ContainsKey(TKey key);
        public virtual extern bool Remove(TKey key);
        public virtual extern bool TryGetValue(TKey key, out TValue value);
        public virtual extern int Count { get; }
        public sealed class Enumerator : global::Il2CppSystem.ValueType
        {
            public extern bool MoveNext();
            public extern global::Il2CppSystem.Collections.Generic.KeyValuePair<TKey, TValue> Current { get; }
        }
    }
    public sealed class KeyValuePair<TKey, TValue> : global::Il2CppSystem.ValueType
    {
        public extern TKey Key { get; }
        public extern TValue Value { get; }
    }
    public class List<T> : global::Il2CppSystem.Object
    {
        public extern List();
        public extern global::Il2CppSystem.Collections.Generic.List<T>.Enumerator GetEnumerator();
        public virtual extern T this[int index] { get; }
        public virtual extern bool Contains(T item);
        public virtual extern int Count { get; }
        public virtual extern void Add(T item);
        public virtual extern void RemoveAt(int index);
        public sealed class Enumerator : global::Il2CppSystem.ValueType
        {
            public extern T Current { get; }
            public extern bool MoveNext();
        }
    }
}
namespace Il2CppSystem.Reflection
{
    public class MemberInfo : global::Il2CppSystem.Object
    {
        public virtual extern string Name { get; }
    }
}
