# Native inventory

Production source files that the scanner matches as using a game, S1API, Unity or FishNet type, or as
looking up a member by reflection. A `declared` row names one member that lists what the file relies on;
some files have more, and the catalog holds the full set. A `review` row says why a file needs no list.

`NativeContractCatalogTests` checks that the declared rows and the catalog name the same files. To find a
matched file with no row, run `node tools/LocalDevelopment/native-inventory.mjs`.

| Source file | Declared in | Member | Status |
|---|---|---|---|
| tools/OrganizedCrime/Model/FishWarehouseInteriorShellDefinition.cs | tools/OrganizedCrime/Runtime/Native/NativeModelNameContracts.cs | NativeModelNameContracts.WarehouseShell | declared |
| tools/OrganizedCrime/Model/SyndicateHqIdentity.cs | tools/OrganizedCrime/Runtime/Native/NativeModelNameContracts.cs | NativeModelNameContracts.HqIdentity | declared |
| tools/OrganizedCrime/Persistence/Chapter3SaveCodec.cs | - | - | review: reads JSON save data; GetProperty here is JsonElement's |
| tools/OrganizedCrime/Persistence/Release1StorySaveCodec.cs | - | - | review: reads JSON save data; GetProperty here is JsonElement's |
| tools/OrganizedCrime/Runtime/Chapter3/Il2CppChapter3RaidWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Il2CppChapter3RaidWorld() | declared |
| tools/OrganizedCrime/Runtime/Chapter3ArthurAppearance.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3ArthurAppearance() | declared |
| tools/OrganizedCrime/Runtime/Chapter3ArthurNpc.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3ArthurNpc() | declared |
| tools/OrganizedCrime/Runtime/Chapter3ArthurResponsePatch.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3ArthurResponsePatch() | declared |
| tools/OrganizedCrime/Runtime/Chapter3DayClockAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3DayClockAdapter() | declared |
| tools/OrganizedCrime/Runtime/Chapter3JobQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3JobQuest() | declared |
| tools/OrganizedCrime/Runtime/Chapter3OvernightLineAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3OvernightLineAdapter() | declared |
| tools/OrganizedCrime/Runtime/Chapter3QaConsoleCommand.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter3QaConsoleCommand() | declared |
| tools/OrganizedCrime/Runtime/Chapter4/Chapter4Board.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter4Board() | declared |
| tools/OrganizedCrime/Runtime/Chapter4/FederalEnforcement.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.FederalEnforcement() | declared |
| tools/OrganizedCrime/Runtime/Chapter4/FederalRaidScene.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.FederalRaidScene() | declared |
| tools/OrganizedCrime/Runtime/Chapter4/OfficeCanvas.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.OfficeCanvas() | declared |
| tools/OrganizedCrime/Runtime/Chapter4DockScenery.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter4DockScenery() | declared |
| tools/OrganizedCrime/Runtime/Chapter4DockWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter4DockWorld() | declared |
| tools/OrganizedCrime/Runtime/Chapter4FreightOffice.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter4FreightOffice() | declared |
| tools/OrganizedCrime/Runtime/Chapter4Waterfront.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Chapter4Waterfront() | declared |
| tools/OrganizedCrime/Runtime/Composition/Chapter3Module.cs | tools/OrganizedCrime/Runtime/Native/NativeCompositionContracts.cs | NativeCompositionContracts.Chapter3Module() | declared |
| tools/OrganizedCrime/Runtime/Composition/IFishWarehousePropertyHost.cs | tools/OrganizedCrime/Runtime/Native/NativeCompositionContracts.cs | NativeCompositionContracts.IFishWarehousePropertyHost() | declared |
| tools/OrganizedCrime/Runtime/Composition/IOcEngineAdapters.cs | tools/OrganizedCrime/Runtime/Native/NativeCompositionContracts.cs | NativeCompositionContracts.IOcEngineAdapters() | declared |
| tools/OrganizedCrime/Runtime/Composition/MelonEngineAdapters.cs | tools/OrganizedCrime/Runtime/Native/NativeCompositionContracts.cs | NativeCompositionContracts.MelonEngineAdapters() | declared |
| tools/OrganizedCrime/Runtime/Composition/OcCompositionRoot.cs | - | - | review: builds the files that call the game; its own mentions are a class name, a key code and a log message |
| tools/OrganizedCrime/Runtime/FishWarehouseBuildSurfaceHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseBuildSurfaceHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseDeliveryRestorePatch.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseDeliveryRestorePatch() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseDockDeliveryBridgeHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseDockDeliveryBridgeHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseDockOccupantRefreshPatch.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseDockOccupantRefreshPatch() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseEmployeeInfrastructureTarget.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseEmployeeInfrastructureTarget() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseEmployeeReplayHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseEmployeeReplayHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseFrontageClearanceHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseFrontageClearanceHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseGarageCrossingHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseGarageCrossingHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseGarageJambHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseGarageJambHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseGarageOpeningHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseGarageOpeningHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseHudBannerTarget.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseHudBannerTarget() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseInteriorRoomHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseInteriorRoomHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseLightingHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseLightingHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseLoadingDockHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseLoadingDockHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseManagementCanvasPatch.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseManagementCanvasPatch() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseNativeEmployeeReplayAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseNativeEmployeeReplayAdapter() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseNativeGridPlacementPatches.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseNativeGridPlacementPatches() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseNativeNavigationHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseNativeNavigationHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseNativePropertyReplayAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseNativePropertyReplayAdapter() | declared |
| tools/OrganizedCrime/Runtime/FishWarehouseNativePropertyWriteGuardPatch.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehouseNativePropertyWriteGuardPatch() | declared |
| tools/OrganizedCrime/Runtime/FishWarehousePlayerSpawnTarget.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehousePlayerSpawnTarget() | declared |
| tools/OrganizedCrime/Runtime/FishWarehousePropertyBoundsHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehousePropertyBoundsHost() | declared |
| tools/OrganizedCrime/Runtime/FishWarehousePropertyCaptureService.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehousePropertyCaptureService() | declared |
| tools/OrganizedCrime/Runtime/FishWarehousePropertyLoadCapturePatch.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.FishWarehousePropertyLoadCapturePatch() | declared |
| tools/OrganizedCrime/Runtime/Il2CppChapter3CheckpointWorld.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.Il2CppChapter3CheckpointWorld() | declared |
| tools/OrganizedCrime/Runtime/Il2CppOcOfficerWorld.cs | - | - | review: passes calls on to the Police files |
| tools/OrganizedCrime/Runtime/LocalPressureHostLifecycleAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.LocalPressureHostLifecycleAdapter() | declared |
| tools/OrganizedCrime/Runtime/Multiplayer/OcHelloBroadcast.cs | tools/OrganizedCrime/Runtime/Native/NativePeerHandshakeContracts.cs | NativePeerHandshakeContracts.OcHelloBroadcast() | declared |
| tools/OrganizedCrime/Runtime/Multiplayer/OcOfficerPrefabClient.cs | - | - | review: compares behaviour names as text |
| tools/OrganizedCrime/Runtime/Multiplayer/OcPeerConnectionClassifier.cs | tools/OrganizedCrime/Runtime/Native/NativePeerHandshakeContracts.cs | NativePeerHandshakeContracts.OcPeerConnectionClassifier() | declared |
| tools/OrganizedCrime/Runtime/Multiplayer/OcPeerNetworkSession.cs | tools/OrganizedCrime/Runtime/Native/NativePeerHandshakeContracts.cs | NativePeerHandshakeContracts.OcPeerNetworkSession() | declared |
| tools/OrganizedCrime/Runtime/Multiplayer/OcPeerObserverHold.cs | tools/OrganizedCrime/Runtime/Native/NativeMultiplayerContracts.cs | NativeMultiplayerContracts.OcPeerObserverHold() | declared |
| tools/OrganizedCrime/Runtime/Multiplayer/WarehouseNetworkPrefab.cs | tools/OrganizedCrime/Runtime/Native/NativeMultiplayerContracts.cs | NativeMultiplayerContracts.WarehouseNetworkPrefab() | declared |
| tools/OrganizedCrime/Runtime/MultiplayerQaConsoleCommand.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.MultiplayerQaConsoleCommand() | declared |
| tools/OrganizedCrime/Runtime/Native/NativeCompositionContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativeContractCatalog.cs | - | - | review: lists every declaration |
| tools/OrganizedCrime/Runtime/Native/NativeContractCheck.cs | - | - | review: checks the declarations by reflection |
| tools/OrganizedCrime/Runtime/Native/NativeForcedWantedContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativeLiveProbeReaders.cs | tools/OrganizedCrime/Runtime/Native/NativeLiveProbeReaders.cs | NativeLiveProbeReaders.Contracts | declared |
| tools/OrganizedCrime/Runtime/Native/NativeMetadataEvidenceCheck.cs | - | - | review: reads assembly metadata and IL, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativeModelNameContracts.cs | - | - | review: declares contracts for two Model files that hold engine names as text |
| tools/OrganizedCrime/Runtime/Native/NativeMultiplayerContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativePeerHandshakeContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativeProtectionContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | - | - | review: holds declarations, calls nothing native |
| tools/OrganizedCrime/Runtime/NativePoliceDispatchAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.NativePoliceDispatchBoundary() | declared |
| tools/OrganizedCrime/Runtime/OcCheckpointSwapPatch.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcCheckpointSwapPatch() | declared |
| tools/OrganizedCrime/Runtime/OcCheckpointSwapState.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcCheckpointSwapState() | declared |
| tools/OrganizedCrime/Runtime/OcRelease1PhoneCallDefinition.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.OcRelease1PhoneCallDefinition() | declared |
| tools/OrganizedCrime/Runtime/Platform/FishNetHostGate.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.FishNetHostGate() | declared |
| tools/OrganizedCrime/Runtime/Platform/UnityLife.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.UnityLife() | declared |
| tools/OrganizedCrime/Runtime/Police/Il2CppOcPatrolNative.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.Il2CppOcPatrolNative() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerAttachmentCleanup.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcOfficerAttachmentCleanup() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerDiagnostics.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcOfficerDiagnostics() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerDutyBinder.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcOfficerDutyBinder() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerNativeLifetime.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcOfficerNativeLifetime() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerSpawner.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcOfficerSpawner() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerTemplateBuilder.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.OcOfficerTemplateBuilder() | declared |
| tools/OrganizedCrime/Runtime/Police/OcOfficerWorldContext.cs | - | - | review: holds game objects for the Police files, which declare what they use |
| tools/OrganizedCrime/Runtime/PoliceCustodyPatch.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.PoliceCustodyPatch() | declared |
| tools/OrganizedCrime/Runtime/Qa/FishWarehouseLampTuningQa.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.FishWarehouseLampTuningQa() | declared |
| tools/OrganizedCrime/Runtime/Qa/OwnerQaKeys.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.OwnerQaKeys() | declared |
| tools/OrganizedCrime/Runtime/Qa/Release1NpcRegistryDumpHarness.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1NpcRegistryDumpHarness() | declared |
| tools/OrganizedCrime/Runtime/Qa/S1ApiChapter3BeatProbeWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3BeatProbeWorld() | declared |
| tools/OrganizedCrime/Runtime/Release1ChiefCampbellNpc.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1ChiefCampbellNpc() | declared |
| tools/OrganizedCrime/Runtime/Release1DecisionPromptHost.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1DecisionPromptHost() | declared |
| tools/OrganizedCrime/Runtime/Release1IntroPresentation.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1PayphoneBanner() | declared |
| tools/OrganizedCrime/Runtime/Release1KeepTheLightsOffQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1KeepTheLightsOffQuest() | declared |
| tools/OrganizedCrime/Runtime/Release1LockdownGatePatch.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1LockdownGatePatch() | declared |
| tools/OrganizedCrime/Runtime/Release1MessagingNpcContract.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.IRelease1MessagingNpc() | declared |
| tools/OrganizedCrime/Runtime/Release1NellNpc.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1NellNpc() | declared |
| tools/OrganizedCrime/Runtime/Release1NellPortraitNpcIdPreference.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1NellPortraitNpcIdPreference() | declared |
| tools/OrganizedCrime/Runtime/Release1PresentationModePreference.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1ChiefPortraitNpcIdPreference() | declared |
| tools/OrganizedCrime/Runtime/Release1ProtectionGatePatch.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1ProtectionGatePatch() | declared |
| tools/OrganizedCrime/Runtime/Release1RoomWithNoNameQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1RoomWithNoNameQuest() | declared |
| tools/OrganizedCrime/Runtime/Release1ShortNoticeQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1ShortNoticeQuest() | declared |
| tools/OrganizedCrime/Runtime/Release1SmallCourtesyQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1SmallCourtesyQuest() | declared |
| tools/OrganizedCrime/Runtime/Release1TheEnvelopeQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1TheEnvelopeQuest() | declared |
| tools/OrganizedCrime/Runtime/Release1WrongAddressQuest.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.Release1WrongAddressQuest() | declared |
| tools/OrganizedCrime/Runtime/RuntimePropertyHost.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.RuntimePropertyHost() | declared |
| tools/OrganizedCrime/Runtime/RuntimePropertyReadiness.cs | tools/OrganizedCrime/Runtime/Native/NativeWarehouseContracts.cs | NativeWarehouseContracts.RuntimePropertyReadiness() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3ArthurPhone.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3ArthurPhone() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3ArthurRuntime.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3ArthurRuntime() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3ArthurSpeedControl.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3ArthurSpeedControl() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3ArthurVisitConditions.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3ArthurVisitConditions() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3BeatingWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3BeatingWorld() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3CurfewReader.cs | tools/OrganizedCrime/Runtime/Native/NativeForcedWantedContracts.cs | NativeForcedWantedContracts.CurfewReader() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3PlayerExposureReader.cs | tools/OrganizedCrime/Runtime/Native/NativeForcedWantedContracts.cs | NativeForcedWantedContracts.ExposureReader() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3ProductionDemandWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiChapter3ProductionDemandWorld() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3PursuitHold.cs | tools/OrganizedCrime/Runtime/Native/NativeForcedWantedContracts.cs | NativeForcedWantedContracts.PursuitHold() | declared |
| tools/OrganizedCrime/Runtime/S1ApiChapter3WantedWriter.cs | tools/OrganizedCrime/Runtime/Native/NativeForcedWantedContracts.cs | NativeForcedWantedContracts.WantedWriter() | declared |
| tools/OrganizedCrime/Runtime/S1ApiRelease1NativePresentation.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiRelease1NativePresentation() | declared |
| tools/OrganizedCrime/Runtime/S1ApiRelease1PhoneCallQueue.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiRelease1PhoneCallQueue() | declared |
| tools/OrganizedCrime/Runtime/S1ApiRelease1ProtectionCheckpointWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeProtectionContracts.cs | NativeProtectionContracts.CheckpointWorld() | declared |
| tools/OrganizedCrime/Runtime/S1ApiRelease1SmallCourtesyWorld.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1ApiCloseRegistration() | declared |
| tools/OrganizedCrime/Runtime/S1CartelStatusSource.cs | tools/OrganizedCrime/Runtime/Native/NativeStoryContracts.cs | NativeStoryContracts.S1CartelStatusSource() | declared |
| tools/OrganizedCrime/Runtime/SyndicateHqDoorObserver.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.SyndicateHqDoorListenerRegistration() | declared |
| tools/OrganizedCrime/Runtime/SyndicateHqHostContextAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.SyndicateHqHostContextAdapter() | declared |
| tools/OrganizedCrime/Runtime/SyndicateHqInteriorRuntime.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.SyndicateHqInteriorRuntime() | declared |
| tools/OrganizedCrime/Runtime/SyndicateHqNativeStorageBoundary.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.SyndicateHqNativeStorageBoundary() | declared |
| tools/OrganizedCrime/Runtime/SyndicateHqRuntimeService.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.SyndicateHqNativePlayerTransport() | declared |
| tools/OrganizedCrime/Runtime/SyndicateHqStorageLoadPatch.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.SyndicateHqStorageLoadContextAdapter() | declared |
| tools/OrganizedCrime/Runtime/UnityNativeNavigationAdapter.cs | tools/OrganizedCrime/Runtime/Native/NativePoliceHqContracts.cs | NativePoliceHqContracts.UnityNativeNavigationAdapter() | declared |
