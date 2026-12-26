namespace OrganizedCrime.Core.Multiplayer;

// OC-185: independent of connection wrappers and native dispatch.
public static class OcPeerObserverPolicy
{
    public static bool Allows(bool isLocal, bool isReady) => isLocal || isReady;

    // AddMissing=1 keeps both the instance hold and manager defaults.
    // UseManager=2 would discard the instance hold; IgnoreManager=3 drops defaults.
    public static int PreserveConditionsMode(int current) => current == 1 ? current : 1;
}
