using System.Text.RegularExpressions;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Composition;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

[Collection("OC-168 checkpoint swap map")]
public sealed class Oc191PeerRuleTests
{
    // Each patch owner needs a rule at the effect boundary, including
    // dynamically installed callbacks (not just classes named *Patch).
    private static readonly Dictionary<string, string> Owners = new()
    {
        ["Chapter3ArthurResponsePatch"] = "FishNetHostGate.IsHostNow()",
        ["FederalEnforcement"] = "FishNetHostGate.IsHostNow()",
        ["FishWarehouseDeliveryRestorePatch"] = "if (!IsHost())",
        ["FishWarehouseDockOccupantRefreshPatch"] = "FishNetHostGate.IsHostNow()",
        ["FishWarehouseManagementCanvasPatch"] = "FishNetHostGate.IsHostNow()",
        ["FishWarehouseNativeGridPlacementPatches"] = "FishNetHostGate.IsHostNow()",
        ["FishWarehouseNativePropertyWriteGuardPatch"] = "_isAuthoritativeHost()",
        ["FishWarehousePropertyLoadCapturePatch"] = "_isAuthoritativeHost()",
        ["OcCheckpointSwapPatch"] = "FishNetHostGate.IsHostNow()",
        ["PoliceCustodyPatch"] = "FishNetHostGate.IsHostPlayer(",
        ["Release1LockdownGatePatch"] = "FishNetHostGate.IsHostNow()",
        ["Release1ProtectionGatePatch"] = "FishNetHostGate.IsHostNow()",
        ["SyndicateHqStorageLoadPatch"] = "FishNetHostGate.IsStarted(server)"
    };

    private static string Runtime()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var runtime = Path.Combine(dir.FullName, "tools", "OrganizedCrime", "Runtime");
            if (File.Exists(Path.Combine(runtime, "PoliceCustodyPatch.cs"))) return runtime;
        }
        throw new DirectoryNotFoundException();
    }

    [Fact]
    public void Every_Harmony_owner_declares_its_peer_rule()
    {
        var seen = new HashSet<string>();
        foreach (var path in Directory.EnumerateFiles(Runtime(), "*.cs", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(path);
            if (!Regex.IsMatch(text, @"\.Patch(?:All)?\s*\(|\[HarmonyPatch\b")) continue;
            var name = Path.GetFileNameWithoutExtension(path);
            Assert.True(Owners.TryGetValue(name, out var guard), $"Missing multiplayer rule for {name}.");
            Assert.Contains(guard, text);
            Assert.True(seen.Add(name));
        }
        Assert.Equal(Owners.Keys.OrderBy(x => x), seen.OrderBy(x => x));
    }

    [Theory]
    [InlineData("Chapter3ArthurResponsePatch", "ReceiveImpactPrefix", "NoteImpact()")]
    [InlineData("Chapter3ArthurResponsePatch", "ImpactReceivedPrefix", "NoteImpact()")]
    [InlineData("Chapter3ArthurResponsePatch", "TakeDamagePrefix", "__0 = 0f")]
    [InlineData("FishWarehouseDockOccupantRefreshPatch", "Prefix", "ShouldSuppressOccupantClear(")]
    [InlineData("FishWarehouseManagementCanvasPatch", "AlignCurrentProperty", "Player.Local")]
    [InlineData("OcCheckpointSwapPatch", "SwapPrefix", "OcCheckpointSwapState.BeginSwap(")]
    [InlineData("Chapter3OvernightLineAdapter", "HandleSleepStart", "NotifySleepStarted()")]
    [InlineData("Release1LockdownGatePatch", "OnUncappedMinPassPostfix", "PropertySetter(")]
    public void Guest_must_return_before_the_first_OC_effect(string source, string method, string effect)
    {
        var text = File.ReadAllText(Path.Combine(Runtime(), source + ".cs"));
        var body = Regex.Match(text, @"private (?:static )?(?:bool|void) " + method +
            @"\([^)]*\)\s*\{[\s\S]*?\n    \}").Value;
        int start = body.IndexOf("!Platform.FishNetHostGate.IsHostNow()", StringComparison.Ordinal);
        int end = body.IndexOf(effect, StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start, $"{method} must guard {effect}");
        Assert.Matches(@"return(?: true)?;", body[start..end]);
    }

    [Fact]
    public void Guest_grid_callbacks_cannot_adjust_coordinates_even_if_a_stale_pointer_matches()
    {
        var text = File.ReadAllText(Path.Combine(Runtime(), "FishWarehouseNativeGridPlacementPatches.cs"));
        Assert.Contains("!IsActiveGrid(__instance)", text);
        Assert.Contains("!IsActiveGrid(grid)", text);
        Assert.Matches(@"== _gridPointer &&\s+Platform.FishNetHostGate.IsHostNow\(\);", text);
    }

    [Fact]
    public void No_phantom_impact_or_checkpoint_binding_survives_a_session_change()
    {
        Chapter3ArthurResponseFilter.NoteImpact();
        OcCheckpointSwapState.MapClone(450, new object());
        LifecycleFanout.ResetSessionFlags();
        Assert.False(Chapter3ArthurResponseFilter.PollImpact());
        Assert.False(OcCheckpointSwapState.TryGetCheckpoint(450, out _));
    }
}
