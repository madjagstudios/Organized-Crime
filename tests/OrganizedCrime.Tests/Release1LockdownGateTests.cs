using System.Reflection;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Composition;
using UnityEngine;
using Xunit;

namespace OrganizedCrime.Tests;

/// <summary>
/// OC-73 lockdown gate. <see cref="Release1LockdownGatePatch"/> reaches into Il2Cpp game types
/// (CurfewManager, TimeManager, Player) that only work inside the running game process, so every test
/// in <see cref="Release1LockdownGatePatchReachabilityTests"/> either reflects on the compiled type's
/// shape or reads its own source text; none of them calls <c>TryEngage</c>, <c>TryRelease</c>, or the
/// Harmony postfix, the same restriction <c>SyndicateHqStorageLoadPatchLoggingTests</c> already
/// documents for its own sibling patch. The actual flag and throttle decisions the patch relies on
/// live in two plain classes with no such restriction, <see cref="Release1LockdownGateState"/> and
/// <see cref="Release1LockdownGateThrottle"/>, exercised directly below.
/// </summary>
[Collection("OC-151 composition scope")]
public sealed class Release1LockdownGatePatchReachabilityTests
{
    [Fact]
    public void The_patch_class_declares_the_expected_engage_release_reset_and_postfix_members()
    {
        var type = typeof(Release1LockdownGatePatch);

        Assert.NotNull(type.GetMethod("TryEngage", BindingFlags.Public | BindingFlags.Static));
        Assert.NotNull(type.GetMethod("TryRelease", BindingFlags.Public | BindingFlags.Static));
        Assert.NotNull(type.GetMethod("Reset", BindingFlags.Public | BindingFlags.Static));
        Assert.NotNull(type.GetProperty("LockdownActive", BindingFlags.Public | BindingFlags.Static));
        Assert.NotNull(type.GetMethod("OnUncappedMinPassPostfix", BindingFlags.NonPublic | BindingFlags.Static));
        Assert.NotNull(type.GetMethod("EnsurePatched", BindingFlags.NonPublic | BindingFlags.Static));
    }

    [Fact]
    public void LockdownActive_reads_the_private_state_field_without_touching_any_game_type()
    {
        var stateField = typeof(Release1LockdownGatePatch).GetField("State", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(stateField);
        var state = (Release1LockdownGateState)stateField!.GetValue(null)!;

        try
        {
            Assert.False(Release1LockdownGatePatch.LockdownActive);
            state.Engage(false);
            Assert.True(Release1LockdownGatePatch.LockdownActive);
        }
        finally
        {
            Release1LockdownGatePatch.ClearForLoad();
        }

        Assert.False(Release1LockdownGatePatch.LockdownActive);
    }

    [Fact]
    public void Exactly_one_production_site_calls_into_the_lockdown_gate_patch_from_the_world_boundary()
    {
        // The End key handler calls the world's TryEngageLockdown and TryReleaseLockdown, never
        // Release1LockdownGatePatch directly.
        var root = FindRepositoryRoot();
        var qaKeys = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Qa", "OwnerQaKeys.cs"));
        var melon = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Composition", "MelonEngineAdapters.cs"));
        var compositionRoot = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Composition", "OcCompositionRoot.cs"));

        Assert.Equal(1, Count(qaKeys, "KeyCode.End"));
        Assert.Equal(1, Count(qaKeys, "world.TryEngageLockdown(out reason)"));
        Assert.Equal(1, Count(qaKeys, "world.TryReleaseLockdown(out reason)"));
        Assert.Equal(1, Count(qaKeys, "IsLockdownActive()"));
        Assert.Equal(1, Count(melon, "Release1LockdownGatePatch.LockdownActive"));
        Assert.Equal(1, Count(compositionRoot, "engine.ResetLockdownGate()"));
        Assert.Equal(1, Count(melon, "Release1LockdownGatePatch.Reset()"));
        Assert.DoesNotContain("Release1LockdownGatePatch.TryEngage(", qaKeys, StringComparison.Ordinal);
        Assert.DoesNotContain("Release1LockdownGatePatch.TryRelease(", qaKeys, StringComparison.Ordinal);

        var runtimeDir = Path.Combine(root, "tools", "OrganizedCrime", "Runtime");
        var qaDir = Path.Combine(runtimeDir, "Qa");
        var sites = new List<string>();
        var scanned = Directory.EnumerateFiles(runtimeDir, "*.cs", SearchOption.TopDirectoryOnly)
            .Concat(Directory.EnumerateFiles(qaDir, "*.cs", SearchOption.TopDirectoryOnly));
        foreach (var file in scanned)
        {
            var name = Path.GetFileName(file);
            if (name is "Release1LockdownGatePatch.cs" or "Release1LockdownGateState.cs" or "Release1LockdownGateThrottle.cs")
                continue;
            if (Count(File.ReadAllText(file), "Release1LockdownGatePatch.") > 0) sites.Add(name);
        }
        Assert.Equal(new[] { "S1ApiRelease1SmallCourtesyWorld.cs" }, sites);
    }

    [Fact]
    public void The_end_key_handler_sits_inside_the_owner_qa_keys_gate()
    {
        var engine = new FakeOcEngineAdapters();
        var logs = new List<string>();
        var root = new OcCompositionRoot(engine, logs.Add, _ => { });
        engine.PressedKeys.Add(KeyCode.End);

        root.QaKeys.Poll();

        Assert.Empty(engine.IsKeyDownCalls);
        Assert.Empty(logs);
    }

    [Fact]
    public void The_patch_is_applied_lazily_from_try_engage_and_never_from_on_initialize_melon()
    {
        var root = FindRepositoryRoot();
        var patchText = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Release1LockdownGatePatch.cs"));

        Assert.Equal(1, Count(patchText, "EnsurePatched(harmony)"));
        var tryEngageStart = patchText.IndexOf("public static Release1StagingHarnessResult TryEngage(", StringComparison.Ordinal);
        var ensurePatchedCallIndex = patchText.IndexOf("EnsurePatched(harmony)", StringComparison.Ordinal);
        Assert.True(tryEngageStart >= 0 && ensurePatchedCallIndex > tryEngageStart,
            "EnsurePatched must be called from inside TryEngage, not at load time.");
        Assert.Equal(1, Count(patchText, "harmony.Patch("));

        // OC-151: setup moved into OcCompositionRoot.Build; the exact patch list pins
        // that no lockdown apply runs at init.
        using var scope = new CompositionScope();

        CompositionAssertions.AssertPatchCalls(scope.Engine);
    }

    [Fact]
    public void The_postfix_returns_immediately_when_the_lockdown_is_not_active()
    {
        var root = FindRepositoryRoot();
        var text = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Release1LockdownGatePatch.cs"));

        var postfixStart = text.IndexOf("private static void OnUncappedMinPassPostfix(", StringComparison.Ordinal);
        Assert.True(postfixStart >= 0, "OnUncappedMinPassPostfix was not found.");
        var guardIndex = text.IndexOf("if (!State.LockdownActive", postfixStart, StringComparison.Ordinal);
        Assert.True(guardIndex >= 0 && guardIndex - postfixStart < 120,
            "the inertness guard must be at or near the top of the postfix.");
    }

    [Fact]
    public void Qa_keys_have_exactly_one_insert_key_handler_calling_the_npc_registry_dump()
    {
        var root = FindRepositoryRoot();
        var qaKeys = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Qa", "OwnerQaKeys.cs"));

        Assert.Equal(1, Count(qaKeys, "KeyCode.Insert"));
        Assert.Equal(1, Count(qaKeys, "Release1NpcRegistryDumpHarness.TryDump()"));

        var engine = new FakeOcEngineAdapters();
        var composition = new OcCompositionRoot(engine, _ => { }, _ => { });
        var binding = composition.QaKeys.Bindings.Single(binding => binding.Key == KeyCode.Insert);

        Assert.Equal("npc-registry", binding.Name);
    }

    [Fact]
    public void The_npc_registry_dump_harness_is_read_only_and_uses_the_native_registry_not_s1api()
    {
        var root = FindRepositoryRoot();
        var text = File.ReadAllText(Path.Combine(root, "tools", "OrganizedCrime", "Runtime", "Qa", "Release1NpcRegistryDumpHarness.cs"));

        Assert.Contains("NPCManager.NPCRegistry", text, StringComparison.Ordinal);
        Assert.DoesNotContain("using S1API", text, StringComparison.Ordinal);
        foreach (var banned in new[] { "SetGUID", ".Enable(", ".Disable(", "HarmonyPatch", "GUI.", "MelonPreferences" })
            Assert.DoesNotContain(banned, text, StringComparison.Ordinal);
    }

    private static int Count(string text, string value)
    {
        var count = 0;
        var offset = 0;
        while ((offset = text.IndexOf(value, offset, StringComparison.Ordinal)) >= 0)
        {
            count++;
            offset += value.Length;
        }
        return count;
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "tools", "OrganizedCrime", "OrganizedCrime.csproj")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("repository root not found");
    }
}

/// <summary>
/// OC-73 lockdown gate pure state logic, exercised directly with no Unity, S1API, Il2Cpp, or
/// MelonLoader involvement at all.
/// </summary>
public sealed class Release1LockdownGateStateTests
{
    [Fact]
    public void Engage_sets_active_and_records_whether_curfew_was_enabled_by_this_call()
    {
        var state = new Release1LockdownGateState();

        Assert.False(state.LockdownActive);
        Assert.False(state.CurfewEnabledByGate);

        state.Engage(true);

        Assert.True(state.LockdownActive);
        Assert.True(state.CurfewEnabledByGate);
    }

    [Fact]
    public void Engage_when_curfew_was_already_enabled_records_that_this_call_did_not_enable_it()
    {
        var state = new Release1LockdownGateState();

        state.Engage(false);

        Assert.True(state.LockdownActive);
        Assert.False(state.CurfewEnabledByGate);
    }

    [Fact]
    public void A_second_engage_call_while_already_active_is_a_no_op()
    {
        var state = new Release1LockdownGateState();

        state.Engage(true);
        state.Engage(false);

        Assert.True(state.LockdownActive);
        Assert.True(state.CurfewEnabledByGate);
    }

    [Fact]
    public void Release_disables_curfew_once_then_clears_when_this_gate_enabled_it()
    {
        var state = new Release1LockdownGateState();
        state.Engage(true);
        var disableCalls = 0;

        Assert.True(state.TryRelease(() => { disableCalls++; return true; }));

        Assert.Equal(1, disableCalls);
        Assert.False(state.LockdownActive);
        Assert.False(state.CurfewEnabledByGate);
    }

    [Fact]
    public void Release_leaves_curfew_alone_when_it_was_already_enabled()
    {
        var state = new Release1LockdownGateState();
        state.Engage(false);

        Assert.True(state.TryRelease(() => throw new InvalidOperationException("must not disable")));

        Assert.False(state.LockdownActive);
    }

    [Fact]
    public void Release_while_not_active_is_a_no_op_and_returns_true()
    {
        var state = new Release1LockdownGateState();

        Assert.True(state.TryRelease(() => throw new InvalidOperationException("must not disable")));

        Assert.False(state.LockdownActive);
        Assert.False(state.CurfewEnabledByGate);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_release_that_fails_once_keeps_the_lockdown_so_the_retry_disables_curfew(bool throws)
    {
        var state = new Release1LockdownGateState();
        state.Engage(true);

        if (throws)
            Assert.Throws<InvalidOperationException>(() => state.TryRelease(() => throw new InvalidOperationException()));
        else
            Assert.False(state.TryRelease(() => false));
        Assert.True(state.LockdownActive);
        Assert.True(state.CurfewEnabledByGate);

        var disabled = false;
        Assert.True(state.TryRelease(() => disabled = true));
        Assert.True(disabled);
        Assert.False(state.LockdownActive);
    }

    [Fact]
    public void After_a_load_clears_it_the_next_save_can_engage_its_own_lockdown()
    {
        var state = new Release1LockdownGateState();
        state.Engage(true);

        state.Clear();
        Assert.False(state.LockdownActive);
        Assert.False(state.CurfewEnabledByGate);

        state.Engage(false);
        Assert.True(state.LockdownActive);
        Assert.False(state.CurfewEnabledByGate);
    }
}

/// <summary>
/// OC-73 lockdown gate re-assert log throttle, exercised directly with no Unity, S1API, Il2Cpp, or
/// MelonLoader involvement at all.
/// </summary>
public sealed class Release1LockdownGateThrottleTests
{
    [Fact]
    public void TryMark_returns_true_the_first_time_a_minute_key_is_seen()
    {
        var throttle = new Release1LockdownGateThrottle();

        Assert.True(throttle.TryMark(2100));
    }

    [Fact]
    public void TryMark_returns_false_on_repeats_of_the_same_minute_key()
    {
        var throttle = new Release1LockdownGateThrottle();

        Assert.True(throttle.TryMark(2100));
        Assert.False(throttle.TryMark(2100));
        Assert.False(throttle.TryMark(2100));
    }

    [Fact]
    public void TryMark_returns_true_again_once_the_minute_key_changes()
    {
        var throttle = new Release1LockdownGateThrottle();

        Assert.True(throttle.TryMark(2100));
        Assert.True(throttle.TryMark(2101));
        Assert.False(throttle.TryMark(2101));
    }

    [Fact]
    public void Reset_allows_the_same_minute_key_to_log_again()
    {
        var throttle = new Release1LockdownGateThrottle();
        Assert.True(throttle.TryMark(2100));

        throttle.Reset();

        Assert.True(throttle.TryMark(2100));
    }
}
