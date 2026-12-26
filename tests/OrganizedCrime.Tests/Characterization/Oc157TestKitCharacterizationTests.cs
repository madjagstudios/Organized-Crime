using System.Reflection;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using Xunit;

namespace OrganizedCrime.Tests;

// OC-157: each row exercises an original double before extraction and its exact
// shared replacement afterwards. Assertions and rows are unchanged by migration.
public sealed class Oc157TestKitCharacterizationTests
{
    public static IEnumerable<object[]> Copies()
    {
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3BeatProbeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3CheckpointServiceTests+Ch3FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3DeadDropRuntimeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3EmergencySupplyRuntimeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationCommandRouterTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationEndToEndTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationProjectorTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationServiceTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ProductionDemandRuntimeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RecoveryRuntimeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehouseCapacityTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehousePurchaseRuntimeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WeeklyCutsRuntimeTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.DeliveryHoldWarnOnceTests+FakeRepository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.CompositionFakeChapter3Repository", "FakeChapter3Repository", "chapter" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3DeadDropRuntimeTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3EmergencySupplyRuntimeTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationCommandRouterTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationEndToEndTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationProjectorTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationServiceTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ProductionDemandRuntimeTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RecoveryRuntimeTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehouseCapacityTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehousePurchaseRuntimeTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.DeliveryHoldWarnOnceTests+FakeClock", "FakeClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakeClock", "FakeAlwaysReadableClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakeClock", "FakeAlwaysReadableClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3BeatProbeTests+FakeClock", "FakeAlwaysReadableClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.CompositionFakeClock", "FakeAlwaysReadableClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.BoundSaveFolderFaultTests+FakeClock", "FakeFixedDay11Clock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.SidecarNullFailureMessageTests+FakeClock", "FakeFixedDay11Clock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3CashServiceTests+Clock", "FakeMutableDay11Clock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ShutdownServiceTests+Clock", "FakeMutableDay11Clock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RaidLifecycleTests+Clock", "FakeZeroClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ShutdownInitialTests+Clock", "FakeZeroClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.OcPatrolRosterTests+Clock", "FakeZeroClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3SweepRuntimeTests+Clock", "FakeSweepClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Oc175SessionPolishTests+Clock", "FakeSweepClock", "clock" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurBeatingTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ArthurVisitEngineTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3BeatProbeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3CheckpointServiceTests+Ch3FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3DeadDropRuntimeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3EmergencySupplyRuntimeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationCommandRouterTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationEndToEndTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationProjectorTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3PresentationServiceTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ProductionDemandRuntimeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RecoveryRuntimeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RuntimeServiceTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehouseCapacityTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WarehousePurchaseRuntimeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3WeeklyCutsRuntimeTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.DeliveryHoldWarnOnceTests+FakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.CompositionFakeGate", "FakeStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.BoundSaveFolderFaultTests+FakeGate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3CashServiceTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3DemandReceiptTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3RaidLifecycleTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ShutdownInitialTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3ShutdownServiceTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3StorageMinorFollowupTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3StorageServiceTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3SweepRuntimeTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.CheckpointWarnOnceTests+Ch3Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Oc175SessionPolishTests+Gate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.SidecarNullFailureMessageTests+FakeGate", "FakeOpenStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3SplitCharacterizationTests+FakeGate", "FakeClosedStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.OcOfficerRosterCompositionTests+FakeGate", "FakeClosedStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.OcPatrolRosterTests+Gate", "FakeClosedStoryGate", "gate" };
        yield return new object[] { "OrganizedCrime.Tests.Release1KeepTheLightsOffHarness+FakeRepository", "FakeStoryRepository", "story" };
        yield return new object[] { "OrganizedCrime.Tests.Release1RoomWithNoNameHarness+FakeRepository", "FakeStoryRepository", "story" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ShortNoticeHarness+FakeRepository", "FakeStoryRepository", "story" };
        yield return new object[] { "OrganizedCrime.Tests.Release1SmallCourtesyDepositTests+FakeRepository", "FakeStoryRepository", "story" };
        yield return new object[] { "OrganizedCrime.Tests.Release1TheEnvelopeHarness+FakeRepository", "FakeStoryRepository", "story" };
        yield return new object[] { "OrganizedCrime.Tests.Release1WrongAddressHarness+FakeRepository", "FakeStoryRepository", "story" };
        yield return new object[] { "OrganizedCrime.Tests.Release1KeepTheLightsOffStoryTests+FakeRepository", "FakeFailingStoryRepository", "storyFail" };
        yield return new object[] { "OrganizedCrime.Tests.Release1ShortNoticeStoryTests+FakeRepository", "FakeFailingStoryRepository", "storyFail" };
        yield return new object[] { "OrganizedCrime.Tests.Release1SmallCourtesyStoryTests+FakeRepository", "FakeFailingStoryRepository", "storyFail" };
        yield return new object[] { "OrganizedCrime.Tests.Release1WrongAddressStoryTests+FakeRepository", "FakeFailingStoryRepository", "storyFail" };
        yield return new object[] { "OrganizedCrime.Tests.CheckpointWarnOnceTests+StoryRepository", "FakeUnsupportedStoryRepository", "unsupportedStory" };
        yield return new object[] { "OrganizedCrime.Tests.CompositionFakeRelease1StoryRepository", "FakeUnsupportedStoryRepository", "unsupportedStory" };
        yield return new object[] { "OrganizedCrime.Tests.Chapter3LifecycleSequenceTests+UnboundRepository", "FakeUnboundChapter3Repository", "unboundChapter" };
        yield return new object[] { "OrganizedCrime.Tests.OcOfficerRosterCompositionTests+FakeRepository", "FakeUnboundChapter3Repository", "unboundChapter" };
    }

    [Theory]
    [MemberData(nameof(Copies))]
    public void Oc157_common_double_keeps_its_observable_contract(string original, string replacement, string kind)
    {
        var assembly = typeof(Oc157TestKitCharacterizationTests).Assembly;
        var type = assembly.GetType(original) ?? assembly.GetType("OrganizedCrime.Tests.TestKit." + replacement);
        Assert.NotNull(type);
        var fake = Activator.CreateInstance(type!, nonPublic: true)!;
        switch (kind)
        {
            case "clock": CheckClock((IChapter3DayClock)fake, replacement); break;
            case "gate": CheckGate((IChapter3StoryGate)fake, replacement); break;
            case "chapter": CheckChapter((IChapter3Repository)fake); break;
            case "story": CheckStory((IRelease1StoryRepository)fake, failByCount: false); break;
            case "storyFail": CheckStory((IRelease1StoryRepository)fake, failByCount: true); break;
            case "unsupportedStory":
                var unsupported = (IRelease1StoryRepository)fake;
                for (var i = 0; i < 2; i++)
                {
                    Assert.Throws<NotSupportedException>(() => unsupported.Load());
                    Assert.Throws<NotSupportedException>(() => unsupported.Update(null));
                }
                break;
            case "unboundChapter":
                var unbound = (IChapter3Repository)fake;
                Assert.False(fake is IChapter3SaveFolderBoundRepository);
                Assert.True(unbound.Update(new Chapter3State("player", Chapter3Phase.Active, 0, 0, 0)).Succeeded);
                Assert.Equal(Chapter3StoreLoadStatus.Empty, unbound.Load().Status);
                Assert.Null(unbound.Load().Envelope!.State);
                break;
            default: throw new InvalidOperationException(kind);
        }
    }

    private static void CheckClock(IChapter3DayClock clock, string variant)
    {
        var expectedDay = variant is "FakeFixedDay11Clock" or "FakeMutableDay11Clock" ? 11 : 0;
        Assert.True(clock.TryReadElapsedDays(out var day));
        Assert.Equal(expectedDay, day);
        Assert.True(clock.TryReadElapsedDays(out day));
        Assert.Equal(expectedDay, day);
        var type = clock.GetType();
        var elapsed = type.GetProperty("ElapsedDays");
        var mutableDay = type.GetField("Day", BindingFlags.Instance | BindingFlags.NonPublic);
        elapsed?.SetValue(clock, 37);
        mutableDay?.SetValue(clock, 37);
        Assert.True(clock.TryReadElapsedDays(out day));
        Assert.Equal(elapsed is not null || mutableDay is not null ? 37 : expectedDay, day);
        if (variant == "FakeClock")
        {
            type.GetProperty("Readable")!.SetValue(clock, false);
            Assert.False(clock.TryReadElapsedDays(out day));
            Assert.Equal(37, day);
        }

        var days = 0;
        var weeks = 0;
        Action onDay = () => days++;
        Action onWeek = () => weeks++;
        clock.DayPassed += onDay;
        clock.WeekPassed += onWeek;
        var raiseDay = type.GetMethod("RaiseDay");
        var raiseWeek = type.GetMethod("RaiseWeek");
        for (var i = 0; i < 2; i++)
        {
            raiseDay?.Invoke(clock, null);
            raiseWeek?.Invoke(clock, null);
        }
        Assert.Equal(raiseDay is null ? 0 : 2, days);
        Assert.Equal(raiseWeek is null ? 0 : 2, weeks);
        clock.DayPassed -= onDay;
        clock.WeekPassed -= onWeek;
        raiseDay?.Invoke(clock, null);
        raiseWeek?.Invoke(clock, null);
        Assert.Equal(raiseDay is null ? 0 : 2, days);
        Assert.Equal(raiseWeek is null ? 0 : 2, weeks);
    }

    private static void CheckGate(IChapter3StoryGate gate, string variant)
    {
        var expected = variant == "FakeOpenStoryGate";
        Assert.Equal(expected, gate.IsEnvelopeSatisfied());
        Assert.Equal(expected, gate.IsEnvelopeSatisfied());
        if (variant != "FakeStoryGate") return;
        var satisfied = gate.GetType().GetProperty("Satisfied")!;
        satisfied.SetValue(gate, true);
        Assert.True(gate.IsEnvelopeSatisfied());
        satisfied.SetValue(gate, false);
        Assert.False(gate.IsEnvelopeSatisfied());
    }

    private static void CheckChapter(IChapter3Repository repository)
    {
        Assert.Equal(Path.GetFullPath(Path.GetTempPath()), ((IChapter3SaveFolderBoundRepository)repository).BoundSaveFolder);
        var empty = repository.Load();
        Assert.True(empty.Succeeded);
        Assert.Equal(Chapter3StoreLoadStatus.Empty, empty.Status);
        Assert.Null(empty.Envelope!.State);
        Assert.Equal("Fake empty sidecar.", empty.Message);
        var state = new Chapter3State("player", Chapter3Phase.Active, 0, 0, 0);
        for (var i = 0; i < 2; i++)
        {
            var update = repository.Update(state);
            Assert.True(update.Succeeded);
            Assert.Null(update.Envelope);
            Assert.Equal("Fake stored.", update.Message);
            var loaded = repository.Load();
            Assert.Equal(Chapter3StoreLoadStatus.Loaded, loaded.Status);
            Assert.Same(state, loaded.Envelope!.State);
            Assert.Equal("Fake loaded sidecar.", loaded.Message);
        }
        var raw = ((IChapter3RawContentPreservingRepository)repository).PreserveRawContents("broken-json");
        Assert.True(raw.Succeeded);
        Assert.Null(raw.Envelope);
        Assert.Equal("Fake preserved.", raw.Message);
        Assert.Same(state, repository.Load().Envelope!.State);
        Assert.True(repository.Update(null).Succeeded);
        Assert.Equal(Chapter3StoreLoadStatus.Empty, repository.Load().Status);
    }

    private static void CheckStory(IRelease1StoryRepository repository, bool failByCount)
    {
        Assert.Equal(Path.GetFullPath(Path.GetTempPath()), ((IRelease1StorySaveFolderBoundRepository)repository).BoundSaveFolder);
        Assert.Equal(Release1StoryStoreLoadStatus.Empty, repository.Load().Status);
        var first = Release1StoryState.CreateAccepted("player", Release1LogicalCorrelation.Create("player", Release1MissionCatalog.IntroScopeKey, 0, Release1TransitionKind.IntroAccepted, "intro").Value);
        var second = Release1StoryState.CreateAccepted("other-player", Release1LogicalCorrelation.Create("other-player", Release1MissionCatalog.IntroScopeKey, 0, Release1TransitionKind.IntroAccepted, "other-intro").Value);
        var type = repository.GetType();
        var updates = (List<Release1StoryState>)type.GetProperty("Updates")!.GetValue(repository)!;
        Assert.True(repository.Update(first).Succeeded);
        Assert.True(repository.Update(first).Succeeded);
        Assert.Equal(2, updates.Count);
        Assert.All(updates, state => Assert.Same(first, state));
        Assert.Same(first, repository.Load().Envelope!.Story);
        if (failByCount) type.GetProperty("FailOnUpdateCall")!.SetValue(repository, 3);
        else type.GetProperty("FailNextUpdate")!.SetValue(repository, true);
        var failed = repository.Update(second);
        Assert.False(failed.Succeeded);
        Assert.Equal(Release1StoryStoreUpdateStatus.Rejected, failed.Status);
        Assert.Equal(Release1StoryStoreFailureReason.AtomicReplacementFailed, failed.FailureReason);
        Assert.Equal(failByCount ? "synthetic persistence failure" : "synthetic save failure", failed.Message);
        Assert.Null(failed.Envelope);
        Assert.Equal(2, updates.Count);
        Assert.Same(first, repository.Load().Envelope!.Story);
        Assert.True(repository.Update(second).Succeeded);
        Assert.Same(second, repository.Load().Envelope!.Story);
        Assert.Equal(3, updates.Count);
        if (failByCount) Assert.Equal(4, type.GetProperty("UpdateCalls")!.GetValue(repository));
        else Assert.False((bool)type.GetProperty("FailNextUpdate")!.GetValue(repository)!);
        type.GetMethod("ResetEvidence")!.Invoke(repository, null);
        Assert.Empty(updates);
        Assert.Same(second, repository.Load().Envelope!.Story);
        if (failByCount)
        {
            Assert.Equal(0, type.GetProperty("UpdateCalls")!.GetValue(repository));
            Assert.Null(type.GetProperty("FailOnUpdateCall")!.GetValue(repository));
        }
        Assert.True(repository.Update(null).Succeeded);
        Assert.Empty(updates);
        Assert.Equal(Release1StoryStoreLoadStatus.Empty, repository.Load().Status);
    }
}
