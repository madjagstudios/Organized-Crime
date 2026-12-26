using System.Collections;
using System.Reflection;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Oc157RemainingDoubleCharacterizationTests
{
    public static IEnumerable<object[]> Copies()
    {
        yield return new object[] { "OrganizedCrime.Tests.BoundSaveFolderFaultTests+FakeContext", "FakeEpoch11HostContext", 1, "11111111-1111-1111-1111-111111111111" };
        yield return new object[] { "OrganizedCrime.Tests.Release1MissionCommandCharacterizationTests+FakeContext", "FakeEpoch53HostContext", 1, "53535353-5353-5353-5353-535353535353" };
        yield return new object[] { "OrganizedCrime.Tests.Release1StoryLoadReconcileTests+FakeContext", "FakeEpoch44HostContext", 1, "44444444-4444-4444-4444-444444444444" };
        yield return new object[] { "OrganizedCrime.Tests.Release1KeepTheLightsOffHarness+FakeContext", "FakeEpoch88HostContext", 1, "88888888-8888-8888-8888-888888888888" };
        yield return new object[] { "OrganizedCrime.Tests.Release1KeepTheLightsOffStoryTests+FakeContext", "FakeEpoch73HostContext", 1, "73737373-7373-7373-7373-737373737373" };
        yield return new object[] { "OrganizedCrime.Tests.Release1RoomWithNoNameHarness+FakeContext", "FakeEpoch77HostContext", 1, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ShortNoticeHarness+FakeContext", "FakeEpoch77HostContext", 1, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ShortNoticeStoryTests+FakeContext", "FakeEpoch73HostContext", 1, "73737373-7373-7373-7373-737373737373" };
        yield return new object[] { "OrganizedCrime.Tests.Release1SmallCourtesyMissionServiceTests+FakeContext", "FakeEpoch51HostContext", 1, "51515151-5151-5151-5151-515151515151" };
        yield return new object[] { "OrganizedCrime.Tests.Release1SmallCourtesyStoryTests+FakeContext", "FakeEpoch51HostContext", 1, "51515151-5151-5151-5151-515151515151" };
        yield return new object[] { "OrganizedCrime.Tests.Release1WrongAddressHarness+FakeContext", "FakeEpoch77HostContext", 1, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Release1WrongAddressStoryTests+FakeContext", "FakeEpoch62HostContext", 1, "62626262-6262-6262-6262-626262626262" };
        yield return new object[] { "OrganizedCrime.Tests.SidecarNullFailureMessageTests+FakeContext", "FakeEpoch11HostContext", 1, "11111111-1111-1111-1111-111111111111" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakeContext", "FakeEpoch77HostContext", 2, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakeContext", "FakeEpoch77HostContext", 2, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3BeatProbeTests+FakeContext", "FakeEpoch77HostContext", 2, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehouseCapacityTests+FakeContext", "FakeEpoch77HostContext", 2, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehousePurchaseRuntimeTests+FakeContext", "FakeEpoch77HostContext", 2, "77777777-7777-7777-7777-777777777777" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakePresence", "FakeActiveHqPresence", 3, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakePresence", "FakeActiveHqPresence", 3, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakeConditions", "FakeArthurVisitConditions", 4, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakeConditions", "FakeArthurVisitConditions", 4, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakePhone", "FakeArthurPhone", 5, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakePhone", "FakeArthurPhone", 5, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakeArthurWorld", "FakeArthurVisitWorld", 6, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakeArthurWorld", "FakeArthurVisitWorld", 6, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurHarnessTests+FakePresence", "FakeInactiveHqPresence", 7, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitPumpTests+FakePresence", "FakeInactiveHqPresence", 7, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3CashRuntimeTests+CaptureWallet", "CaptureCreditWallet", 8, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ShutdownTests+CaptureWallet", "CaptureCreditWallet", 8, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3StorageRuntimeTests+DuringCreditWallet", "CaptureCreditWallet", 8, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3CheckpointServiceTests+FakeLedger", "FakeReadOnlyPressureLedger", 9, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefProtectionServiceTests+ProtectionLedger", "FakeReadOnlyPressureLedger", 9, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefServiceTierTests+TierLedger", "FakeReadOnlyPressureLedger", 9, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3DeadDropRuntimeTests+FakeContext", "FakeEpoch66HostContext", 10, "66666666-6666-6666-6666-666666666666" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3EmergencySupplyRuntimeTests+FakeContext", "FakeEpoch66HostContext", 10, "66666666-6666-6666-6666-666666666666" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationEndToEndTests+FakeContext", "FakeEpoch66HostContext", 10, "66666666-6666-6666-6666-666666666666" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ProductionDemandRuntimeTests+FakeContext", "FakeEpoch66HostContext", 10, "66666666-6666-6666-6666-666666666666" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationCommandRouterTests+FakeOwnership", "FakeWarehouseOwnership", 12, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationServiceTests+FakeOwnership", "FakeWarehouseOwnership", 12, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ProductionDemandRuntimeTests+FakeOwnership", "FakeWarehouseOwnership", 12, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WeeklyCutsRuntimeTests+FakeOwnership", "FakeWarehouseOwnership", 12, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationCommandRouterTests+FakeWallet", "FakeDebitWallet", 13, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationEndToEndTests+FakeWallet", "FakeDebitWallet", 13, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationProjectorTests+FakeWallet", "FakeDebitWallet", 13, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationServiceTests+FakeWallet", "FakeDebitWallet", 13, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RaidLifecycleTests+Context", "FakeEmptyEpochHostContext", 14, "" };
        yield return new object[] { "OrganizedCrime.Tests.OcPatrolRosterTests+Context", "FakeEmptyEpochHostContext", 14, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3StorageMinorFollowupTests+HostContext", "FakeAuthorityHostContext", 15, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3StorageRuntimeTests+HostContext", "FakeAuthorityHostContext", 15, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehouseCapacityTests+FakeAcquisition", "FakeWarehouseAcquisition", 16, "" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehousePurchaseRuntimeTests+FakeAcquisition", "FakeWarehouseAcquisition", 16, "" };
        yield return new object[] { "OrganizedCrime.Tests.CheckpointWarnOnceTests+StoryContext", "FakeFreshEpochHostContext", 17, "" };
        yield return new object[] { "OrganizedCrime.Tests.CheckpointWarnOnceTests+Ch3Context", "FakeFreshEpochHostContext", 17, "" };
        yield return new object[] { "OrganizedCrime.Tests.Oc174ReviewRecoveryTests+ChiefWorld", "FakeUnsupportedChiefWorld", 19, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefServiceTierTests+TierWorld", "FakeUnsupportedChiefWorld", 19, "" };
        yield return new object[] { "OrganizedCrime.Tests.PhoneCallPresentationContractTests+RecordingQueue", "RecordingProofCallQueue", 20, "" };
        yield return new object[] { "OrganizedCrime.Tests.PhoneCallProofRuntimeTests+RecordingQueue", "RecordingProofCallQueue", 20, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefCompositionTests+LedgerHarness", "FakeWipingPressureLedger", 21, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefSettledDrainRegressionTests+LedgerHarness", "FakeWipingPressureLedger", 21, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefCompositionTests+CompositionFakeWorld", "FakeChiefCompositionWorld", 22, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefSettledDrainRegressionTests+CompositionFakeWorld", "FakeChiefCompositionWorld", 22, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefCompositionTests+FakeNative", "FakeChiefNativePresentation", 23, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefSettledDrainRegressionTests+FakeNative", "FakeChiefNativePresentation", 23, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefForcedWantedTests+FakeLedger", "FakeCountingPressureLedger", 24, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ChiefServiceTests+LedgerHarness", "FakeCountingPressureLedger", 24, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1KeepTheLightsOffHarness+FakeCue", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1PhonePresentationAttemptTests+CueFake", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1RoomWithNoNameHarness+FakeCue", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ShortNoticeHarness+FakeCue", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1TheEnvelopeHarness+FakeCue", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1TransitionPublisherServiceTests+CueFake", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1WrongAddressHarness+FakeCue", "FakePayphoneCue", 25, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1PresentationCommandRouterTests+ReaderFake", "FakeUnlockedReader", 26, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ProductionCompositionTests+ReaderFake", "FakeUnlockedReader", 26, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1PresentationCommandRouterTests+QueueFake", "FakeCountingPhoneQueue", 27, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ProductionCompositionTests+QueueFake", "FakeCountingPhoneQueue", 27, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1PresentationProjectorTests+FakeContext", "FakeMutableHostContext", 28, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1TransitionPublisherServiceTests+FakeContext", "FakeMutableHostContext", 28, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1StoryReviewCorrectionTests+BoundRepository", "FakeBoundStoryRepository", 29, "" };
        yield return new object[] { "OrganizedCrime.Tests.Release1StoryThirdReviewCorrectionTests+BoundRepository", "FakeBoundStoryRepository", 29, "" };
    }

    [Theory]
    [MemberData(nameof(Copies))]
    public void Oc157_remaining_copy_preserves_defaults_effects_and_failure_policy(
        string original, string replacement, int group, string epoch)
    {
        var assembly = GetType().Assembly;
        var type = assembly.GetType(original) ?? assembly.GetType("OrganizedCrime.Tests.TestKit." + replacement);
        Assert.NotNull(type);
        var context = new Release1StoryHostContextSnapshot(Guid.NewGuid(), 3, "test-player", Path.GetTempPath());
        var order = new List<string>();
        object[] args = group switch
        {
            8 => new object[] { new CreditOrderProbe(order), (Action)(() => order.Add("capture")) },
            26 => new object[] { context },
            29 => new object[] { "bound-folder" },
            _ => Array.Empty<object>()
        };
        var fake = Activator.CreateInstance(type!, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null, args, null)!;
        switch (group)
        {
            case 1: case 2: case 10: case 14: case 15: case 17: case 28:
                CheckContext(fake, group, epoch, context); break;
            case 3: case 7:
                var presence = (IChapter3HqPresence)fake;
                Assert.Equal(group == 3, presence.ChapterActive);
                Assert.False(presence.PlayerInsideHq);
                Set(fake, "Chapter", group != 3); Set(fake, "Inside", true);
                Assert.Equal(group != 3, presence.ChapterActive); Assert.True(presence.PlayerInsideHq);
                break;
            case 4:
                var conditions = (IChapter3ArthurVisitConditions)fake;
                Assert.True(conditions.TryRead(out var clear));
                Assert.Equal(new Chapter3ArthurVisitConditions(true, true, true, "on foot, outdoors, clear of pursuit"), clear);
                Set(fake, "Readable", false); Set(fake, "OnFoot", false); Set(fake, "Detail", "blocked");
                Assert.False(conditions.TryRead(out var blocked)); Assert.False(blocked.OnFoot); Assert.Equal("blocked", blocked.Detail);
                break;
            case 5:
                var phone = (IChapter3ArthurPhone)fake;
                var stages = new List<string> { "one" };
                Assert.True(phone.TryCall(default, stages, 7, out var reason)); Assert.Equal("called", reason);
                stages.Add("two");
                var calls = (IList)Get(fake, "Calls")!;
                Assert.Single(calls.Cast<object>());
                Assert.Equal(new[] { "one" }, (IReadOnlyList<string>)Get(calls[0]!, "Stages")!);
                Set(fake, "Succeed", false);
                Assert.False(phone.TryCall(default, stages, 8, out reason)); Assert.Equal("the phone failed.", reason);
                Assert.Single(calls.Cast<object>()); break;
            case 6: CheckArthur(fake); break;
            case 8:
                var captured = (IChapter3Wallet)fake;
                Assert.Equal(Chapter3WalletDebit.Short, captured.TryDebit(9));
                Assert.Equal(new[] { "debit:9" }, order); order.Clear();
                Assert.Equal(Chapter3WalletCredit.Credited, captured.TryCredit(12));
                Assert.Equal(new[] { "capture", "credit:12" }, order); break;
            case 9: case 21: case 24: CheckLedger(fake, group); break;
            case 12:
                var ownership = (IChapter3WarehouseOwnership)fake;
                Assert.False(ownership.IsOwned()); Set(fake, "Owned", true); Assert.True(ownership.IsOwned()); break;
            case 13:
                var wallet = (IChapter3Wallet)fake;
                Assert.Equal(0, Get(fake, "Balance"));
                Assert.Equal(Chapter3WalletDebit.Short, wallet.TryDebit(1));
                Set(fake, "Balance", 10);
                Assert.Equal(Chapter3WalletDebit.Debited, wallet.TryDebit(7)); Assert.Equal(3, Get(fake, "Balance"));
                Assert.Equal(Chapter3WalletDebit.Short, wallet.TryDebit(4)); Assert.Equal(3, Get(fake, "Balance"));
                Assert.Equal(Chapter3WalletCredit.Unavailable, wallet.TryCredit(4));
                Assert.Equal(new[] { 1, 7, 4 }, (List<int>)Get(fake, "Debits")!); break;
            case 16:
                var acquisition = (IChapter3WarehouseAcquisition)fake;
                Assert.False(acquisition.IsOwned()); Assert.True(acquisition.IsOwnershipSettled()); Assert.True(acquisition.CanAcquire());
                Set(fake, "AcquireResult", false); Assert.False(acquisition.TryAcquire()); Assert.False(acquisition.IsOwned());
                Set(fake, "AcquireResult", true); Assert.True(acquisition.TryAcquire()); Assert.True(acquisition.IsOwned());
                Assert.Equal(new[] { "acquire", "acquire" }, (List<string>)Get(fake, "Calls")!); break;
            case 19:
                var unsupported = (IChiefWorld)fake;
                Assert.Throws<NotSupportedException>(() => unsupported.TryReadContext(out _));
                Assert.Throws<NotSupportedException>(() => unsupported.TryReadCashBalance(out _));
                Assert.Throws<NotSupportedException>(() => unsupported.TryEngageLockdown(out _)); break;
            case 20:
                var queue = (IPhoneCallQueue)fake;
                Assert.Equal(true, Get(fake, "IsAvailable")); Assert.True(queue.TryQueue(null!));
                Set(fake, "IsAvailable", false); Assert.False(queue.TryQueue(null!));
                Assert.Single(((IList)Get(fake, "Requests")!).Cast<object>()); break;
            case 22: CheckChief(fake); break;
            case 23: CheckNative((IRelease1NativePresentation)fake, fake); break;
            case 25:
                var cue = (IRelease1PayphoneCue)fake;
                Assert.True(cue.TryShow("one")); cue.End("one"); cue.Reconcile("two"); cue.Dispose();
                Assert.True(cue.TryShow("after-dispose")); break;
            case 26:
                var reader = (IRelease1PostBenziesUnlockReader)fake;
                Assert.Equal(Release1PostBenziesUnlockReadStatus.Unlocked, reader.TryRead(out var snapshot));
                Assert.Equal(Release1PostBenziesUnlockReadStatus.Unlocked, reader.TryRead(out var again));
                Assert.Equal(snapshot, again);
                Assert.Contains(context.PlayerId, snapshot.ToString()); break;
            case 27:
                var counting = (IRelease1PhoneCallQueue)fake;
                Assert.Equal(0, Get(fake, "Invocations")); Assert.True(counting.IsAvailable(null!));
                counting.Invoke(null!); counting.Invoke(null!); Assert.Equal(2, Get(fake, "Invocations")); break;
            case 29:
                var repository = (IRelease1StoryRepository)fake;
                Assert.Equal("bound-folder", ((IRelease1StorySaveFolderBoundRepository)fake).BoundSaveFolder);
                Assert.Equal(Release1StoryStoreLoadStatus.Empty, repository.Load().Status);
                var state = Release1StoryState.CreateAccepted("player", Release1LogicalCorrelation.Create("player", Release1MissionCatalog.IntroScopeKey, 0, Release1TransitionKind.IntroAccepted, "receipt").Value);
                Assert.True(repository.Update(state).Succeeded); Assert.Same(state, repository.Load().Envelope!.Story);
                Assert.True(repository.Update(null).Succeeded); Assert.Null(Get(fake, "StoredState"));
                Assert.Equal(Release1StoryStoreLoadStatus.Empty, repository.Load().Status); break;
        }
    }

    private static void CheckContext(object fake, int group, string epoch, Release1StoryHostContextSnapshot configured)
    {
        var host = (IRelease1StoryHostContext)fake;
        Assert.Equal(Release1StoryHostContextReadStatus.Ready, host.TryRead(out var first));
        Assert.Equal(Release1StoryHostContextReadStatus.Ready, host.TryRead(out var second));
        if (group == 28)
        {
            Assert.Equal(default, first);
            Set(fake, "Snapshot", configured); Set(fake, "Status", Release1StoryHostContextReadStatus.NotAuthoritative);
            Assert.Equal(Release1StoryHostContextReadStatus.NotAuthoritative, host.TryRead(out var denied));
            Assert.Equal(configured, denied); return;
        }
        Assert.Equal(Path.GetTempPath(), first.ActiveSaveFolder); Assert.Equal(1, first.LoadEpoch);
        Assert.Equal(group is 14 or 15 ? "player" : "76561190000000001", first.PlayerId);
        if (group == 17) { Assert.NotEqual(Guid.Empty, first.SessionEpoch); Assert.NotEqual(first.SessionEpoch, second.SessionEpoch); }
        else
        {
            Assert.Equal(first, second);
            Assert.Equal(group == 14 ? Guid.Empty : group == 15 ? Guid.Parse("66666666-6666-6666-6666-666666666666") : Guid.Parse(epoch), first.SessionEpoch);
        }
        if (group == 15)
        {
            Set(fake, "Ready", false);
            Assert.Equal(Release1StoryHostContextReadStatus.NotAuthoritative, host.TryRead(out var denied));
            Assert.Equal(first, denied);
        }
    }

    private static void CheckLedger(object fake, int group)
    {
        Assert.Null(Call(fake, "Read", "any"));
        var state = new LocalPressureState(60, true, null, null, null, "player", null, null, 4);
        Set(fake, "State", state);
        var epoch = Guid.NewGuid(); Set(fake, "SessionEpoch", epoch); Set(fake, "LoadEpoch", 8L);
        var args = new object?[] { null, null };
        Assert.Equal(true, Call(fake, "Epochs", args)); Assert.Equal(epoch, args[0]); Assert.Equal(8L, args[1]);
        Assert.Same(state, Call(fake, "Read", "unrelated-player"));
        var result = (LocalPressureEvidenceWriteResult)Call(fake, "Wipe", "player")!;
        Assert.True(result.Accepted);
        if (group == 21)
        {
            var wiped = (LocalPressureState)Get(fake, "State")!;
            Assert.Equal(0, wiped.LocalHeat); Assert.False(wiped.KnownOffender); Assert.Equal(5, wiped.Revision);
        }
        else Assert.Same(state, Get(fake, "State"));
        if (group != 9)
        {
            Assert.Equal(1, Get(fake, "WipeCalls"));
            Set(fake, "State", state);
            Set(fake, "WipeResult", new LocalPressureEvidenceWriteResult(false, LocalPressureEvidenceWriteRejectReason.None, null, "denied"));
            Assert.False(((LocalPressureEvidenceWriteResult)Call(fake, "Wipe", "player")!).Accepted);
            Assert.Same(state, Get(fake, "State")); Assert.Equal(2, Get(fake, "WipeCalls"));
        }
    }

    private static void CheckArthur(object fake)
    {
        var world = (IChapter3ArthurWorld)fake;
        Assert.True(world.HasAuthority); Assert.False(world.PollArthurImpact());
        Assert.Equal(Chapter3ArthurReadStatus.Ready, world.TryReadArthur(out var before));
        Assert.Equal(Chapter3ArthurReadStatus.Ready, world.TryReadArthur(out var again)); Assert.Equal(before, again);
        Set(fake, "HasAuthority", false); Assert.False(world.HasAuthority);
        Assert.Equal(Chapter3ArthurMutationStatus.Succeeded, world.TryComeArthur(out var reason)); Assert.Equal("coming", reason);
        var failed = Enum.GetValues<Chapter3ArthurMutationStatus>().First(s => s != Chapter3ArthurMutationStatus.Succeeded);
        Set(fake, "ComeStatus", failed); Assert.Equal(failed, world.TryComeArthur(out reason)); Assert.Equal("the come failed.", reason);
        Assert.Equal(Chapter3ArthurMutationStatus.Succeeded, world.TrySayArthur("hello", out _));
        Assert.Equal(Chapter3ArthurMutationStatus.Succeeded, world.TryParkArthur(out _));
        Assert.Equal(new[] { "come", "come", "say:hello", "park" }, (List<string>)Get(fake, "Mutations")!);
        Assert.Equal(new[] { "hello" }, (List<string>)Get(fake, "SaidTexts")!);
        Assert.Equal(Chapter3ArthurReadStatus.Ready, world.TryReadArthur(out again)); Assert.Equal(before, again);
    }

    private static void CheckChief(object fake)
    {
        var world = (IChiefWorld)fake;
        Assert.Equal(Release1SmallCourtesyWorldReadStatus.Ready, world.TryReadCashBalance(out var balance)); Assert.Equal(100000f, balance);
        Assert.Equal(Release1SmallCourtesyWorldReadStatus.Ready, world.TryReadCanonicalTotalMinutes(out var time)); Assert.Equal(0, time);
        Set(fake, "TotalMinutes", null);
        Assert.Equal(Release1SmallCourtesyWorldReadStatus.Unavailable, world.TryReadCanonicalTotalMinutes(out time)); Assert.Equal(0, time);
        Assert.Equal(Release1SmallCourtesyWorldMutationStatus.Succeeded, world.TryDebitCashBalance(-10));
        Set(fake, "DebitResult", Release1SmallCourtesyWorldMutationStatus.Unavailable);
        Assert.Equal(Release1SmallCourtesyWorldMutationStatus.Unavailable, world.TryDebitCashBalance(-20));
        Assert.Equal(99990f, Get(fake, "CashBalance")); Assert.Equal(2, Get(fake, "DebitCalls")); Assert.Equal(-20f, Get(fake, "LastDebitAmount"));
        Set(fake, "EngageReason", "engage"); Set(fake, "ReleaseReason", "release");
        Assert.Equal(Release1SmallCourtesyWorldMutationStatus.Succeeded, world.TryEngageLockdown(out var reason)); Assert.Equal("engage", reason);
        Assert.Equal(Release1SmallCourtesyWorldMutationStatus.Succeeded, world.TryReleaseLockdown(out reason)); Assert.Equal("release", reason);
        Assert.Equal(1, Get(fake, "EngageCalls")); Assert.Equal(1, Get(fake, "ReleaseCalls"));
        Assert.Throws<NotSupportedException>(() => world.TryChangeCashBalance(1));
    }

    private static void CheckNative(IRelease1NativePresentation native, object fake)
    {
        Assert.Equal(Release1NativePresentationStatus.Succeeded, native.TrySendMessage("first"));
        native.TryReadSentMessages(out var messages); native.TrySendMessage("second");
        Assert.Equal(new[] { "first" }, messages);
        var called = 0;
        var decision = new Release1LabeledDecision("id", "prompt", new[] { new Release1LabeledDecisionOption("yes", () => called++) });
        native.TrySetLabeledDecision(decision); native.TrySetLabeledDecision(decision);
        Assert.Equal(2, Get(fake, "SetDecisionCalls"));
        native.TryReadSentMessages(out messages); Assert.Equal(new[] { "first", "second", "prompt" }, messages);
        ((Dictionary<string, Action>)Get(fake, "LastLabeledCallbacks")!)["yes"](); Assert.Equal(1, called);
        native.TryClearDecision(); native.TryReadDecision(out var observed); Assert.Null(observed);
        Assert.Single((Dictionary<string, Action>)Get(fake, "LastLabeledCallbacks")!);
        Assert.Throws<NotSupportedException>(() => native.TryReadQuest("key", out _));
        Assert.Throws<NotSupportedException>(() => native.TryApplyQuest(null!));
        Assert.Throws<NotSupportedException>(() => native.TryEndQuest("key"));
    }

    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static object? Get(object obj, string name) => obj.GetType().GetProperty(name, Flags)?.GetValue(obj) ?? obj.GetType().GetField(name, Flags)?.GetValue(obj);
    private static void Set(object obj, string name, object? value)
    {
        if (obj.GetType().GetProperty(name, Flags) is { } property) property.SetValue(obj, value);
        else obj.GetType().GetField(name, Flags)!.SetValue(obj, value);
    }
    private static object? Call(object obj, string name, params object?[] args) => obj.GetType().GetMethod(name, Flags)!.Invoke(obj, args);
    private sealed class CreditOrderProbe : IChapter3Wallet
    {
        private readonly List<string> _order;
        internal CreditOrderProbe(List<string> order) => _order = order;
        public Chapter3WalletDebit TryDebit(int amount) { _order.Add("debit:" + amount); return Chapter3WalletDebit.Short; }
        public Chapter3WalletCredit TryCredit(int amount) { _order.Add("credit:" + amount); return Chapter3WalletCredit.Credited; }
    }
}
