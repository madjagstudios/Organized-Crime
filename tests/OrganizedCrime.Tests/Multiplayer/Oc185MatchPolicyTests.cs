using OrganizedCrime.Runtime.Multiplayer;
using Xunit;
namespace OrganizedCrime.Tests.Multiplayer;
public sealed class Oc185MatchPolicyTests
{
    [Fact]
    public void Oc199_recognizes_only_the_known_officer_equipment_child()
    {
        const string handler = "ScheduleOne.Equipping.EquippedItemHandler";
        const string spawn = "FishNet.Component.Ownership.PredictedSpawn";
        const string name = "EquippedItemHandler(Clone)";
        Assert.True(OcOfficerPrefabClient.IsRuntimeEquipment(name, true, new[] { handler, spawn }));
        Assert.True(OcOfficerPrefabClient.IsRuntimeEquipment(name, true, new[] { spawn, handler }));
        Assert.False(OcOfficerPrefabClient.IsRuntimeEquipment(name, false, new[] { handler, spawn }));
        Assert.False(OcOfficerPrefabClient.IsRuntimeEquipment("other", true, new[] { handler, spawn }));
        Assert.False(OcOfficerPrefabClient.IsRuntimeEquipment(name, true, new[] { handler, spawn, "other" }));
        Assert.False(OcOfficerPrefabClient.IsRuntimeEquipment(name, true, new[] { handler, handler }));
    }

    [Fact]
    public void Oc199_only_known_headquarters_locker_ids_are_private()
    {
        foreach (var d in Model.SyndicateHqStorageContract.Definitions)
            Assert.True(OcPeerMatchPolicy.IsHqLocker(d.Guid.ToString("D").ToUpperInvariant()));
        Assert.False(OcPeerMatchPolicy.IsHqLocker(null));
        Assert.False(OcPeerMatchPolicy.IsHqLocker("HQ_PlayerLocker_A"));
        Assert.False(OcPeerMatchPolicy.IsHqLocker(Guid.Empty.ToString()));
        Assert.False(OcPeerMatchPolicy.IsHqLocker(Guid.NewGuid().ToString()));
    }

    [Fact]
    public void Oc185_match_reservation_is_bounded_and_skips_any_used_key()
    {
        var seen = new List<int>();
        var chosen = OcPeerMatchPolicy.SelectUnused(id => { seen.Add(id); return seen.Count < 3; });
        Assert.Equal(3, seen.Count);
        Assert.Equal(seen[2], chosen);
        seen.Clear();
        Assert.Throws<InvalidOperationException>(() => OcPeerMatchPolicy.SelectUnused(id => { seen.Add(id); return true; }));
        Assert.Equal(16, seen.Count);
    }
    [Fact]
    public void Oc185_failed_readback_never_rebuilds_with_granted_membership()
    {
        var calls = new List<string>();
        Assert.Throws<InvalidOperationException>(() => OcPeerMatchPolicy.Join(
            () => calls.Add("add"), () => false, () => calls.Add("rebuild"), () => calls.Add("remove")));
        Assert.Equal(new[] { "add", "remove", "rebuild" }, calls);
    }
    [Fact]
    public void Oc185_add_that_mutates_then_throws_is_revoked()
    {
        var member = false;
        Assert.Throws<InvalidOperationException>(() => OcPeerMatchPolicy.Join(
            () => { member = true; throw new InvalidOperationException(); }, () => member,
            () => Assert.False(member), () => member = false));
        Assert.False(member);
    }
    [Fact]
    public void Oc185_success_rebuilds_after_verified_membership_and_leave_after_verified_removal()
    {
        var member = false;
        var rebuilds = 0;
        OcPeerMatchPolicy.Join(() => member = true, () => member,
            () => { Assert.True(member); rebuilds++; }, () => member = false);
        OcPeerMatchPolicy.Leave(() => member = false, () => member,
            () => { Assert.False(member); rebuilds++; });
        Assert.Equal(2, rebuilds);
    }
    [Fact]
    public void Oc185_failed_revocation_is_not_reported_as_success()
    {
        Assert.Throws<InvalidOperationException>(() => OcPeerMatchPolicy.Leave(() => { }, () => true, () => { }));
    }
}
