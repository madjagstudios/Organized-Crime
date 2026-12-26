using Il2CppFishNet.Connection;
using Il2CppFishNet.Object;
using Il2CppFishNet.Observing;
using Il2CppInterop.Runtime.Attributes;

namespace OrganizedCrime.Runtime.Multiplayer;

// Registered explicitly inside the guarded startup path, never by an auto-register attribute.
public sealed class OcPeerReadyCondition : ObserverCondition
{
    private OcPeerAdmissionHost? _admission;
    private int _dispatchCount;

    public OcPeerReadyCondition(IntPtr pointer) : base(pointer) { }
    [HideFromIl2Cpp]
    internal static OcPeerReadyCondition Create(OcPeerAdmissionHost? admission)
    {
        // This is a Unity ScriptableObject: initialize the native Unity object,
        // not only an il2cpp allocation. The injector calls the IntPtr constructor.
        var condition = UnityEngine.ScriptableObject.CreateInstance<OcPeerReadyCondition>();
        condition._admission = admission;
        // Injected construction does not run the native base field initializer.
        condition._isEnabled = true;
        return condition;
    }

    [HideFromIl2Cpp]
    internal void Configure(OcPeerAdmissionHost admission) => _admission = admission;

    [HideFromIl2Cpp]
    internal int DispatchCount() => _dispatchCount;

    public override bool ConditionMet(NetworkConnection connection, bool currentlyAdded, out bool notProcessed)
    {
        notProcessed = false;
        _dispatchCount++;
        var isLocal = false;
        try
        {
            // A local connection never consults admission or any remote state.
            isLocal = connection is not null && connection.IsLocalClient;
            if (isLocal)
            {
                OcPeerObserverHold.LogDecision(true, true);
                return true;
            }
            var allowed = _admission?.CanObserve(false, connection?.Pointer.ToInt64() ?? 0) ?? false;
            if (connection is not null) OcPeerObserverHold.LogDecision(false, allowed);
            return allowed;
        }
        catch (Exception)
        {
            return isLocal;
        }
    }

    public override ObserverCondition Clone() => Create(_admission);

    public override ObserverConditionType GetConditionType() => ObserverConditionType.Normal;
    public override void Initialize(NetworkObject networkObject) => NetworkObject = networkObject;
    public override void Deinitialize(bool destroyed) => NetworkObject = null;
}
