// Managed boundary fakes for the real condition's policy/clone/lifetime tests.
// These do not emulate or prove native vtable dispatch; the live startup probe does that.
namespace Il2CppInterop.Runtime.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HideFromIl2CppAttribute : Attribute { }
}
namespace UnityEngine
{
    public class ScriptableObject
    {
        public static T CreateInstance<T>() where T : ScriptableObject =>
            (T)Activator.CreateInstance(typeof(T), new IntPtr(1))!;
    }
}
namespace Il2CppFishNet.Connection
{
    public sealed class NetworkConnection
    {
        public Func<bool> ReadLocal { get; set; } = () => false;
        public Func<IntPtr> ReadPointer { get; set; } = () => new IntPtr(27);
        public bool IsLocalClient => ReadLocal();
        public IntPtr Pointer => ReadPointer();
    }
}
namespace Il2CppFishNet.Object
{
    public sealed class NetworkObject { }
}
namespace Il2CppFishNet.Observing
{
    public enum ObserverConditionType : byte { Normal = 1, Timed = 2 }
    public abstract class ObserverCondition : UnityEngine.ScriptableObject
    {
        protected ObserverCondition(IntPtr pointer) { }
        public Object.NetworkObject? NetworkObject { get; set; }
        public bool _isEnabled { get; set; }
        public abstract bool ConditionMet(Connection.NetworkConnection connection, bool currentlyAdded, out bool notProcessed);
        public abstract ObserverCondition Clone();
        public virtual ObserverConditionType GetConditionType() => ObserverConditionType.Timed;
        public virtual void Initialize(Object.NetworkObject networkObject) { }
        public virtual void Deinitialize(bool destroyed) { }
    }
}
