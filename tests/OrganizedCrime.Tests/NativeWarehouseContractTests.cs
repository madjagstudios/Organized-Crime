using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeWarehouseContractTests
{
    [Theory]
    [InlineData("FishWarehouseBuildSurfaceHost")]
    [InlineData("FishWarehouseDeliveryRestorePatch")]
    [InlineData("FishWarehouseDockDeliveryBridgeHost")]
    [InlineData("FishWarehouseDockOccupantRefreshPatch")]
    [InlineData("FishWarehouseEmployeeInfrastructureTarget")]
    [InlineData("FishWarehouseEmployeeReplayHost")]
    [InlineData("FishWarehouseFrontageClearanceHost")]
    [InlineData("FishWarehouseGarageCrossingHost")]
    [InlineData("FishWarehouseGarageJambHost")]
    [InlineData("FishWarehouseGarageOpeningHost")]
    [InlineData("FishWarehouseHudBannerTarget")]
    [InlineData("FishWarehouseInteriorRoomHost")]
    [InlineData("FishWarehouseLightingHost")]
    [InlineData("FishWarehouseLoadingDockHost")]
    [InlineData("FishWarehouseManagementCanvasPatch")]
    [InlineData("FishWarehouseNativeEmployeeReplayAdapter")]
    [InlineData("FishWarehouseNativeGridPlacementPatches")]
    [InlineData("FishWarehouseNativeNavigationHost")]
    [InlineData("FishWarehouseNativePropertyReplayAdapter")]
    [InlineData("FishWarehouseNativePropertyWriteGuardPatch")]
    [InlineData("FishWarehousePlayerSpawnTarget")]
    [InlineData("FishWarehousePropertyBoundsHost")]
    [InlineData("FishWarehousePropertyCaptureService")]
    [InlineData("FishWarehousePropertyLoadCapturePatch")]
    [InlineData("RuntimePropertyHost")]
    [InlineData("RuntimePropertyReadiness")]
    public void Oc156_warehouse_consumer_full_shapes_match_referenced_metadata(string consumer)
    {
        var contracts = consumer switch
        {
            "FishWarehouseBuildSurfaceHost" => NativeWarehouseContracts.FishWarehouseBuildSurfaceHost(),
            "FishWarehouseDeliveryRestorePatch" => NativeWarehouseContracts.FishWarehouseDeliveryRestorePatch(),
            "FishWarehouseDockDeliveryBridgeHost" => NativeWarehouseContracts.FishWarehouseDockDeliveryBridgeHost(),
            "FishWarehouseDockOccupantRefreshPatch" => NativeWarehouseContracts.FishWarehouseDockOccupantRefreshPatch(),
            "FishWarehouseEmployeeInfrastructureTarget" => NativeWarehouseContracts.FishWarehouseEmployeeInfrastructureTarget(),
            "FishWarehouseEmployeeReplayHost" => NativeWarehouseContracts.FishWarehouseEmployeeReplayHost(),
            "FishWarehouseFrontageClearanceHost" => NativeWarehouseContracts.FishWarehouseFrontageClearanceHost(),
            "FishWarehouseGarageCrossingHost" => NativeWarehouseContracts.FishWarehouseGarageCrossingHost(),
            "FishWarehouseGarageJambHost" => NativeWarehouseContracts.FishWarehouseGarageJambHost(),
            "FishWarehouseGarageOpeningHost" => NativeWarehouseContracts.FishWarehouseGarageOpeningHost(),
            "FishWarehouseHudBannerTarget" => NativeWarehouseContracts.FishWarehouseHudBannerTarget(),
            "FishWarehouseInteriorRoomHost" => NativeWarehouseContracts.FishWarehouseInteriorRoomHost(),
            "FishWarehouseLightingHost" => NativeWarehouseContracts.FishWarehouseLightingHost(),
            "FishWarehouseLoadingDockHost" => NativeWarehouseContracts.FishWarehouseLoadingDockHost(),
            "FishWarehouseManagementCanvasPatch" => NativeWarehouseContracts.FishWarehouseManagementCanvasPatch(),
            "FishWarehouseNativeEmployeeReplayAdapter" => NativeWarehouseContracts.FishWarehouseNativeEmployeeReplayAdapter(),
            "FishWarehouseNativeGridPlacementPatches" => NativeWarehouseContracts.FishWarehouseNativeGridPlacementPatches(),
            "FishWarehouseNativeNavigationHost" => NativeWarehouseContracts.FishWarehouseNativeNavigationHost(),
            "FishWarehouseNativePropertyReplayAdapter" => NativeWarehouseContracts.FishWarehouseNativePropertyReplayAdapter(),
            "FishWarehouseNativePropertyWriteGuardPatch" => NativeWarehouseContracts.FishWarehouseNativePropertyWriteGuardPatch(),
            "FishWarehousePlayerSpawnTarget" => NativeWarehouseContracts.FishWarehousePlayerSpawnTarget(),
            "FishWarehousePropertyBoundsHost" => NativeWarehouseContracts.FishWarehousePropertyBoundsHost(),
            "FishWarehousePropertyCaptureService" => NativeWarehouseContracts.FishWarehousePropertyCaptureService(),
            "FishWarehousePropertyLoadCapturePatch" => NativeWarehouseContracts.FishWarehousePropertyLoadCapturePatch(),
            "RuntimePropertyHost" => NativeWarehouseContracts.RuntimePropertyHost(),
            "RuntimePropertyReadiness" => NativeWarehouseContracts.RuntimePropertyReadiness(),
            _ => throw new ArgumentOutOfRangeException(nameof(consumer)),
        };
        Assert.NotEmpty(contracts);
        Assert.All(contracts, contract => Assert.Equal(consumer, contract.Consumer));
        var report = NativeContractCheck.Verify(contracts);
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(contracts.Count, report.OkCount);
    }
}
