// Native connection reads for the production classifier and session tests.
namespace Il2CppFishNet.Connection
{
    public sealed partial class NetworkConnection
    {
        public Func<bool> ReadLocal { get; set; } = () => false;
        public Func<IntPtr> ReadPointer { get; set; } = () => new IntPtr(27);
        public bool IsLocalClient => ReadLocal();
        public IntPtr Pointer => ReadPointer();
    }
}
