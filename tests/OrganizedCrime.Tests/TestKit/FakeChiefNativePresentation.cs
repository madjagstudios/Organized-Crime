using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
/// <summary>
/// A leaner native presentation fake than the projector's own (no quest support at all: quest
/// methods throw, which doubles as a regression check that the Chief's projector never calls
/// them, since it is constructed with reconcileQuests: false). Mirrors the real boundary's own
/// TrySetDecision shape (bind existing vs send fresh) closely enough to exercise the "exactly
/// once" guarantee the same way the real one does.
/// </summary>
internal sealed class FakeChiefNativePresentation : IRelease1NativePresentation
{
    public List<string> SentMessages { get; } = new();
    public Release1ObservedDecision? ObservedDecision;
    public int SetDecisionCalls { get; private set; }
    public Action<Release1PresentationCommand>? LastOnChosen { get; private set; }
    public Dictionary<string, Action> LastLabeledCallbacks { get; } = new();

    public Release1NativePresentationStatus TryEnsureContact() => Release1NativePresentationStatus.Succeeded;

    public Release1NativePresentationStatus TryReadSentMessages(out IReadOnlyList<string> texts)
    {
        texts = SentMessages.ToArray();
        return Release1NativePresentationStatus.Succeeded;
    }

    public Release1NativePresentationStatus TryReadDecision(out Release1ObservedDecision? decision)
    {
        decision = ObservedDecision;
        return Release1NativePresentationStatus.Succeeded;
    }

    public Release1NativePresentationStatus TrySendMessage(string text)
    {
        SentMessages.Add(text);
        return Release1NativePresentationStatus.Succeeded;
    }

    public Release1NativePresentationStatus TrySetDecision(Release1DesiredDecision decision, Action<Release1PresentationCommand> onChosen)
    {
        SetDecisionCalls++;
        var desiredLabels = decision.Options.Select(o => o.Label).ToArray();
        var existingLabels = ObservedDecision?.Labels ?? Array.Empty<string>();
        if (!Release1NativePresentationSupport.ShouldBindExistingResponses(existingLabels, desiredLabels))
            SentMessages.Add(decision.Prompt);
        ObservedDecision = new Release1ObservedDecision(decision.Id, desiredLabels, decision.Prompt);
        LastOnChosen = onChosen;
        return Release1NativePresentationStatus.Succeeded;
    }

    public Release1NativePresentationStatus TrySetLabeledDecision(Release1LabeledDecision decision)
    {
        SetDecisionCalls++;
        var desiredLabels = decision.Options.Select(o => o.Label).ToArray();
        var existingLabels = ObservedDecision?.Labels ?? Array.Empty<string>();
        if (!Release1NativePresentationSupport.ShouldBindExistingResponses(existingLabels, desiredLabels))
            SentMessages.Add(decision.Prompt);
        ObservedDecision = new Release1ObservedDecision(decision.Id, desiredLabels, decision.Prompt);
        LastLabeledCallbacks.Clear();
        foreach (var option in decision.Options) LastLabeledCallbacks[option.Label] = option.OnChosen;
        return Release1NativePresentationStatus.Succeeded;
    }

    public Release1NativePresentationStatus TryClearDecision()
    {
        ObservedDecision = null;
        return Release1NativePresentationStatus.Succeeded;
    }

    public Release1NativePresentationStatus TryReadQuest(string key, out Release1ObservedQuest? quest) =>
        throw new NotSupportedException("The Chief's own projector must never reach the catalog quest surface.");

    public Release1NativePresentationStatus TryApplyQuest(Release1DesiredQuest quest) =>
        throw new NotSupportedException("The Chief's own projector must never reach the catalog quest surface.");

    public Release1NativePresentationStatus TryEndQuest(string key) =>
        throw new NotSupportedException("The Chief's own projector must never reach the catalog quest surface.");

    public void OnPreLoad() { }
    public void OnSaveStart() { }
}
