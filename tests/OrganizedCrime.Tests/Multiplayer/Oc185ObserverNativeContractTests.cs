using Il2CppFishNet.Component.Observing;
using Il2CppFishNet.Connection;
using Il2CppFishNet.Managing;
using Il2CppFishNet.Object;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
namespace OrganizedCrime.Tests.Multiplayer;
public sealed class Oc185ObserverNativeContractTests
{
    [Fact]
    public void Oc185_native_match_overloads_have_the_pinned_manager_and_preserve_flag()
    {
        foreach (var entity in new[] { typeof(NetworkConnection), typeof(NetworkObject) })
        {
            Assert.NotNull(typeof(MatchCondition).GetMethod("AddToMatch", new[] { typeof(int), entity, typeof(NetworkManager), typeof(bool) }));
            Assert.NotNull(typeof(MatchCondition).GetMethod("RemoveFromMatch", new[] { typeof(int), entity, typeof(NetworkManager) }));
        }
        Assert.Null(typeof(OcPeerAdmissionHost).Assembly.GetType("OrganizedCrime.Runtime.Multiplayer.OcPeerReadyCondition"));
    }
    [Fact]
    public void Oc185_native_hold_uses_uninjected_factory_and_checks_all_four_maps()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Multiplayer", "OcPeerObserverHold.cs");
        Assert.DoesNotContain("ClassInjector", source);
        Assert.DoesNotContain("ConditionMet(null", source);
        Assert.Contains("ScriptableObject.CreateInstance(Il2CppType.Of<MatchCondition>())", source);
        foreach (var map in new[] { "GetMatchObjects", "GetMatchConnections", "GetObjectMatches", "GetConnectionMatches" })
            Assert.Contains("MatchCondition." + map + "(manager)", source);
        Assert.Contains("OcPeerMatchPolicy.SelectUnused(used.Contains)", source);
        Assert.Contains("network.Owner.IsValid", source);
        Assert.Contains("if (!HoldAvailable) { RequireSolo(); return; }", source);
        Assert.Contains("if (lease.Object.IsSpawned) return;", source);
    }
    [Fact]
    public void Oc185_runtime_only_match_proof_is_not_a_null_connection_callback()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime", "Multiplayer", "OcPeerObserverHold.cs");
        Assert.Contains("clone = condition.Clone()", source);
        Assert.Contains("clone.TryCast<MatchCondition>()", source);
        Assert.Contains("!clone.GetIsEnabled()", source);
        Assert.Contains("Objects.RebuildObservers(connection, false)", source);
        Assert.Contains("MatchCondition.AddToMatch(shared, connection, _manager, false)", source);
        Assert.Contains("if (local) MatchCondition.AddToMatch(restricted, connection, _manager, false)", source);
        Assert.Contains("if (LocalMembers.Contains(token)) Remove(connection, _privateMatch!.Value);", source);
    }
}
