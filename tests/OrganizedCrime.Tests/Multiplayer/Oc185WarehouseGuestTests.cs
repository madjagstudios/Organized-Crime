using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185WarehouseGuestTests
{
    [Theory]
    [InlineData("ListenHost")]
    [InlineData("ServerOnlyUnsupported")]
    [InlineData("OfflineOrStarting")]
    [InlineData("UNKNOWN")]
    public void Oc185_guest_path_requires_explicit_client_role(string role)
    {
        var target = new Target();
        var client = new OcWarehousePrefabClient(() => role, target);
        client.OnLoadComplete();
        client.Update();
        Assert.Empty(target.Calls);
        Assert.False(client.Registered);
    }

    [Fact]
    public void Oc185_guest_only_registers_once_after_load_and_never_performs_host_work()
    {
        var target = new Target();
        var client = new OcWarehousePrefabClient(() => "Client", target);
        client.Update();
        Assert.Empty(target.Calls);
        client.OnLoadComplete();
        client.OnLoadComplete();
        client.Update();
        Assert.True(client.Registered);
        Assert.Equal(new[] { "register" }, target.Calls);
    }

    [Fact]
    public void Oc185_late_role_readiness_waits_for_client_and_reset_is_not_host_gated()
    {
        var role = "UNKNOWN";
        var target = new Target();
        var client = new OcWarehousePrefabClient(() => role, target);
        client.OnLoadComplete();
        role = "Client";
        client.Update();
        Assert.True(client.Registered);
        role = "OfflineOrStarting";
        client.Reset();
        Assert.False(client.Registered);
        role = "Client";
        client.Update();
        Assert.Equal(new[] { "register", "reset" }, target.Calls);
        client.OnLoadComplete();
        Assert.Equal(new[] { "register", "reset", "register" }, target.Calls);
    }

    [Fact]
    public void Oc185_failed_guest_registration_stays_unready_without_per_frame_retries()
    {
        var target = new Target { Success = false };
        var client = new OcWarehousePrefabClient(() => "Client", target);
        client.OnLoadComplete();
        client.Update();
        client.OnLoadComplete();
        Assert.False(client.Registered);
        Assert.Equal(new[] { "register" }, target.Calls);
        client.Reset();
        target.Success = true;
        client.OnLoadComplete();
        Assert.True(client.Registered);
    }

    private sealed class Target : IOcWarehousePrefabClientTarget
    {
        public bool Success { get; set; } = true;
        public List<string> Calls { get; } = new();
        public bool RegisterGuestPrefab() { Calls.Add("register"); return Success; }
        public void ResetGuestPrefab() => Calls.Add("reset");
    }
}
