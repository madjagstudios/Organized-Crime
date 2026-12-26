using S1API.Law;

namespace OrganizedCrime.Runtime.Native;

public static class NativeProtectionContracts
{
    public static IReadOnlyList<NativeContract> CheckpointWorld()
    {
        const string consumer = "S1ApiRelease1ProtectionCheckpointWorld";
        return new NativeContract[]
        {
            new NativeTypeShapeContract(consumer, typeof(CheckpointManager), typeof(object), true, true, false),
            new NativeMethodContract(consumer, typeof(CheckpointManager), "DisableAllCheckpoints",
                Type.EmptyTypes, typeof(void), true, false),
            new NativeMethodContract(consumer, typeof(CheckpointManager), "IsCheckpointEnabled",
                new[] { typeof(CheckpointLocation) }, typeof(bool), true, false),
            new NativeMethodContract(consumer, typeof(CheckpointManager), "SetCheckpointEnabled",
                new[] { typeof(CheckpointLocation), typeof(bool), typeof(int) }, typeof(void), true, false),
            new NativeEnumContract(consumer, typeof(CheckpointLocation), new Dictionary<string, long>
            {
                ["Western"] = 0, ["Docks"] = 1, ["NorthResidential"] = 2, ["WestResidential"] = 3,
            }),
        };
    }
}
