using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185OfficerCharacterizationTests
{
    private static string Read(string name) => CompositionAssertions.ReadProductionSource(
        "tools", "OrganizedCrime", "Runtime", "Police", name + ".cs");

    [Fact]
    public void Oc185_template_waits_for_valid_source_then_five_seconds_before_build()
    {
        var source = Read("OcOfficerTemplateBuilder");
        var ensure = CompositionAssertions.Slice(source, "public OcOfficerWorldStatus TryEnsureTemplate(", "public OcOfficerWorldStatus TryDestroyTemplate(");
        Oc185WarehouseCharacterizationTests.Ordered(ensure, "TemplateValid(out status)",
            "DestroyTemplateObject()", "TryFindSource(", "TryConfirmStableSource(", "TryBuildTemplate(");
        Assert.Contains("private const long StableSourceMs = 5000;", source);
        var stable = CompositionAssertions.Slice(source, "private bool TryConfirmStableSource(", "internal OcOfficerWorldStatus FaultTemplate(");
        Oc185WarehouseCharacterizationTests.Ordered(stable, "sourceRoot.Pointer.ToInt64()", "Environment.TickCount64",
            "_context._stableRoot != rootPointer || _context._stableId != sourceId", "_context._stableSinceMs = now",
            "return false", "now - _context._stableSinceMs", "waitedMs < StableSourceMs", "return false", "return true");
    }

    [Fact]
    public void Oc185_template_is_cloned_inactive_stripped_then_registered_before_identity_write()
    {
        var build = CompositionAssertions.Slice(Read("OcOfficerTemplateBuilder"), "private bool TryBuildTemplate(", "private bool LocalRegistrationValid(");
        Oc185WarehouseCharacterizationTests.Ordered(build, "new GameObject(\"OC_OfficerTemplateStaging\")",
            "staging.SetActive(false)", "Object.Instantiate(sourceRoot, staging.transform, false)",
            "templateRoot.SetActive(false)", "templateRoot.transform.SetParent(null, true)",
            "Object.Destroy(staging)", "templateRoot.name = \"OC_OfficerTemplate\"",
            "Object.DontDestroyOnLoad(templateRoot)", "GetComponentsInChildren<PoliceOfficer>(true)",
            "OcOfficerNativeLifetime.StripCopies(templateRoot, officers[0])", "OcOfficerAttachmentCleanup.RemoveBeforeActivation(templateRoot, officers[0])", "OcOfficerSpawner.TrySelectTopNetwork(",
            "RemoveRuntimeEquipmentCopy(templateRoot, network)", "members.Length != 1 || members[0] != network", "retry = true", "_context._stableSinceMs = Environment.TickCount64", "return false",
            "member.SceneId = 0", "_context._prefabs.RegisterOfficer(", "new OfficerTemplate(", "TryWriteTemplateId(");
        Assert.DoesNotContain("templateRoot.SetActive(true)", build);
    }

    [Fact]
    public void Oc185_clone_inherits_template_and_keeps_pre_activation_binding_and_host_spawn_order()
    {
        var spawn = CompositionAssertions.Slice(Read("OcOfficerSpawner"), "public OcOfficerWorldStatus TrySpawnClone(", "public OcOfficerWorldStatus TryRemoveClone(");
        Oc185WarehouseCharacterizationTests.Ordered(spawn, "if (!_context.IsHost)", "_templates.TemplateValid(out _)",
            "Object.Instantiate(template.Root)", "instance.SetActive(false)", "OcOfficerCloneLifetime.Prepare(",
            "OcOfficerNativeLifetime.StripCopies(instance, officer)", "OcOfficerNativeLifetime.BindDependencies(instance, officer)",
            "BindMovement(instance, officer)", "BindSpeedController(instance, officer, template.Officer)",
            "WakeTargets(instance, officer)", "OcOfficerNativeLifetime.FreshGuid(officer, _context._ownGuids)",
            "OcOfficerAttachmentCleanup.RemoveBeforeActivation(instance, officer)", "ValidateOwned(instance, officer)",
            "TrySelectTopNetwork(instance, officer", "officer.AutoDeactivate = false", "instance.SetActive(true)",
            "ValidateAwake(officer)", "TryAssignCloneId(", "RemoveFromStationPools(", "InstanceFinder.ServerManager.Spawn(network)",
            "if (!network.IsSpawned)", "_context._ownPointers.Add(pointer)");
        Assert.DoesNotContain("SpawnableCollectionId =", spawn);
        Assert.DoesNotContain("PrefabId =", spawn);
    }

    [Fact]
    public void Oc185_stripping_and_attachment_cleanup_keep_inactive_owned_dependency_guards()
    {
        var strip = CompositionAssertions.Slice(Read("OcOfficerNativeLifetime"), "internal static void StripCopies(", "internal static void BindDependencies(");
        Oc185WarehouseCharacterizationTests.Ordered(strip, "root.activeSelf || root.activeInHierarchy", "OwnedAvatar(root, officer)",
            "OwnedCombat(root, officer)", "combat.VirtualPunchWeapon", "OcOfficerCloneLifetime.StaleCopies(",
            "avatar._CurrentEquippable_k__BackingField = null", "copy.enabled = false", "Object.DestroyImmediate(go)");
        Assert.DoesNotContain(".Unequip(", strip);
        var attachments = Read("OcOfficerAttachmentCleanup");
        Oc185WarehouseCharacterizationTests.Ordered(attachments, "root.activeInHierarchy || root.activeSelf",
            "officer.GetComponentsInChildren<Avatar>(true)", "var stale = Select(avatars[0])", "foreach (var attachment in stale)",
            "Object.DestroyImmediate(attachment.gameObject)");
        Assert.Contains("a => UnityLife.IsAlive(a.Parent)", attachments);
    }
}
