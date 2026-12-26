using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185CheckpointCharacterizationTests
{
    private static string World => CompositionAssertions.ReadProductionSource(
        "tools", "OrganizedCrime", "Runtime", "Il2CppChapter3CheckpointWorld.cs");
    private static void Ordered(string source, params string[] steps) =>
        Oc185WarehouseCharacterizationTests.Ordered(source, steps);

    [Fact]
    public void Oc185_checkpoint_keeps_docks_only_bounded_source_and_local_references()
    {
        var source = CompositionAssertions.Slice(World, "private bool TryGetDocksSource(", "private bool TryGroundHeight(");
        Ordered(source, "InstanceExists", "manager.GetCheckpoint(NativeLocation.Docks)", "return source != null",
            "level < 6", "roads.Length != 1 || children.Length > 300",
            "parts.All(part => part.Part != null && part.Part.transform.IsChildOf(candidate))");
        Assert.Contains("CheckpointParts(checkpoint).All(part => part.Part != null && part.Part.transform.IsChildOf(root.transform))", source);
        foreach (var part in new[] { "container", "Stopper1", "Stopper2", "SearchArea1", "SearchArea2",
            "NPCVehicleDetectionArea1", "NPCVehicleDetectionArea2", "VehicleObstacle1", "VehicleObstacle2",
            "ImmediateVehicleDetector", "StandPoints", "TrafficCones" })
            Assert.Contains("checkpoint." + part, source);
    }

    [Fact]
    public void Oc185_checkpoint_placement_and_instance_reference_checks_precede_activation()
    {
        var spawn = CompositionAssertions.Slice(World, "public Chapter3CheckpointWorldStatus TrySpawnCheckpoint(", "public Chapter3CheckpointWorldStatus TryDespawnCheckpoint(");
        Ordered(spawn, "if (!IsHost)", "TryGetDocksSource(out var source)", "FindCopyRoot(source)",
            "TryGroundHeight(spot, out var hit)", "Quaternion.Euler(0f, yawDegrees, 0f)",
            "desiredRotation * Quaternion.Inverse(checkpoint.transform.rotation)",
            "rotationChange * cloneObject.transform.rotation",
            "TryNativeRoadOffset(source, copyRoot, out var nativeOffset)",
            "new Vector3(x, groundY + nativeOffset, z) - checkpoint.transform.position",
            "!TryLowestChildHeight(cloneObject, out var lowest)",
            "new Vector3(x, groundY, z) - checkpoint.transform.position",
            "rootPosition.y + (groundY - lowest)",
            "new Vector3(x - checkpoint.transform.position.x, 0f, z - checkpoint.transform.position.z)",
            "checkpoint.AssignedNPCs = new Il2CppSystem.Collections.Generic.List<NPC>()",
            "!CloneReferencesLocal(cloneObject, checkpoint)", "DestroyQuiet(cloneObject)",
            "ApplyBarrierCorrection(label, cloneObject, checkpoint, x, z)", "cloneObject.SetActive(true)");
    }

    [Fact]
    public void Oc185_checkpoint_native_height_and_midpoint_fallbacks_are_preserved()
    {
        Assert.Contains("private const float KnownDocksRoadOffset = -0.03f;", World);
        Assert.Contains("private const float MaxPlausibleRoadOffset = 0.5f;", World);
        var height = CompositionAssertions.Slice(World, "private bool TryNativeRoadOffset(", "private void ApplyBarrierCorrection(");
        Ordered(height, "_nativeRoadOffset is { } cached", "offset = cached", "return true",
            "Physics.RaycastAll(origin + Vector3.up * 3f, Vector3.down, 30f)",
            "hit.collider == null || hit.collider.isTrigger",
            "hit.collider.transform.IsChildOf(copyRoot.transform)",
            "Vector3.Dot(hit.normal, Vector3.up) < 0.5f", "hit.distance >= bestDistance",
            "!float.IsFinite(measured) || Math.Abs(measured) > MaxPlausibleRoadOffset",
            "_nativeRoadOffset = KnownDocksRoadOffset", "return true", "_nativeRoadOffset = measured");
        var correction = CompositionAssertions.Slice(World, "private void ApplyBarrierCorrection(", "private static bool TryTransformPosition(");
        Ordered(correction, "TryReadBarrierHalves", "CorrectBarrierMidpoint(",
            "new Vector3(correction.CorrectedX, rootPosition.y, correction.CorrectedZ)",
            "stopper1?.blocker", "stopper1, cloneObject", "obstacle1, cloneObject", "TryRendererBoundsCentre");
        var lowest = CompositionAssertions.Slice(World, "private static bool TryLowestChildHeight(", "private void EnableClone(");
        Ordered(lowest, "GetComponentsInChildren<Renderer>(true)", "Math.Min(lowest, renderer.bounds.min.y)",
            "GetComponentsInChildren<Collider>(true)", "Math.Min(lowest, collider.bounds.min.y)");
    }

    [Fact]
    public void Oc185_checkpoint_spawn_failure_keeps_plain_instance_and_enable_fallback()
    {
        var spawn = CompositionAssertions.Slice(World, "var spawned = false;", "public Chapter3CheckpointWorldStatus TryDespawnCheckpoint(");
        Ordered(spawn, "network.SceneId = 0", "InstanceFinder.ServerManager.Spawn(network)",
            "spawned = network.IsSpawned", "catch (Exception exception)", "plain instantiate.",
            "EnableClone(checkpoint)", "_nextHandle++", "_spawned[handle]", "return Chapter3CheckpointWorldStatus.Ok");
        var enable = CompositionAssertions.Slice(World, "private void EnableClone(", "private void DestroyQuiet(");
        Ordered(enable, "checkpoint.Enable(null!)", "catch (Exception exception)",
            "checkpoint.ActivationState != RoadCheckpoint.ECheckpointState.Enabled",
            "checkpoint.ActivationState = RoadCheckpoint.ECheckpointState.Enabled", "checkpoint.ApplyState()");
    }

    [Fact]
    public void Oc185_checkpoint_despawn_releases_officers_then_disables_network_and_destroys_root()
    {
        var service = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Chapter3CheckpointService.cs");
        var remove = CompositionAssertions.Slice(service, "private bool TryRemoveFrom(", "private void ReleaseOfficers(");
        Ordered(remove, "ReleaseOfficers(managed)", "TryDespawn(managed.WorldHandle)", "return false", "set.Remove(label)");
        var despawn = CompositionAssertions.Slice(World, "public Chapter3CheckpointWorldStatus TryDespawnCheckpoint(", "public Chapter3CheckpointWorldStatus TryReadSpawnedNative(");
        Ordered(despawn, "if (!IsHost)", "_spawned.Remove(handle)", "entry.Checkpoint.Disable()",
            "entry.Network.IsSpawned", "InstanceFinder.ServerManager.Despawn(entry.Network",
            "DespawnType.Destroy", "Object.Destroy(entry.Root)", "return Chapter3CheckpointWorldStatus.Ok");
    }
}
