using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using Xunit;
using static OrganizedCrime.Model.Chapter4Stage;

namespace OrganizedCrime.Tests;

public sealed class Chapter4DesktopTests
{
    private static Release1StoryState Accepted()
    {
        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        return Release1StoryState.CreateAccepted("owner", id);
    }

    [Fact]
    public void A_staff_requirement_replaces_the_unavailable_phone_offer_in_the_journal()
    {
        var first = Accepted();
        var story = first with
        {
            Missions = first.Missions.Select((m, i) => i > 4 ? m : m with
            {
                State = i < 4 ? Release1MissionState.Satisfied : Release1MissionState.Offered
            }).ToArray()
        };
        const string instruction = "Hire an employee at a property you own.";
        var journal = OfficeJournal.Read(new(story, null, Release1MissionCatalog.KeepTheLightsOff, instruction),
            null, 0, true, null);
        Assert.Equal(instruction, journal.Objective);
        Assert.Equal(instruction, journal.Jobs[0].Body);
    }

    [Fact]
    public void The_envelope_explains_the_overnight_wait_until_family_work_starts()
    {
        var first = Accepted();
        var story = first with
        {
            Missions = first.Missions.Select(m => m with { State = Release1MissionState.Satisfied }).ToArray()
        };
        var before = OfficeJournal.Read(new(story, null), null, 0, true, null);
        Assert.Equal(2, before.Chapter);
        Assert.Equal("The Envelope", before.Title);
        Assert.Contains("Sleep", before.Objective);
        Assert.Contains(before.Objective, before.Jobs[0].Body);
        var after = OfficeJournal.Read(new(story, Chapter4StoryTests.Warehouse()), null, 0, true, null);
        Assert.Equal(3, after.Chapter);
        Assert.DoesNotContain("Sleep", after.Objective);
        Assert.DoesNotContain(after.Jobs, job => job.Body.Contains(before.Objective));
    }

    [Fact]
    public void Optional_police_cover_yields_to_family_work_but_an_open_demand_stays_first()
    {
        var story = Accepted();
        var chief = Release1ChiefRecord.Adopt(LocalPressureTier.Watched, true) with { ProtectionOffered = true };
        OfficeJournal Read(Release1ChiefRecord file) => OfficeJournal.Read(
            new(story with { ChiefRecord = file }, Chapter4StoryTests.Warehouse()), null, 0, true, null);
        var optional = Read(chief);
        Assert.Equal("Family work", optional.Jobs[0].Title);
        Assert.Equal("The blue folder", optional.Jobs[1].Title);
        Assert.Contains(optional.Mail, m => m.Title == "A standing offer");
        var urgent = Read(chief with { State = Release1ChiefState.DemandOpen, DemandRound = 1 });
        Assert.Equal("The blue folder", urgent.Jobs[0].Title);
    }

    [Fact]
    public void The_waterfront_lead_replaces_routine_warehouse_advice_in_the_journal()
    {
        var records = new OfficeRecords(Accepted(), Chapter4StoryTests.Warehouse());
        var lead = new Chapter4Reminder("owner",
            new("Nell's lead - Small Warehouse, Northtown (F5)", Release1DesiredEntryState.Active, null), null);
        var journal = OfficeJournal.Read(records, null, 0, true, lead);
        Assert.Equal(lead.Entry.Text, journal.Objective);
        Assert.Contains(journal.Objective, journal.Jobs[0].Body);
        Assert.DoesNotContain("Check Family Work", journal.Jobs[0].Body);
        Assert.DoesNotContain("Vince", journal.Jobs[0].Body);
        var ordinary = OfficeJournal.Read(records, null, 0, true, null);
        Assert.DoesNotContain(lead.Entry.Text, ordinary.Jobs[0].Body);
    }

    [Fact]
    public void Warehouse_handover_and_payment_calendar_reflect_live_state()
    {
        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var story = Release1StoryState.CreateAccepted("owner", id);
        var warehouse = Chapter4StoryTests.Warehouse();
        var pending = OfficeJournal.Read(new(story, warehouse, WarehousePending: true), null, 0, true, null);
        Assert.Contains("handover", pending.Objective);
        Assert.Equal("Handover pending", pending.Role);
        Assert.DoesNotContain(pending.Mail, m => m.Title == "Warehouse keys");
        var cut = new Chapter3WeeklyCut(5, 30_000, 35, 37, Chapter3WeeklyCutStatus.Due);
        var attached = warehouse with { Cuts = new Chapter3WeeklyCuts(new[] { cut }, 35) };
        var current = OfficeJournal.Read(new(story, attached), null, 0, true, null);
        Assert.Contains(current.Mail, m => m.Title == "Warehouse keys");
        var payment = Assert.Single(current.Dates);
        Assert.Contains("Day 135", payment.Title);
        Assert.Contains("Pay by day 137", payment.Body);
    }

    [Theory]
    [InlineData(true, 5, 62)]
    [InlineData(false, 5, 62)]
    [InlineData(true, 0, 57)]
    public void Warehouse_deadlines_match_the_office_clock_and_Nell(bool family, int start, int today)
    {
        var demand = new Chapter3ProductionDemand("d1", "sample", "Sample", Chapter3DemandProductType.Weed,
            250, 10, 50, 57, 0, 0, 0, 0, 0, null, null, null, null);
        var state = Chapter4StoryTests.Warehouse() with
        {
            StartElapsedDay = start, LastProcessedElapsedDay = today, ActiveDemand = demand
        };
        var journal = OfficeJournal.Read(new(Accepted(), state), null, today * 1440, family, null);
        Assert.Contains($"Due on day {today}.", journal.Objective);
        Assert.Contains($"Due on day {today}.", Assert.Single(journal.Dates).Body);
        var plan = Chapter3PresentationPlanner.Build(state, true, true);
        Assert.Contains(plan.Messages, message => message.Text.Contains($"by day {today}."));
        Assert.Equal(57, state.ActiveDemand.DueDay);
    }

    [Fact]
    public void Assignment_deadlines_count_from_the_start_of_the_save()
    {
        var warehouse = Chapter4StoryTests.Warehouse();
        var job = new Chapter3ActiveJob(1, 1, Chapter3JobType.DeadDrop, 50, 40, 42, false);
        var state = warehouse with { JobBoard = warehouse.JobBoard with { ActiveJob = job } };
        var journal = OfficeJournal.Read(new(Accepted(), state), null, 141 * 1440, true, null);
        Assert.Contains("by day 142.", journal.Objective);
        Assert.Contains("Due on day 142.", Assert.Single(journal.Dates).Body);
    }

    [Theory]
    [InlineData(2, 1, "A Room With No Name")]
    [InlineData(3, 2, "Short Notice")]
    [InlineData(5, 2, "The Envelope")]
    public void Family_journal_stops_at_the_current_assignment(int completed, int chapter, string title)
    {
        var id = Release1LogicalCorrelation.Create("owner", Release1MissionCatalog.IntroScopeKey,
            0, Release1TransitionKind.IntroAccepted, "test-intro-receipt").Value;
        var first = Release1StoryState.CreateAccepted("owner", id);
        var story = first with
        {
            Missions = first.Missions.Select((m, i) => i > completed ? m : m with
            {
                State = i < completed ? Release1MissionState.Satisfied : Release1MissionState.Active,
                DeadlineGameTimeHours = i == completed ? 10 : null
            }).ToArray()
        };
        var journal = OfficeJournal.Read(new(story, null), null, 503, true, null);
        Assert.Equal(chapter, journal.Chapter);
        Assert.Equal(title, journal.Title);
        Assert.Equal(completed + 1, journal.Jobs.Length);
        Assert.Equal(title, journal.Jobs[0].Title);
        Assert.Contains("1h 37m", Assert.Single(journal.Dates).Body);
        Assert.Empty(journal.Files);
        Assert.Single(journal.Mail);
        var live = new OfficeRecords(story, null, story.Missions[completed].MissionKey, "Active journal objective");
        Assert.Equal(live.ActiveEntry, OfficeJournal.Read(live, null, 503, true, null).Objective);
        var stale = live with { MissionKey = Release1MissionCatalog.SmallCourtesy };
        Assert.NotEqual(stale.ActiveEntry, OfficeJournal.Read(stale, null, 503, true, null).Objective);
    }

    [Theory]
    [InlineData(0, 0, false, false)]
    [InlineData(3, 2, false, false)]
    [InlineData(4, 3, false, false)]
    [InlineData(5, 4, false, false)]
    [InlineData(7, 4, false, false)]
    [InlineData(8, 6, true, false)]
    [InlineData(9, 6, true, false)]
    [InlineData(10, 7, true, true)]
    public void Private_archive_follows_acknowledged_story(int stage, int count, bool reveal, bool prints)
    {
        var files = OfficeJournal.Archive((Chapter4Stage)stage);
        Assert.Equal(count, files.Length);
        var text = string.Join(" ", files.Select(f => f.Body));
        Assert.Equal(reveal, text.Contains("Boss"));
        Assert.Equal(prints, text.Contains("ready for collection"));
        Assert.Empty(OfficeJournal.Archive((Chapter4Stage)stage, family: true));
    }

    [Fact]
    public void Unread_call_and_ending_do_not_leak_through_the_archive()
    {
        Assert.Equal(AwaitingCall, OfficeJournal.Known(PurchaseOffered, true));
        Assert.Equal(DockOwned, OfficeJournal.Known(Complete, true));
        Assert.Equal(Complete, OfficeJournal.Known(Complete, false));
    }
}
