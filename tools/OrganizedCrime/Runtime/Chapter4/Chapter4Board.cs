using OrganizedCrime.Model;
using UnityEngine;

namespace OrganizedCrime.Runtime;

// A read-only snapshot. Even mouse navigation goes through the same guarded
// commands as keyboard input. Never inspect the world from a GUI repaint.
internal sealed record Chapter4Board(Chapter4Office Office, (string Label, Action Select)[] Items, int Selected,
    bool AtOfficeDesk)
{
    private static Color Ink => new(0.042f, 0.09f, 0.13f, 1f);
    private static Color Sea => new(0.08f, 0.19f, 0.24f, 1f);
    private static Color Foam => new(0.51f, 0.88f, 0.79f, 1f);
    private static Color Gold => new(1f, 0.75f, 0.38f, 1f);

    internal Action? Draw(Release1DecisionPromptCard card)
    {
        var previous = GUI.color;
        try { return Render(card); }
        finally { GUI.color = previous; }
    }

    private Action? Render(Release1DecisionPromptCard card)
    {
        var scale = Math.Min(1.25f, Math.Min((Screen.width - 24f) / 920f, (Screen.height - 24f) / 530f));
        var left = (Screen.width - 920 * scale) / 2;
        var top = (Screen.height - 530 * scale) / 2;
        // The beta's two-argument DrawTexture forwards to a stripped overload.
        var paper = new GUIStyle(GUI.skin.label);
        paper.normal.background = Texture2D.whiteTexture;
        var text = new GUIStyle(GUI.skin.label) { wordWrap = true, alignment = TextAnchor.MiddleCenter };
        var button = new GUIStyle(GUI.skin.button) { fontSize = (int)(17 * scale) };
        Rect Frame(float x, float y, float w, float h) => new(left + x * scale, top + y * scale, w * scale, h * scale);
        void Fill(float x, float y, float w, float h, Color tint)
        {
            GUI.color = tint;
            GUI.Box(Frame(x, y, w, h), string.Empty, paper);
        }
        void Print(float x, float y, float w, float h, string value, int size, Color tint)
        {
            GUI.color = Color.white;
            text.fontSize = (int)(size * scale);
            text.normal.textColor = tint;
            GUI.Box(Frame(x, y, w, h), value, text);
        }
        bool Button(float x, float y, float w, float h, string label)
        {
            GUI.color = Color.white;
            return GUI.Button(Frame(x, y, w, h), label, button);
        }

        var dock = Office.Dock;
        var stats = Office.Stats;
        var trip = Office.Manifest;
        var away = trip?.Stage is Chapter4ShipmentStage.Underway or Chapter4ShipmentStage.Decision;
        var state = trip?.Stage == Chapter4ShipmentStage.Decision ? "DELAY" : away ? "AT SEA" :
            trip?.ClaimUnits > 0 ? "UNLOADING" : trip is { IsClosed: false } ? "LOADING" : "MOORED";
        Fill(0, 0, 920, 530, Ink);
        Fill(0, 0, 920, 4, Gold);
        Fill(0, 4, 252, 526, Sea);
        Print(8, 11, 236, 33, AtOfficeDesk ? "VINCE'S OFFICE" : "THE DOCK", AtOfficeDesk ? 21 : 24, Color.white);
        Print(8, 42, 236, 24, $"NORTHTOWN   /   STAGE {dock.Accounts.PierLevel} OF 6", 13, Foam);
        var row = Math.Min(47f, 405f / Items.Length);
        for (var i = 0; i < Items.Length; i++)
        {
            var y = 83 + i * row;
            if (i == Selected) Fill(12, y, 5, row - 5, Gold);
            if (Button(21, y, 214, row - 5, Items[i].Label)) return Items[i].Select;
        }
        Print(0, 492, 252, 28, "Esc  /  Leave office", 15, Foam);

        // Waterfront elevation and a single freighter. The gap at the pier,
        // load and wake follow the current manifest, including after reload.
        Fill(270, 22, 632, 107, Sea);
        Fill(270, 104, 632, 25, Ink);
        Fill(270, 102, 632, 2, Foam);
        Fill(270, 94, 170, 10, Gold);
        Fill(287, 59, 128, 35, Ink);
        for (var i = 0; i < 10; i++) Fill(287 + i * 6, 56 - i * 2, 128 - i * 12, 3, Ink);
        for (var i = 0; i < 4; i++) Fill(297 + i * 29, 67, 18, 9, Gold);
        for (var i = 0; i < 5; i++) Fill(284 + i * 36, 104, 6, 11, Gold);
        var bow = away ? 551 : 457;
        if (away)
            for (var i = 0; i < 3; i++) Fill(bow - 53 + i * 12, 96 + i * 6, 44, 2, Foam);
        Fill(bow + 14, 65, 39, 20, Color.white);
        Fill(bow + 10, 61, 48, 4, Gold);
        Fill(bow + 27, 44, 3, 18, Color.white);
        Fill(bow + 30, 44, 14, 7, Gold);
        for (var i = 0; i < 3; i++) Fill(bow + 18 + 11 * i, 69, 7, 6, Ink);
        var units = trip is { ClaimUnits: > 0 } ? trip.ClaimUnits : trip is { IsClosed: false } ? trip.Staged : 0;
        var capacity = trip is { IsClosed: false, Dispatched: true } ? trip.Stats.Capacity : stats.Capacity;
        var overLimit = units > capacity;
        for (var i = 0; i < 8 && i * capacity < units * 8; i++)
            Fill(bow + 60 + i % 4 * 22, 72 - i / 4 * 14, 20, 12, i % 3 == 0 ? Gold : Foam);
        for (var i = 0; i < 5; i++) Fill(bow + i * 2, 85 + i * 3, 166 - i * 6, 3, Color.white);
        Print(728, 32, 167, 25, overLimit ? "OVER CAPACITY" : "SHIP 01   /   " + state, 14, overLimit ? Gold : Foam);
        Print(728, 57, 167, 37, $"{units} / {capacity} units", 19, overLimit ? Gold : Color.white);

        var role = dock.Accounts.Owned ? "Owner" : "Acting manager";
        Print(265, 130, 640, 35, $"{role}     /     Stock  {dock.Freight} of {stats.Storage}     /     Crew  " +
            $"{dock.Accounts.StaffCount} of {dock.Accounts.StaffSlots}     /     Federal  {dock.Pressure.Tier}", 16, Foam);
        Fill(275, 168, 622, 1, Sea);
        Print(270, 179, 632, 48, card.Title, 25, Gold);
        Print(287, 227, 598, 174, Release1PlayerCopy.Normalize(card.Body), 19, Color.white);
        var footer = dock.Accounts.BonusesPaused ? "Overdue bill   /   Bonuses paused" :
            dock.Accounts.Owned ? $"Weekly expenses  ${dock.Accounts.WeeklyCost:N0}     /     Due  ${Office.Invoice:N0}" :
            AtOfficeDesk ? "Small Warehouse    /    Vince's office" : "Vince's office    /    Down the ramp, through the loading door";
        if (dock.Credit > 0) footer += $"     /     Credit  ${dock.Credit}";
        Print(270, 405, 632, 34, footer, 16, Gold);
        var pair = card.SecondaryAction is not null;
        if (Button(284, 455, pair ? 292 : 604, 49, card.PrimaryLabel + "   [Enter]")) return card.PrimaryAction;
        if (pair && Button(596, 455, 292, 49, card.SecondaryLabel + "   [N]")) return card.SecondaryAction;
        return null;
    }
}
