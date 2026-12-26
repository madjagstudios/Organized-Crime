namespace OrganizedCrime.Runtime.Native;

// The Model consumers compare names only. Their declarations belong here to keep
// Model independent of Runtime/Native and of every engine assembly.
public static class NativeModelNameContracts
{
    public static IReadOnlyList<NativeContract> WarehouseShell => new NativeContract[]
    {
        new NativeTypeNameContract("FishWarehouseInteriorShellDefinition", "UnityEngine.Renderer, UnityEngine.CoreModule"),
        new NativeTypeNameContract("FishWarehouseInteriorShellDefinition", "UnityEngine.MeshRenderer, UnityEngine.CoreModule"),
    };

    public static IReadOnlyList<NativeContract> HqIdentity => new NativeContract[]
    {
        new NativeTypeNameContract("SyndicateHqIdentity", "Il2CppScheduleOne.Doors.StaticDoor, Assembly-CSharp"),
        new NativeTypeNameContract("SyndicateHqIdentity", "Il2CppScheduleOne.Interaction.InteractableObject, Assembly-CSharp"),
        new NativeTypeNameContract("SyndicateHqIdentity", "Il2CppScheduleOne.Map.NPCEnterableBuilding, Assembly-CSharp"),
    };
}
