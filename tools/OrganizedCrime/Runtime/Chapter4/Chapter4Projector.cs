using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Core.Time;
using static OrganizedCrime.Model.Chapter4Stage;

namespace OrganizedCrime.Runtime;

internal sealed record Chapter4Scene(string Key, string Speaker, string Text, Release1DesiredQuest Quest);

// Append one current task to Family Work. Its existing projector owns both
// the journal and Nell's delivery receipts. Never answer a phone decision here.
internal sealed record Chapter4Reminder(string Player, Release1DesiredEntry Entry, Chapter3DesiredMessage? Message)
{
    internal Chapter3PresentationPlan Append(Chapter3PresentationPlan plan, string? player)
    {
        if (player != Player) return plan;
        var quest = plan.Quest ?? new Release1DesiredQuest(Chapter3QuestCopy.QuestKey,
            Chapter3QuestCopy.QuestTitle, Array.Empty<Release1DesiredEntry>());
        return plan with
        {
            Quest = quest with { Entries = quest.Entries.Append(Entry).ToArray() },
            Messages = Message is null ? plan.Messages : plan.Messages.Append(Message).ToArray()
        };
    }

    internal static Chapter4Reminder? For(Chapter4SaveEnvelope saved, long minute, bool eligible,
        Func<IReadOnlyList<FederalAddress>>? properties = null, Func<IChapter3ProductionDemandWorld?>? headquarters = null)
    {
        var story = saved.Story;
        var dock = saved.Dock;
        var day = GameClock.Day(minute);
        if (story.Stage == Waiting && !eligible) return null;
        if (story.Stage == Complete && dock is not { Uncollected: > 0 } && dock?.Trip is not { IsClosed: false })
        {
            if (dock?.Inquiry is not { } file) return null;
            var visit = file.Next(day) ?? file.FollowUp(day);
            if (visit == null)
            {
                if (!file.Held(day))
                {
                    if (file.Order?.Title is not { } title) return null;
                    var addresses = properties?.Invoke().Where(a => a.Notice.Code == title.Site.Code).ToArray();
                    return new(saved.PlayerId, new($"Buy back {title.Site.Name} (F5) - ${title.Price:N0}",
                        Release1DesiredEntryState.Active, addresses is { Length: 1 } ? addresses[0].Door : null), null);
                }
                var text = dock.Pending != null ? "Check payment receipt at the Dock (F5)" :
                    $"Ship held to day {file.ShipReleaseDay}. Early release at HQ (F5) - ${file.ReleaseFee:N0}";
                Release1WorldPoint? marker = null;
                if (dock.Pending == null && headquarters?.Invoke() is { } world &&
                    world.TryReadHqDoor(out var x, out var y, out var z))
                    marker = new(x, y, z);
                return new(saved.PlayerId, new(text, Release1DesiredEntryState.Active, marker), null);
            }
            var question = visit.Report?.Interview;
            if (question?.Pending(day) == true && !question.Due(day))
                return new(saved.PlayerId, new($"Federal follow-up on day {question.ReturnDay} - {visit.Name}",
                    Release1DesiredEntryState.Active, null), null);
            var task = visit.Visited ? "Give statement" : question != null ? "Answer agents" : "Check on crew";
            var sites = properties?.Invoke().Where(a => a.Notice.Code == visit.Code).ToArray();
            return sites is { Length: 1 }
                ? new(saved.PlayerId, new($"{task} - {visit.Name} (F5)", Release1DesiredEntryState.Active,
                    sites[0].Door), null)
                : new(saved.PlayerId, new($"Property review ends on day {(visit.Visited ? question!.Deadline : file.ReleaseDay)}",
                    Release1DesiredEntryState.Active, null), null);
        }
        var hq = story.Stage == DockOwned && saved.PendingObjective is null;
        var objective = story.Stage switch
        {
            Waiting => "Nell's lead - Small Warehouse, Northtown (F5)",
            Finale when dock?.Order is { Visited: true } order && order.Produced < order.Quantity =>
                $"Vince - warehouse production {order.Produced}/{order.Quantity} by day {story.LastChangedDay + 4L}",
            Finale => "Meet Vince - Small Warehouse (F5)",
            AwaitingNews when day <= story.LastChangedDay => "Return to the Dock tomorrow",
            DockOwned when hq => "Meet Nell and Arthur at HQ (F5)",
            _ when dock?.Trip?.Stage == Chapter4ShipmentStage.Underway => "Dock - ship underway",
            _ when dock?.Trip?.Stage == Chapter4ShipmentStage.Decision => "Dock - resolve the delay (F5)",
            _ when dock?.Trip?.ClaimUnits > 0 => "Dock - claim freight (F5)",
            _ when dock?.Uncollected > 0 => "Dock - collect payment (F5)",
            _ when story.Stage == PurchaseOffered && saved.PendingObjective is null => "Review the Dock offer (F5)",
            _ => "Check in at the Dock - Small Warehouse (F5)"
        };
        var note = story.Stage switch
        {
            Waiting => "Vince has a separate order for you. Meet me at HQ or check the Small Warehouse gate on the Northtown waterfront.",
            AwaitingNews when day > story.LastChangedDay => "Have you heard from Vince? He hasn't opened up. Come by the Dock.",
            DockOwned when hq => "Arthur's here with me. Come over to headquarters when you can.",
            _ => null
        };
        var message = note is null ? null : new Chapter3DesiredMessage(
            Chapter3PresentationReceipt.Correlation(saved.PlayerId, $"dock-{story.Revision}-{story.Stage}"), note);
        var atGate = !hq && story.Stage != AwaitingNews && dock?.Trip?.Stage != Chapter4ShipmentStage.Underway &&
            !(dock?.Order is { Visited: true } o && o.Produced < o.Quantity);
        return new(saved.PlayerId, new(objective, Release1DesiredEntryState.Active,
            atGate ? new Release1WorldPoint(-33.95f, -2.946f, 171.597f) : null), message);
    }
}

internal static class Chapter4Projector
{
    // The recipient upserts by Key within this save. A crash after display and
    // before acknowledgement therefore reuses the same message and quest.
    internal static bool Publish(Chapter4StateStore store, Func<Chapter4Scene, bool> upsert)
    {
        var saved = store.Load().Envelope;
        return saved?.PendingObjective is not null && For(saved) is { } scene &&
            upsert(scene) && store.TryAcknowledge(saved.Story.Revision);
    }

    internal static Chapter4Scene? For(Chapter4SaveEnvelope saved)
    {
        var story = saved.Story;
        if (Chapter4StoryPresentation.For(story) is not { } goal) return null;
        var dock = saved.Dock;
        var objective = dock?.Order is { } order
            ? order.Visited
                ? $"Finish Vince's separate order for {order.Quantity} units by day {story.LastChangedDay + 4L}."
                : "Meet Vince at the Dock before handing over his order."
            : goal.Objective;
        var (speaker, text) = story.Stage switch
        {
            Chapter4Stage.Finale => ("Nell", "Vince wants to put a face to the name. Take his order down to the waterfront. He's the one who stood beside Arthur at his wedding."),
            Chapter4Stage.AwaitingNews => ("Vince", "Hold on. That's my desk on next week's roster. That's your name beside it. Did anybody tell you? Leave this with me. I'll call you myself."),
            Chapter4Stage.FirstContract => ("Nell", "Vince didn't open up this morning. The family wants you to cover. His keys are in the top drawer. Leave his things where they are."),
            Chapter4Stage.SecondContract => ("Nell", "One boat, one order at a time. Check what fits before you take the next one."),
            Chapter4Stage.Scrutiny => ("Nell", "Someone from the federal office asked how long you've been running the place. I told them you're filling in."),
            Chapter4Stage.ArthurQuestions => ("Arthur", "The Boss raised me. I know when he's leaving something out. If Vince calls, will you tell me before you sign anything?"),
            Chapter4Stage.AwaitingCall => ("Phone", "An unfamiliar number rings twice. Then it rings again."),
            Chapter4Stage.PurchaseOffered => ("Vince", "I said I'd call. The Boss signed off on replacing me before we even met. The feds promised to look after me. They walked away too. Nell knows now. She's with you."),
            Chapter4Stage.DockOwned => ("Nell", "The Dock is in your name. Arthur's here with me. Come over when you can."),
            Chapter4Stage.Complete => ("Arthur", "Vince is dead. My best man. He had to tie my tie that morning. The man who raised me knew, and he let me go on looking." +
                (dock?.ArthurConfides == true ? " You kept your word. One warning, just between us. The Boss has been asking about you." :
                    dock?.Promised == true ? " You said you'd call. I waited by that phone." : " I need some time alone.")),
            _ => throw new InvalidOperationException("Unexpected Chapter 4 objective.")
        };
        var entry = new Release1DesiredEntry(objective, story.Stage == Chapter4Stage.Complete
            ? Release1DesiredEntryState.Complete : Release1DesiredEntryState.Active, null);
        var quest = new Release1DesiredQuest("oc.chapter4.dock", goal.Chapter == 3
            ? "A Friend of the Family" : "Bigger Business", new[] { entry });
        return new($"oc.chapter4.scene.{story.Revision}", speaker, text, quest);
    }
}
