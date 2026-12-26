using Il2CppFishNet.Broadcast;
using Il2CppFishNet.Serializing;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;

namespace OrganizedCrime.Runtime.Multiplayer;

// FishNet hashes broadcast type names, so these names have to be unlike anyone else's. They are
// registered explicitly before use, because MelonLoader would otherwise register them mid-construction.
public sealed class OrganizedCrimeOcHelloBroadcastV1 : Il2CppSystem.Object
{
    public OrganizedCrimeOcHelloBroadcastV1(IntPtr pointer) : base(pointer) { }
    public OrganizedCrimeOcHelloBroadcastV1() : base(OcHelloBroadcast.HelloConstructorPointer())
    { ClassInjector.DerivedConstructorBody(this); }
}
public sealed class OrganizedCrimeOcRejectBroadcastV1 : Il2CppSystem.Object
{
    public OrganizedCrimeOcRejectBroadcastV1(IntPtr pointer) : base(pointer) { }
    public OrganizedCrimeOcRejectBroadcastV1() : base(OcHelloBroadcast.RejectConstructorPointer())
    { ClassInjector.DerivedConstructorBody(this); }
}
public sealed class OrganizedCrimeOcWorldBroadcastV1 : Il2CppSystem.Object
{
    public OrganizedCrimeOcWorldBroadcastV1(IntPtr pointer) : base(pointer) { }
    public OrganizedCrimeOcWorldBroadcastV1() : base(OcHelloBroadcast.WorldConstructorPointer())
    { ClassInjector.DerivedConstructorBody(this); }
}

internal static class OcHelloBroadcast
{
    // Synchronous serializer bridge, as in the installed S1API precedent. No
    // managed instance fields are expected to survive a native wrapper roundtrip.
    [ThreadStatic] private static byte[]? _outgoing;
    [ThreadStatic] private static byte[]? _hello;
    [ThreadStatic] private static byte[]? _reject;
    [ThreadStatic] private static byte[]? _world;
    private static Il2CppSystem.Action<Writer, OrganizedCrimeOcHelloBroadcastV1>? _helloWriter;
    private static Il2CppSystem.Func<Reader, OrganizedCrimeOcHelloBroadcastV1>? _helloReader;
    private static Il2CppSystem.Action<Writer, OrganizedCrimeOcRejectBroadcastV1>? _rejectWriter;
    private static Il2CppSystem.Func<Reader, OrganizedCrimeOcRejectBroadcastV1>? _rejectReader;
    private static Il2CppSystem.Action<Writer, OrganizedCrimeOcWorldBroadcastV1>? _worldWriter;
    private static Il2CppSystem.Func<Reader, OrganizedCrimeOcWorldBroadcastV1>? _worldReader;

    private static readonly OcNativeRegistrationLatch HelloRegistration = new();
    private static readonly OcNativeRegistrationLatch RejectRegistration = new();
    private static readonly OcNativeRegistrationLatch WorldRegistration = new();
    private static readonly OcNativeRegistrationLatch SerializerRegistration = new();
    internal static IntPtr HelloConstructorPointer()
    {
        HelloRegistration.RequireComplete();
        SerializerRegistration.RequireComplete();
        return ClassInjector.DerivedConstructorPointer<OrganizedCrimeOcHelloBroadcastV1>();
    }
    internal static IntPtr RejectConstructorPointer()
    {
        RejectRegistration.RequireComplete();
        SerializerRegistration.RequireComplete();
        return ClassInjector.DerivedConstructorPointer<OrganizedCrimeOcRejectBroadcastV1>();
    }
    internal static IntPtr WorldConstructorPointer()
    {
        WorldRegistration.RequireComplete();
        SerializerRegistration.RequireComplete();
        return ClassInjector.DerivedConstructorPointer<OrganizedCrimeOcWorldBroadcastV1>();
    }
    internal static void Register() => SerializerRegistration.Ensure(RegisterCore);
    private static void RegisterCore()
    {
        var options = new RegisterTypeOptions { Interfaces = new[] { typeof(IBroadcast) } };
        HelloRegistration.Ensure(() =>
        {
            if (ClassInjector.IsTypeRegisteredInIl2Cpp<OrganizedCrimeOcHelloBroadcastV1>())
                throw new InvalidOperationException("Unverified hello registration already exists.");
            ClassInjector.RegisterTypeInIl2Cpp<OrganizedCrimeOcHelloBroadcastV1>(options);
        });
        RejectRegistration.Ensure(() =>
        {
            if (ClassInjector.IsTypeRegisteredInIl2Cpp<OrganizedCrimeOcRejectBroadcastV1>())
                throw new InvalidOperationException("Unverified reject registration already exists.");
            ClassInjector.RegisterTypeInIl2Cpp<OrganizedCrimeOcRejectBroadcastV1>(options);
        });
        WorldRegistration.Ensure(() =>
        {
            if (ClassInjector.IsTypeRegisteredInIl2Cpp<OrganizedCrimeOcWorldBroadcastV1>())
                throw new InvalidOperationException("Unverified world registration already exists.");
            ClassInjector.RegisterTypeInIl2Cpp<OrganizedCrimeOcWorldBroadcastV1>(options);
        });
        _helloWriter = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<Writer, OrganizedCrimeOcHelloBroadcastV1>>(new Action<Writer, OrganizedCrimeOcHelloBroadcastV1>((w, _) => Write(w)));
        _helloReader = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<Reader, OrganizedCrimeOcHelloBroadcastV1>>(new Func<Reader, OrganizedCrimeOcHelloBroadcastV1>(r => { _hello = Read(r, 256); return new(); }));
        _rejectWriter = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<Writer, OrganizedCrimeOcRejectBroadcastV1>>(new Action<Writer, OrganizedCrimeOcRejectBroadcastV1>((w, _) => Write(w)));
        _rejectReader = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<Reader, OrganizedCrimeOcRejectBroadcastV1>>(new Func<Reader, OrganizedCrimeOcRejectBroadcastV1>(r => { _reject = Read(r, 65); return new(); }));
        _worldWriter = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<Writer, OrganizedCrimeOcWorldBroadcastV1>>(new Action<Writer, OrganizedCrimeOcWorldBroadcastV1>((w, _) => Write(w)));
        _worldReader = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<Reader, OrganizedCrimeOcWorldBroadcastV1>>(new Func<Reader, OrganizedCrimeOcWorldBroadcastV1>(r => { _world = Read(r, Core.Multiplayer.OcWorldState.Size); return new(); }));
        GenericWriter<OrganizedCrimeOcHelloBroadcastV1>.Write = _helloWriter;
        GenericReader<OrganizedCrimeOcHelloBroadcastV1>.Read = _helloReader;
        GenericWriter<OrganizedCrimeOcRejectBroadcastV1>.Write = _rejectWriter;
        GenericReader<OrganizedCrimeOcRejectBroadcastV1>.Read = _rejectReader;
        GenericWriter<OrganizedCrimeOcWorldBroadcastV1>.Write = _worldWriter;
        GenericReader<OrganizedCrimeOcWorldBroadcastV1>.Read = _worldReader;
    }

    internal static void Send(byte[] frame, Action broadcast)
    {
        var previous = _outgoing;
        _outgoing = frame;
        try { broadcast(); } finally { _outgoing = previous; }
    }
    internal static byte[] TakeHello() { var frame = _hello; _hello = null; return frame ?? Array.Empty<byte>(); }
    internal static byte[] TakeReject() { var frame = _reject; _reject = null; return frame ?? Array.Empty<byte>(); }
    internal static byte[] TakeWorld() { var frame = _world; _world = null; return frame ?? Array.Empty<byte>(); }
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
