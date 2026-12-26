using OrganizedCrime.Model;
using UnityEngine;

namespace OrganizedCrime.Runtime;

// A locally drawn wallpaper. Only the pixels behind the windows are cached.
// Everything interactive is rebound to the current card on each update.
internal sealed class OfficeCanvas : IDisposable
{
    private Texture2D? _sky;
    private GUIStyle? _paper, _text, _hit, _wallpaper;

    internal sealed class Monitor : IDisposable
    {
        // These are mesh-only furnishings under our room roots. Keep the source
        // materials intact, including every other OldComputer in the world.
        private readonly MeshRenderer?[] _screens = new MeshRenderer?[2];
        private readonly Material?[] _originals = new Material?[2];
        private Material? _display;
        private Texture2D? _desktop;
        private bool _unsupported;

        internal static MeshRenderer? FindScreen(bool family)
        {
            var path = family ? "/" + SyndicateHqContract.RootName + "/Family terminal/Family computer/Computer" :
                "/OC_Dock/Dispatch/Computer";
            return GameObject.Find(path)?.GetComponent<MeshRenderer>();
        }

        internal void LightScreen(bool family, Action<string> warn)
        {
            var i = family ? 0 : 1;
            // The old pier can still be alive on the frame a new one opens.
            if (_unsupported || family && _screens[i] != null && _screens[i]!.gameObject.activeInHierarchy) return;
            try
            {
                var screen = FindScreen(family);
                if (screen == null) return;
                var slots = screen.sharedMaterials;
                if (slots.Length != 5 || slots[1] == null || slots[1].name != "oldcomputer_screenmat") return;
                if (_display == null)
                {
                    var shader = Shader.Find("Universal Render Pipeline/Unlit") ??
                        Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                    if (shader == null) return;
                    _desktop = Harbor(true);
                    _display = new Material(shader);
                    _display.SetTexture(_display.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex", _desktop);
                    if (_display.HasProperty("_EmissionMap") && _display.HasProperty("_EmissionColor"))
                    {
                        _display.EnableKeyword("_EMISSION");
                        _display.SetTexture("_EmissionMap", _desktop);
                        _display.SetColor("_EmissionColor", Color.white);
                    }
                }
                _originals[i] = slots[1];
                slots[1] = _display;
                screen.sharedMaterials = slots;
                _screens[i] = screen;
            }
            catch (Exception ex)
            {
                _unsupported = true;
                warn.Invoke($"Office monitor unavailable ({ex.GetType().Name}).");
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < _screens.Length; ++i)
            {
                var screen = _screens[i];
                if (screen == null || _originals[i] == null) continue;
                var slots = screen.sharedMaterials;
                if (slots.Length != 5 || slots[1] != _display) continue;
                slots[1] = _originals[i]!;
                screen.sharedMaterials = slots;
            }
            if (_display != null) UnityEngine.Object.Destroy(_display);
            if (_desktop != null) UnityEngine.Object.Destroy(_desktop);
        }
    }

    public void Dispose()
    {
        if (_sky != null) UnityEngine.Object.Destroy(_sky);
        _sky = null;
        _paper = _text = _hit = _wallpaper = null;
    }

    private static Texture2D Harbor(bool idle = false)
    {
        const int width = 540, height = 320;
        var pixels = new Color32[width * height];
        var rng = new System.Random(1947);
        void Block(int x, int y, int w, int h, int rgb)
        {
            var color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
            for (var r = Math.Max(0, y); r < Math.Min(height, y + h); ++r)
                for (var c = Math.Max(0, x); c < Math.Min(width, x + w); ++c)
                    pixels[(height - 1 - r) * width + c] = color;
        }
        void Line(int x, int y, int dx, int dy, int rgb)
        {
            var count = Math.Max(Math.Abs(dx), Math.Abs(dy));
            for (var i = 0; i <= count; i++) Block(x + dx * i / count, y + dy * i / count, 1, 1, rgb);
        }
        int[] sky = { 0x101e3b, 0x173253, 0x204567, 0x2c607b, 0x407888, 0x648c96, 0x9a9391,
            0xd89982, 0xf2ac73, 0xffcf88, 0x3b7183, 0x2b596f, 0x1c435f, 0x13344f, 0x0e253d };
        for (int i = 0; i < sky.Length; i++)
        {
            int y = i < 10 ? i * 23 : 230 + (i - 10) * 18;
            Block(0, y, width, 24, sky[i]);
            if (i is 0 or 10) continue;
            for (int j = 0; j < 30; j++) Block(rng.Next(width), y + rng.Next(4), rng.Next(5, 42), 1, sky[i - 1]);
        }
        for (var i = 0; i < 68; i++) Block(rng.Next(width), rng.Next(120), 1, 1, 0xbed5d1);
        for (var y = -34; y <= 34; y++)
        {
            var radius = (int)Math.Sqrt(34 * 34 - y * y);
            if (y < 12 || y % 5 != 0) Block(439 - radius, 169 + y, 2 * radius + 1, 1, 0xffdd95);
        }
        for (int x = 0; x < width; x += 11)
        {
            var h = rng.Next(13, 49);
            Block(x, 230 - h, 10, h, 0x435371);
            Block(x + 2, 224 - h, 5, 8, 0x435371);
            for (int y = 234 - h; y < 223; y += 4)
                for (var a = 0; a < 3; a++)
                    if (rng.Next(3) == 1) Block(x + a * 3 + 1, y, 2, 1, 0xffbb75);
        }
        const int ink = 0x152c44;
        foreach (var x in new[] { 121, 366, 499 })
        {
            Block(x, 139, 4, 91, ink);
            Block(x - 45, 154, 67, 3, ink);
            Line(x, 139, -44, 15, ink);
            Line(x, 139, 20, 15, ink);
            Block(x + 4, 157, 11, 5, ink);
            Block(x - 39, 157, 1, 19, ink);
            Block(x - 40, 176, 3, 3, ink);
            Line(x, 193, -10, 36, ink);
            Line(x + 3, 193, 10, 36, ink);
        }
        for (int i = 0; i < 520; ++i)
        {
            int x = rng.Next(width);
            Block(x, rng.Next(231, 316), rng.Next(2, 15), 1,
                Math.Abs(x - 435) < 22 && i % 4 == 0 ? 0xf3b378 : i % 2 == 0 ? 0x4b7c89 : 0x23465d);
        }
        Block(0, 225, width, 5, ink);
        Block(305, 216, 36, 9, ink);
        Block(344, 219, 15, 6, ink);
        for (int i = 0; i < 23; i++) Block(10 + i * 24, 222, 3, 2, 0xffda87);
        // A small tug with its running lights reflected in the water.
        Block(407, 226, 32, 10, ink);
        Block(410, 218, 16, 8, ink);
        Block(415, 209, 1, 12, ink);
        Block(415, 208, 2, 1, 0xffd599);
        for (int i = 0; i < 3; i++) Block(411 + i * 5, 220, 3, 3, 0xffbc69);
        for (int i = 0; i < 9; i++) Block(390 + i, 235 + i, 69 - i * 2, 1, ink);
        Block(390, 236, 67, 1, 0xa55243);
        Block(0, 273, 184, 6, ink);
        for (int x = 0; x < 183; x += 18) Block(x, 269, 3, 32, ink);
        if (idle)
        {
            Block(0, 0, width, 19, ink);
            Block(15, 6, 54, 6, 0x99f0ca);
            Block(475, 6, 46, 6, 0xffcf88);
            for (int i = 0; i < 6; i++)
            {
                Block(15, 31 + 45 * i, 28, 24, i % 2 == 0 ? 0xffcf88 : 0x99f0ca);
                Block(10, 59 + 45 * i, 38, 4, 0xfffbeb);
            }
            Block(98, 71, 225, 148, ink);
            Block(94, 67, 225, 148, 0xeee8d8);
            Block(99, 72, 215, 17, 0x146566);
            Block(109, 102, 96, 9, ink);
            for (int i = 0; i < 4; i++) Block(110, 126 + i * 11, 172 - (i % 3) * 23, 4, 0x748694);
            Block(110, 182, 82, 21, 0x146566);
            Block(201, 182, 98, 21, 0xffc66b);

            // The native screen uses a rotated patch of the material. Map
            // the idle desktop into that patch, measured on both terminals.
            const int w = 480, h = 720;
            var screen = new Color32[w * h];
            for (int v = 0; v < h; v++)
            {
                int x = Math.Clamp((int)((.724f - (v + .5f) / h) * width / .197f), 0, width - 1);
                for (int u = 0; u < w; u++)
                {
                    int y = Math.Clamp((int)(((u + .5f) / w - .412f) * height / .176f), 0, height - 1);
                    screen[v * w + u] = pixels[y * width + x];
                }
            }
            return Upload(w, h, screen);
        }
        return Upload(width, height, pixels);
    }

    private static Texture2D Upload(int width, int height, Color32[] pixels)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return texture;
    }

    internal Action? Draw(OfficeScreen view, Release1DecisionPromptCard card, Action close, bool focused)
    {
        var color = GUI.color;
        try { return Paint(view, card, close, focused); }
        finally { GUI.color = color; }
    }

    private Action? Paint(OfficeScreen view, Release1DecisionPromptCard card, Action close, bool focused)
    {
        const int ink = 0x16283a, paper = 0xeee8d8, ivory = 0xfffbeb, gold = 0xffc66b,
            sea = 0x146566, ocean = 0x103d50, faded = 0x54616a, shadow = 0x09172a, mint = 0x8fe1c1;
        var scale = Math.Min((Screen.width - 20f) / 1080, (Screen.height - 20f) / 640);
        if (focused) scale *= .93f;
        var left = (Screen.width - 1080 * scale) * .5f;
        var top = (Screen.height - 640 * scale) * .5f;
        if (_sky == null)
        {
            _sky = Harbor();
            _paper = new GUIStyle(GUI.skin.label);
            _paper.normal.background = Texture2D.whiteTexture;
            _wallpaper = new GUIStyle(GUI.skin.label);
            _wallpaper.normal.background = _sky;
            _text = new GUIStyle(GUI.skin.label) { wordWrap = true };
            _hit = new GUIStyle(GUI.skin.label);
            _hit.hover.background = Texture2D.whiteTexture;
            _hit.active.background = Texture2D.whiteTexture;
        }
        var text = _text!;
        var normal = text.normal;
        Action? result = null;
        Color Rgb(int rgb, float alpha = 1) =>
            new((rgb >> 16) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha);
        Rect Box(float x, float y, float w, float h) =>
            new(left + x * scale, top + y * scale, w * scale, h * scale);
        void Fill(float x, float y, float w, float h, int color, float alpha = 1)
        {
            GUI.color = Rgb(color, alpha);
            GUI.Box(Box(x, y, w, h), "", _paper);
        }
        void Write(float x, float y, float w, float h, string value, int size, int color = ink,
            TextAnchor align = TextAnchor.MiddleLeft)
        {
            GUI.color = Color.white;
            text.alignment = align;
            text.fontSize = (int)Math.Round(size * scale);
            normal.textColor = Rgb(color);
            GUI.Box(Box(x, y, w, h), value, text);
        }
        void Hit(float x, float y, float w, float h, Action action)
        {
            GUI.color = Rgb(0xffffff, .16f);
            if (GUI.Button(Box(x, y, w, h), "", _hit)) result = action;
        }
        void Button(int x, int y, int w, string label, Action action, int fill, int color)
        {
            Fill(x + 2, y + 3, w, 38, ink);
            Fill(x, y, w, 38, fill);
            Fill(x, y, w, 2, 0xffffff, .24f);
            Write(x, y, w, 38, label, 16, color, TextAnchor.MiddleCenter);
            Hit(x, y, w, 38, action);
        }
        void Window(int x, int y, int w, int h, string caption, int tint)
        {
            Fill(x + 6, y + 7, w, h, shadow, .62f);
            Fill(x - 2, y - 2, w + 4, h + 4, ink);
            Fill(x, y, w, h, paper);
            Fill(x, y, w, 2, ivory);
            Fill(x + 4, y + 4, w - 8, 32, tint);
            Fill(x + 15, y + 14, 13, 12, gold);
            Fill(x + 17, y + 18, 9, 6, tint);
            Write(x + 35, y + 4, w - 80, 32, caption, 16, ivory);
            if (view.App == OfficeApp.Today) return;
            Fill(x + w - 34, y + 9, 24, 22, paper);
            Write(x + w - 34, y + 8, 24, 23, "x", 17, ink, TextAnchor.MiddleCenter);
            Hit(x + w - 37, y + 6, 30, 28, view.Apps[0].Open);
        }

        void Icon(int x, int y, OfficeApp app)
        {
            void Part(int dx, int dy, int w, int h, int rgb) => Fill(x + dx * 3, y + dy * 3, w * 3, h * 3, rgb);
            switch (app)
            {
                case OfficeApp.Today:
                    Part(0, 0, 12, 9, ivory); Part(1, 1, 10, 6, ink); Part(2, 2, 8, 4, sea);
                    Part(3, 3, 2, 1, mint); Part(5, 4, 2, 1, mint); Part(5, 9, 2, 1, ivory);
                    Part(2, 10, 8, 1, paper); Part(9, 7, 2, 1, sea); break;
                case OfficeApp.Journal:
                    Part(1, 0, 10, 11, 0xb46d57); Part(2, 1, 9, 9, ivory);
                    Part(3, 0, 1, 11, gold); Part(5, 3, 5, 1, sea); Part(5, 5, 4, 1, sea);
                    Part(8, 8, 2, 3, 0xe27852); break;
                case OfficeApp.Mail:
                    Part(0, 2, 12, 8, 0xfbaf4c); Part(0, 2, 12, 1, ivory);
                    for (var k = 0; k < 5; ++k) Part(k, 3 + k, 12 - 2 * k, 1, ivory);
                    Part(5, 6, 2, 2, 0xc95139); break;
                case OfficeApp.Calendar:
                    Part(0, 1, 12, 10, ivory); Part(0, 1, 12, 3, 0xe2694e);
                    Part(2, 0, 1, 3, paper); Part(9, 0, 1, 3, paper);
                    for (int d = 2; d < 11; d += 3) { Part(d, 5, 2, 2, sea); Part(d, 8, 2, 1, sea); }
                    break;
                case OfficeApp.Upgrades:
                    Part(0, 7, 3, 4, mint); Part(4, 5, 3, 6, mint); Part(8, 3, 3, 8, mint);
                    Part(6, 2, 7, 1, gold); Part(7, 1, 5, 1, gold); Part(8, 0, 3, 1, gold); break;
                case OfficeApp.Browser:
                    Part(3, 0, 6, 11, mint); Part(1, 2, 10, 7, mint); Part(2, 1, 8, 9, mint);
                    Part(2, 3, 8, 5, 0x3579ad); Part(4, 1, 4, 9, 0x3579ad);
                    Part(1, 5, 10, 1, mint); Part(5, 1, 2, 9, mint);
                    Part(8, 6, 1, 5, ivory); Part(9, 7, 1, 3, ivory); Part(10, 8, 1, 3, ivory); break;
                case OfficeApp.Dispatch:
                    Part(0, 6, 13, 1, ivory); Part(1, 7, 11, 1, ivory); Part(2, 8, 9, 1, paper);
                    Part(2, 3, 4, 3, ivory); Part(3, 4, 2, 1, ink); Part(3, 0, 1, 4, ivory);
                    Part(4, 0, 3, 2, gold); Part(7, 4, 4, 2, gold); Part(0, 10, 12, 1, mint); break;
                case OfficeApp.Files:
                    Part(0, 1, 5, 2, gold); Part(0, 2, 12, 8, 0xc78331);
                    Part(2, 3, 9, 3, ivory); Part(0, 5, 12, 5, gold); Part(4, 6, 4, 1, ivory); break;
            }
        }

        Fill(-left / scale, -top / scale, Screen.width / scale, Screen.height / scale, shadow, focused ? .14f : .56f);
        Fill(-7, -7, 1094, 654, shadow);
        GUI.color = Color.white;
        GUI.Box(Box(0, 0, 1080, 640), "", _wallpaper);
        Fill(0, 0, 1080, 37, ink);
        Fill(0, 36, 1080, 1, mint, .42f);
        for (int k = 0; k < 3; k++) Fill(17 + k * 6, 19 - k * 4, 4, 7 + k * 4, mint);
        Write(43, 0, 124, 36, "HYLAND OS", 17, ivory);
        Write(176, 0, 310, 36, view.Family ? "FAMILY OFFICE" : "VINCE'S OFFICE", 15, mint);
        Write(602, 0, 155, 36, view.Cash, 16, gold, TextAnchor.MiddleRight);
        var clock = OrganizedCrime.Core.Time.GameClock.MinuteOfDay(view.Minute);
        Write(766, 0, 180, 36, $"DAY {view.Minute / 1440}    {clock / 60:00}:{clock % 60:00}", 15, ivory, TextAnchor.MiddleCenter);
        Fill(952, 6, 119, 24, ocean);
        Write(951, 4, 118, 28, "Log off  [Esc]", 14, ivory, TextAnchor.MiddleCenter);
        Hit(948, 2, 126, 32, close);

        for (int i = 0; i < view.Apps.Length; ++i)
        {
            var y = 44 + i * 74;
            var link = view.Apps[i];
            var active = (int)view.App == i;
            Fill(12, y, 107, 71, active ? sea : shadow, active ? .92f : .68f);
            if (active) Fill(12, y, 3, 71, gold);
            Icon(48, y + 7, (OfficeApp)i);
            Write(13, y + 44, 106, 24, link.Label, 15, ivory, TextAnchor.MiddleCenter);
            Hit(12, y, 107, 71, link.Open);
        }

        var journal = view.Journal;
        if (view.App == OfficeApp.Today)
        {
            Window(171, 103, 554, 338, "Today   /   Family work", ocean);
            Write(196, 154, 175, 29, $"CHAPTER   0{journal.Chapter}", 16, sea);
            Write(366, 154, 330, 29, journal.Role, 16, faded, TextAnchor.MiddleRight);
            for (var i = 0; i < 4; i++)
                Fill(198 + i * 126, 191, 119, 5, i < journal.Chapter ? sea : 0xc9c4b6);
            Write(195, 207, 500, 48, journal.Title, 30);
            Write(195, 255, 494, 87, journal.Objective, 20);
            Fill(198, 353, 497, 1, 0xb0b4af);
            Button(198, 377, 233, card.PrimaryLabel + "   [Enter]", card.PrimaryAction, sea, ivory);
            Button(449, 377, 244, "Browse upgrades", view.Apps[4].Open, gold, ink);

            Window(749, 133, 286, 190, "Inbox", sea);
            Write(768, 182, 244, 23, journal.Mail[0].Tag, 14, sea);
            Write(768, 203, 244, 53, journal.Mail[0].Title, 20);
            Button(769, 265, 241, "Open mail", view.Apps[2].Open, 0xd1ded6, ink);
            Window(749, 342, 286, 151, "Web bookmarks", ocean);
            for (int i = 0; i < view.Groups.Length; i++)
            {
                var bookmark = view.Groups[i];
                Button(769, 390 + 47 * i, 241, bookmark.Label, bookmark.Open, i == 0 ? 0xd8e3e8 : 0xe8deda, ink);
            }
            Fill(169, 560, 867, 43, shadow, .89f);
            Write(187, 560, 823, 43, view.Summary, 17, ivory);
        }
        else if (view.Site is { } page)
        {
            bool police = view.Group == 0;
            var banner = police ? 0x183451 : 0x472f40;
            var accent = police ? 0xffcf70 : 0x9de2ca;
            var pale = police ? 0xd8e3e8 : 0xe8deda;
            Window(148, 65, 902, 526, "Harbor Browser", ocean);
            for (int i = 0; i < view.Groups.Length; ++i)
            {
                var tab = view.Groups[i];
                int x = 164 + i * 173;
                Fill(x, 113, 169, 37, view.Group == i ? banner : 0xd5d6ca);
                Write(x, 113, 169, 37, tab.Label, 17, view.Group == i ? ivory : ink, TextAnchor.MiddleCenter);
                Hit(x, 113, 169, 37, tab.Open);
            }
            Fill(521, 113, 513, 32, ivory);
            Fill(533, 125, 8, 8, sea);
            Write(552, 113, 465, 32, police ? "hpd.hyland   /   local records" : "federal.hyland   /   case review", 16, faded);

            Fill(164, 150, 870, 375, ivory);
            Fill(164, 150, 870, 81, banner);
            Fill(164, 228, 870, 3, accent);
            if (police)
            {
                // Enamel shield.
                Fill(191, 170, 42, 25, accent);
                for (int i = 0; i < 6; i++) Fill(194 + 3 * i, 195 + i * 3, 36 - i * 6, 3, accent);
                Fill(197, 176, 30, 15, banner);
                Fill(206, 182, 12, 3, accent);
                Fill(211, 178, 3, 11, accent);
            }
            else
            {
                for (int i = 0; i < 6; i++) Fill(210 - i * 4, 168 + i * 2, 4 + 8 * i, 2, accent);
                Fill(190, 180, 44, 3, accent);
                for (int i = 0; i < 4; i++) Fill(194 + i * 10, 186, 6, 17, accent);
                Fill(190, 206, 44, 4, accent);
            }
            Write(255, 159, 593, 39, police ? "Hyland Police Department" : "Federal Case Bureau", 27, ivory);
            Write(256, 194, 558, 25, police ? "CHIEF CAMPBELL    /    LOCAL AFFAIRS" : "WATERFRONT DIVISION    /    SHIPPING", 15, accent);
            Write(841, 166, 166, 46, $"DAY  {view.Minute / 1440:000}", 18, accent, TextAnchor.MiddleRight);

            Fill(164, 231, 268, 294, pale);
            Write(187, 251, 226, 25, police ? "LOCAL STANDING" : "FEDERAL PRESSURE", 15, banner);
            Write(186, 277, 233, 42, page.Standing, 26, banner);
            Write(187, 318, 228, 53, page.Detail, 17, ink, TextAnchor.UpperLeft);
            Fill(189, 386, 216, 1, banner, .3f);
            Write(187, 403, 234, 31, page.Paid ? "AMOUNT PAID" : view.Confirm ? "AMOUNT TO PAY" : "CURRENT OFFER", 15, banner);
            Write(186, 435, 229, 48, page.Price == 0 ? "None" : $"${page.Price:N0}", 27, banner);
            if (!police && journal.Jobs[0].Tag == OfficeJournal.CaseTag)
                Button(185, 477, 226, "Open case file", view.Apps[(int)OfficeApp.Journal].Open, banner, ivory);

            Write(458, 245, 554, 40, page.Heading, 25, banner);
            Write(459, 291, 543, 83, page.Effect, 18, ink, TextAnchor.UpperLeft);
            Fill(461, 379, 537, 70, pale);
            Fill(461, 379, 4, 70, banner);
            Write(476, 379, 503, 70, page.Alternative, 16, banner);
            Button(461, 466, 258, card.PrimaryLabel + "   [Enter]", card.PrimaryAction,
                view.Confirm ? pale : banner, view.Confirm ? ink : ivory);
            Button(732, 466, 266, card.SecondaryLabel + "   [N]", card.SecondaryAction!,
                view.Confirm ? gold : pale, ink);
            Fill(164, 539, 870, 37, banner);
            Write(180, 539, 838, 37, view.Status, 16, view.Confirm ? gold : ivory);
        }
        else
        {
            var dispatch = view.App == OfficeApp.Dispatch;
            var trade = view.App == OfficeApp.Upgrades;
            var files = view.App == OfficeApp.Files;
            var name = view.Apps[(int)view.App].Label;
            Window(148, 65, 902, 526, name + (files ? "   /   Local disk" : ""), files ? 0x664460 : ocean);
            if (trade)
            {
                for (int i = 0; i < view.Groups.Length; i++)
                {
                    var tab = view.Groups[i];
                    var x = 164 + 174 * i;
                    Fill(x, 112, 170, 36, i == view.Group ? sea : 0xd5d6ca);
                    Write(x, 112, 170, 36, tab.Label, 16, i == view.Group ? ivory : ink, TextAnchor.MiddleCenter);
                    Hit(x, 112, 170, 36, tab.Open);
                }
            }
            var start = trade ? 159 : 114;
            Fill(164, start, 251, 526 - start, 0xd9d9cc);
            var row = Math.Min(51, (526 - start) / Math.Max(1, view.Rows.Length));
            if (view.Rows.Length == 0)
            {
                Fill(164, start, 251, 119, ocean);
                Write(182, start + 12, 205, 36, "NEW MESSAGE", 16, mint);
                Write(182, start + 48, 210, 62, $"Chapter {journal.Chapter}", 19, ivory);
            }
            for (int i = 0; i < view.Rows.Length; ++i)
            {
                var entry = view.Rows[i];
                int y = start + row * i;
                var chosen = view.Selected == i;
                if (chosen)
                {
                    Fill(164, y, 251, row, sea);
                    Fill(164, y, 5, row, gold);
                }
                else Fill(173, y + row - 1, 231, 1, 0xc6c8bf);
                Write(178, y, 231, row, entry.Label, row < 35 || entry.Label.Length > 23 ? 15 : 17, chosen ? ivory : ink);
                Hit(164, y, 251, row, entry.Open);
            }

            Fill(426, start, 605, 526 - start, ivory);
            var tx = 448;
            var header = start + 10;
            if (dispatch && card.Board is { } shipping)
            {
                var office = shipping.Office;
                var trip = office.Manifest;
                var units = trip is { ClaimUnits: > 0 } ? trip.ClaimUnits : trip is { IsClosed: false } ? trip.Staged : 0;
                var capacity = trip is { IsClosed: false, Dispatched: true } ? trip.Stats.Capacity : office.Stats.Capacity;
                var away = trip?.Stage is Chapter4ShipmentStage.Underway or Chapter4ShipmentStage.Decision;
                Fill(426, start, 605, 55, ocean);
                Fill(445, start + 38, 111, 2, mint);
                var bow = away ? 483 : 458;
                Fill(bow, start + 29, 70, 7, ivory);
                Fill(bow + 6, start + 36, 58, 2, ivory);
                Fill(bow + 8, start + 17, 17, 13, ivory);
                Fill(bow + 7, start + 15, 19, 3, gold);
                Fill(bow + 11, start + 21, 9, 3, ink);
                for (int i = 0; i < 6 && units * 6 > i * capacity; ++i)
                    Fill(bow + 28 + i % 3 * 12, start + 22 - i / 3 * 7, 10, 6, i % 2 == 1 ? mint : gold);
                Write(568, start, 441, 55, $"Ship 01    /    {(away ? "At sea" : "Moored")}    /    {units} of {capacity} units", 17, ivory);
                header += 47;
            }
            else Write(tx, header, 550, 27, view.Tag, 15, files ? 0x844d6e : sea);
            var titleTop = header + (dispatch && card.Board != null ? 4 : 29);
            Write(tx, titleTop, 555, 47, card.Title, card.Title.Length > 29 ? 21 : 25);
            Fill(tx + 2, titleTop + 51, 554, 1, 0xc4c7bd);
            int bodyTop = titleTop + 59;
            var content = Release1PlayerCopy.Normalize(card.Body);
            Write(tx, bodyTop, 556, 455 - bodyTop, content,
                dispatch && (content.Count(ch => ch == '\n') >= 6 || content.Length > 220) ? 16 : 18,
                ink, TextAnchor.UpperLeft);
            var a = card.PrimaryLabel + "   [Enter]";
            Button(tx, 470, card.SecondaryAction == null ? 555 : 265, a, card.PrimaryAction,
                view.Confirm ? 0xd9d9cc : sea, view.Confirm ? ink : ivory);
            if (card.SecondaryAction != null)
                Button(726, 470, 277, card.SecondaryLabel + "   [N]", card.SecondaryAction,
                    view.Confirm ? gold : 0xd1ded6, ink);
            Fill(164, 540, 867, 36, ocean);
            Write(177, 540, 841, 36, view.Status, 16, trade && !view.Actionable ? gold : mint);
        }
        return result;
    }
}
