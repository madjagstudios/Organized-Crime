using Il2CppScheduleOne.PlayerScripts;
using Il2CppScheduleOne.Property;
using UnityEngine;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class FishWarehousePlayerSpawnBoundaryTests
{
    [Fact]
    public void Warehouse_identity_matches_the_definition_on_both_serialized_layouts()
    {
        var definition = OrganizedCrime.Model.RuntimePropertyDefinition.FishWarehouse;
        using var document = System.Text.Json.JsonDocument.Parse(
            OrganizedCrime.Runtime.Multiplayer.WarehouseNetworkPrefab.IdentityJson);
        var fields = document.RootElement;
        Assert.Equal(definition.PropertyCode, fields.GetProperty("propertyCode").GetString());
        Assert.Equal(definition.DisplayName, fields.GetProperty("propertyName").GetString());
        var name = fields.GetProperty("_localizedName");
        Assert.Equal(0, name.GetProperty("_mode").GetInt32());
        Assert.Equal(definition.DisplayName, name.GetProperty("_nonLocalizedValue").GetString());
    }

    [Fact]
    public void Property_exposes_settable_player_spawn_fields()
    {
        var exterior = typeof(Property).GetProperty(nameof(Property.SpawnPoint));
        var interior = typeof(Property).GetProperty(nameof(Property.InteriorSpawnPoint));

        Assert.NotNull(exterior);
        Assert.NotNull(interior);
        Assert.Equal(typeof(Transform), exterior!.PropertyType);
        Assert.Equal(typeof(Transform), interior!.PropertyType);
        Assert.True(exterior.CanWrite);
        Assert.True(interior.CanWrite);
    }

    [Fact]
    public void Player_exposes_the_last_visited_property_and_the_free_call()
    {
        var lastVisited = typeof(S1API.Entities.Player).GetProperty(nameof(S1API.Entities.Player.LastVisitedProperty));
        var free = typeof(Player).GetMethod(nameof(Player.Free_Server), Type.EmptyTypes);

        Assert.NotNull(lastVisited);
        Assert.Equal(typeof(S1API.Property.PropertyWrapper), lastVisited!.PropertyType);
        Assert.True(lastVisited.CanRead);
        Assert.NotNull(free);
        Assert.Equal(typeof(void), free!.ReturnType);
    }
}
