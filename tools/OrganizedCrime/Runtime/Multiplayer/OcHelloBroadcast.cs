using Il2CppFishNet.Broadcast;
using Il2CppFishNet.Serializing;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;

namespace OrganizedCrime.Runtime.Multiplayer;

// Deliberately distinct simple names: FishNet hashes broadcast type names.
// Explicit guarded registration, never Melon auto-registration during construction.
public sealed class OrganizedCrimeOcHelloBroadcastV1 : Il2CppSystem.Object
{
    public OrganizedCrimeOcHelloBroadcastV1(IntPtr pointer) : base(pointer) { }
    public OrganizedCrimeOcHelloBroadcastV1() : base(ClassInjector.DerivedConstructorPointer<OrganizedCrimeOcHelloBroadcastV1>())
    { ClassInjector.DerivedConstructorBody(this); }
}
public sealed class OrganizedCrimeOcRejectBroadcastV1 : Il2CppSystem.Object
{
    public OrganizedCrimeOcRejectBroadcastV1(IntPtr pointer) : base(pointer) { }
    public OrganizedCrimeOcRejectBroadcastV1() : base(ClassInjector.DerivedConstructorPointer<OrganizedCrimeOcRejectBroadcastV1>())
    { ClassInjector.DerivedConstructorBody(this); }
}

internal static class OcHelloBroadcast
{
    // Synchronous serializer bridge, as in the installed S1API precedent. No
    // managed instance fields are expected to survive a native wrapper roundtrip.
    [ThreadStatic] private static byte[]? _outgoing;
    [ThreadStatic] private static byte[]? _hello;
    [ThreadStatic] private static byte[]? _reject;
    private static Il2CppSystem.Action<Writer, OrganizedCrimeOcHelloBroadcastV1>? _helloWriter;
    private static Il2CppSystem.Func<Reader, OrganizedCrimeOcHelloBroadcastV1>? _helloReader;
    private static Il2CppSystem.Action<Writer, OrganizedCrimeOcRejectBroadcastV1>? _rejectWriter;
    private static Il2CppSystem.Func<Reader, OrganizedCrimeOcRejectBroadcastV1>? _rejectReader;

    internal static void Register()
    {
        var options = new RegisterTypeOptions { Interfaces = new[] { typeof(IBroadcast) } };
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<OrganizedCrimeOcHelloBroadcastV1>())
            ClassInjector.RegisterTypeInIl2Cpp<OrganizedCrimeOcHelloBroadcastV1>(options);
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<OrganizedCrimeOcRejectBroadcastV1>())
            ClassInjector.RegisterTypeInIl2Cpp<OrganizedCrimeOcRejectBroadcastV1>(options);
        _helloWriter = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<Writer, OrganizedCrimeOcHelloBroadcastV1>>(new Action<Writer, OrganizedCrimeOcHelloBroadcastV1>((w, _) => Write(w)));
        _helloReader = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<Reader, OrganizedCrimeOcHelloBroadcastV1>>(new Func<Reader, OrganizedCrimeOcHelloBroadcastV1>(r => { _hello = Read(r, 256); return new(); }));
        _rejectWriter = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<Writer, OrganizedCrimeOcRejectBroadcastV1>>(new Action<Writer, OrganizedCrimeOcRejectBroadcastV1>((w, _) => Write(w)));
        _rejectReader = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<Reader, OrganizedCrimeOcRejectBroadcastV1>>(new Func<Reader, OrganizedCrimeOcRejectBroadcastV1>(r => { _reject = Read(r, 65); return new(); }));
        GenericWriter<OrganizedCrimeOcHelloBroadcastV1>.Write = _helloWriter;
        GenericReader<OrganizedCrimeOcHelloBroadcastV1>.Read = _helloReader;
        GenericWriter<OrganizedCrimeOcRejectBroadcastV1>.Write = _rejectWriter;
        GenericReader<OrganizedCrimeOcRejectBroadcastV1>.Read = _rejectReader;
    }

    internal static void Send(byte[] frame, Action broadcast)
    {
        var previous = _outgoing;
        _outgoing = frame;
        try { broadcast(); } finally { _outgoing = previous; }
    }
    internal static byte[] TakeHello() { var frame = _hello; _hello = null; return frame ?? Array.Empty<byte>(); }
    internal static byte[] TakeReject() { var frame = _reject; _reject = null; return frame ?? Array.Empty<byte>(); }
    private static void Write(Writer writer)
    {
        var frame = _outgoing ?? Array.Empty<byte>();
        OcBroadcastCodec.Write(frame, writer.WriteByte);
    }
    private static byte[] Read(Reader reader, int max)
    {
        return OcBroadcastCodec.Read(() => reader.Remaining, reader.ReadByte, max);
    }
}
