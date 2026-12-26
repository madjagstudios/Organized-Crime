using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

// The native runtime is unavailable headless. These pins check the composition
// around the tested registry policy; actual native reconstruction is an owner check.
public sealed class Oc185CheckpointTemplateTests
{
    private static string Read(params string[] path) => CompositionAssertions.ReadProductionSource(path);
    private static string World => Read("tools", "OrganizedCrime", "Runtime", "Il2CppChapter3CheckpointWorld.cs");
    private static void Ordered(string source, params string[] steps) => Oc185WarehouseCharacterizationTests.Ordered(source, steps);

    [Fact]
    public void Oc185_checkpoint_template_is_shared_inactive_stripped_and_registered_once()
    {
        var build = CompositionAssertions.Slice(World, "private void EnsureCheckpointTemplate(", "public void ResetCheckpointPrefab(");
        Ordered(build, "_templateRoot == null", "staging.SetActive(false)",
            "Object.Instantiate(copyRoot, staging.transform, false)", "template.SetActive(false)",
            "template.transform.SetParent(null, true)", "!CloneReferencesLocal(template, checkpoint)",
            "checkpoint.AssignedNPCs = new Il2CppSystem.Collections.Generic.List<NPC>()",
            "GetComponentsInChildren<NetworkObject>(true)", "member.SceneId = 0",
            "member.ParentNetworkObject = null", "member.RuntimeParentNetworkObject = null",
            "member.IsNested = false", "member.ComponentIndex = 0", "member.UpdateNetworkBehaviours(null, ref component)",
            "_templateRoot = template",
            "if (_registrationAttempted) return", "_registrationAttempted = true",
            "ReadCheckpointSignature(_templateRoot, network)",
            "GetPrefabObjects<SinglePrefabObjects>(OcPrefabRegistry.CheckpointCollectionId, false)",
            "_prefabs.RegisterCheckpoint(", "network.SpawnableCollectionId = id",
            "manager.GetPrefabObjects<SinglePrefabObjects>(id, true)", "asServer, CheckpointSourceId");
        Assert.Contains("private const string CheckpointSourceId = \"Docks\";", World);
        Assert.DoesNotContain(".SetActive(true)", build);
        Assert.DoesNotContain(".Spawn(", build);
        Assert.DoesNotContain("EnableClone(", build);
        Assert.DoesNotContain("TryGroundHeight(", build);
        Assert.DoesNotContain("ApplyBarrierCorrection(", build);
        Assert.Contains("ForgetCheckpointRegistration();", build);
    }

    [Fact]
    public void Oc185_checkpoint_host_fixes_pose_and_validates_full_layout_before_spawn()
    {
        var spawn = CompositionAssertions.Slice(World, "public Chapter3CheckpointWorldStatus TrySpawnCheckpoint(", "public Chapter3CheckpointWorldStatus TryDespawnCheckpoint(");
        Ordered(spawn, "if (!IsHost)", "EnsureCheckpointTemplate(copyRoot, asServer: true)",
            "Object.Instantiate(_templateRoot!, staging.transform, false)", "!CloneReferencesLocal(cloneObject, checkpoint)",
            "ApplyBarrierCorrection(label, cloneObject, checkpoint, x, z)", "cloneObject.SetActive(true)",
            "LocalCheckpointRegistrationValid(true)", "_prefabs.CheckpointInstanceMatches(",
            "ReadCheckpointSignature(cloneObject, network)", "InstanceFinder.ServerManager.Spawn(network)",
            "plain instantiate.", "EnableClone(checkpoint)");
        Assert.DoesNotContain("SpawnableCollectionId =", spawn);
        Assert.DoesNotContain("PrefabId =", spawn);
    }

    [Fact]
    public void Oc185_checkpoint_signature_rejects_partial_root_missing_duplicate_or_external_behaviours()
    {
        var signature = CompositionAssertions.Slice(World, "private static IReadOnlyList<string> ReadCheckpointSignature(", "private sealed class CheckpointRegistration");
        Ordered(signature, "GetComponentsInChildren<NetworkObject>(true)",
            "network.gameObject != root || networks.Length != 1 || networks[0] != network",
            "network.NetworkBehaviours", "GetComponentsInChildren<NetworkBehaviour>(true)",
            "ordered.Length != children.Length", "new HashSet<long>()", "foreach (var behaviour in ordered)",
            "!seen.Add(behaviour.Pointer.ToInt64())", "child.Pointer == behaviour.Pointer",
            "names.Add(behaviour.GetIl2CppType().FullName)");
    }

    [Fact]
    public void Oc185_checkpoint_guest_cannot_spawn_and_reset_removes_only_owned_collection()
    {
        var guest = CompositionAssertions.Slice(World, "public Chapter3CheckpointWorldStatus RegisterGuestCheckpointPrefab(", "private void EnsureCheckpointTemplate(");
        Ordered(guest, "WarehouseNetworkPrefab.ReadPeerRole() != \"Client\"", "PrepareLocalCheckpointPrefab(false)", "TryGetDocksSource(",
            "Chapter3CheckpointWorldStatus.NotReady", "FindCopyRoot(source)",
            "EnsureCheckpointTemplate(copyRoot, asServer)", "LocalCheckpointRegistrationValid(asServer)");
        Assert.DoesNotContain(".Spawn(", guest);
        Assert.DoesNotContain("EnableClone(", guest);
        var reset = CompositionAssertions.Slice(World, "public void ResetCheckpointPrefab(", "private bool LocalCheckpointRegistrationValid(");
        Ordered(reset, "ForgetCheckpointRegistration()", "_templateRoot = null", "_registrationAttempted = false",
            "DestroyQuiet(template)", "_prefabs.ForgetCheckpoint()",
            "manager.GetPrefabObjects<SinglePrefabObjects>(OcPrefabRegistry.CheckpointCollectionId, false) == bucket",
            "manager.RemoveSpawnableCollection(OcPrefabRegistry.CheckpointCollectionId)");
        Assert.DoesNotContain("if (!IsHost)", reset);
        Assert.DoesNotContain("_nativeRoadOffset =", reset);
    }

    [Fact]
    public void Oc185_checkpoint_composition_shares_registry_and_wires_every_lifetime_phase()
    {
        var module = Read("tools", "OrganizedCrime", "Runtime", "Composition", "Chapter3Module.cs");
        Ordered(module, "engine.CreateCheckpointWorld(serviceWarn, serviceLog)",
            "checkpointPrefabs.UsePrefabRegistry(root.Prefabs)",
            "new Multiplayer.OcCheckpointPrefabClient(engine.ReadPeerRole, checkpointPrefabs, prepareHost: true)",
            "new Chapter3CheckpointService(");
        var fanout = Read("tools", "OrganizedCrime", "Runtime", "Composition", "LifecycleFanout.cs");
        Assert.Contains("root.CheckpointPrefabClient?.Reset();", fanout);
        Assert.Contains("root.CheckpointPrefabClient?.OnLoadComplete();", fanout);
        Assert.Contains("root.CheckpointPrefabClient?.Update();", fanout);
        var root = Read("tools", "OrganizedCrime", "Runtime", "Composition", "OcCompositionRoot.cs");
        Ordered(root, "Checkpoints?.Dispose()", "CheckpointPrefabClient?.Reset()", "CheckpointPrefabClient = null");
    }
}
