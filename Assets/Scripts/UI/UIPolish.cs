using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Legibility pass for the colony and Europe screens, applied once at start-up so
// the scene file itself does not need hand edits. Dark-green panels, cream text
// and gold accents match the map HUD.
public static class UIPolish
{
    public static readonly Color Ink = new Color(.13f, .17f, .14f, .97f);
    public static readonly Color InkLight = new Color(.20f, .27f, .21f, 1f);
    public static readonly Color Gold = new Color(.86f, .70f, .36f, 1f);
    public static readonly Color Cream = new Color(1f, .94f, .77f, 1f);

    public static void Apply(GameObject townPanel, GameObject europePanel)
    {
        foreach (var root in new[] { townPanel, europePanel })
        {
            if (root == null) continue;
            StyleStockBar(root.transform.Find("ProductPanel"));
            StyleHeader(root.transform.Find("NamePanel"));
        }
        if (europePanel != null) StyleEurope(europePanel.transform);
        if (townPanel != null) StyleTown(townPanel.transform);
    }

    // Goods bar: light-grey tiles with white numbers were hard to read.
    static void StyleStockBar(Transform bar)
    {
        if (bar == null) return;
        foreach (Transform slot in bar)
        {
            var bg = slot.GetComponent<Image>();
            if (bg != null) { bg.color = Ink; Outline(slot.gameObject, .45f); }
            foreach (var t in slot.GetComponentsInChildren<TMP_Text>(true))
            {
                t.color = Cream; t.fontStyle = FontStyles.Bold;
                t.enableAutoSizing = true; t.fontSizeMin = 22; t.fontSizeMax = 36;
               
            }
        }
    }

    // Header strip: opaque so the faint baked-in labels of the background art no
    // longer show through, drawn above the terrain art that overflows upward, and
    // with a visible close button.
    static void StyleHeader(Transform header)
    {
        if (header == null) return;
        var img = header.GetComponent<Image>();
        if (img != null) img.color = new Color(Ink.r, Ink.g, Ink.b, 1f);
        header.SetAsLastSibling();
        Outline(header.gameObject, .6f);

        var money = header.Find("MoneyText (TMP)");
        if (money != null)
        {
            var t = money.GetComponent<TMP_Text>();
            t.color = Gold; t.fontSize = 32; t.alignment = TextAlignmentOptions.Right;
            var r = t.rectTransform; r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, .5f);
            r.anchoredPosition = new Vector2(-170, 0); r.sizeDelta = new Vector2(420, 50);
        }

        var exit = header.Find("ExitButton");
        if (exit != null)
        {
            var r = (RectTransform)exit; r.sizeDelta = new Vector2(130, 40);
            r.anchoredPosition += new Vector2(-45, 0);
            StyleButton(exit.GetComponent<Button>(), "Close  [Esc]", 20);
        }
    }

    // The colony header had no name or year, only faded labels baked into the art.
    public static void SetTownTitle(GameObject townPanel, Town town)
    {
        var header = townPanel == null ? null : townPanel.transform.Find("NamePanel");
        if (header == null || town == null) return;
        var title = header.Find("TownTitle")?.GetComponent<TextMeshProUGUI>();
        if (title == null)
        {
            var go = new GameObject("TownTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(header, false);
            var r = (RectTransform)go.transform;
            r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(.6f, 1); r.offsetMin = new Vector2(24, 0); r.offsetMax = Vector2.zero;
            title = go.GetComponent<TextMeshProUGUI>();
            title.fontSize = 30; title.color = Cream; title.alignment = TextAlignmentOptions.MidlineLeft; title.raycastTarget = false;
        }
        var gm = GameManager.instance;
        int number = town.Faction != null ? town.Faction.Towns.IndexOf(town) + 1 : 1;
        title.text = $"<b><color=#dbb35c>{(town.Faction != null ? town.Faction.Nation + " " : "")}Colony {number}</color></b>    Year {gm.Year}";
    }

    public static void StyleButton(Button b, string label, float size)
    {
        if (b == null) return;
        var img = b.GetComponent<Image>();
        if (img != null) img.color = InkLight;
        var colors = b.colors;
        colors.normalColor = Color.white; colors.highlightedColor = new Color(1.35f, 1.3f, 1.05f);
        colors.pressedColor = new Color(.8f, .7f, .45f); colors.colorMultiplier = 1.4f;
        b.colors = colors;
        Outline(b.gameObject, .8f);
        foreach (var t in b.GetComponentsInChildren<TMP_Text>(true))
        {
            if (label != null) t.text = label;
            t.color = Cream; t.fontSize = size; t.enableAutoSizing = false;
            t.alignment = TextAlignmentOptions.Center;
        }
    }

    static void StyleEurope(Transform eu)
    {
        var buttons = eu.Find("ButtonPanel");
        if (buttons != null)
        {
            // It was drawn under the dock panel, cutting the Train button in half.
            buttons.SetAsLastSibling();
            ((RectTransform)buttons).anchoredPosition += new Vector2(0, 30);
            foreach (var b in buttons.GetComponentsInChildren<Button>(true)) StyleButton(b, null, 26);
        }
        StylePicker(eu.Find("TrainPanel"));
        StylePicker(eu.Find("PurchasePanel"));

        // The "1/4" figures on the goods bar had no legend.
        var market = eu.Find("ProductPanel");
        if (market != null && market.Find("PriceLegend") == null)
        {
            var go = new GameObject("PriceLegend", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            go.GetComponent<LayoutElement>().ignoreLayout = true;
            go.transform.SetParent(market, false);
            var r = (RectTransform)go.transform;
            r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(.5f, 0);
            r.offsetMin = new Vector2(14, 4); r.offsetMax = new Vector2(-14, 34);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = "<b><color=#dbb35c>MARKET PRICES</color></b>   sell / buy per unit  -  drag goods between the market and a ship's hold";
            t.fontSize = 20; t.color = Cream; t.alignment = TextAlignmentOptions.BottomLeft; t.raycastTarget = false;
        }

        var units = eu.Find("UnitPanel");
        if (units == null) return;
        Section(units.Find("InboundPanel"), "Sailing to Europe", "Ships arrive here after crossing");
        Section(units.Find("OutboundPanel"), "Bound for the New World", "Drag a ship here to set sail");
        Section(units.Find("PortPanel"), "Ships in Port", "Click a ship, then drag goods to or from its hold");
        Section(units.Find("UnitPanel"), "Colonists on the Docks", "Drag a colonist onto a ship to board");
        eu.Find("NamePanel")?.SetAsLastSibling();
    }

    // Train / Purchase pop-ups: the list sat on light grey with cream text, the
    // rows gave no hover feedback and the close "X" was white on white.
    static void StylePicker(Transform picker)
    {
        if (picker == null) return;
        var list = new Color(.17f, .22f, .18f, .98f);
        var select = picker.Find("SelectPanel");
        if (select != null)
        {
            if (select.TryGetComponent(out Image selectBg)) selectBg.color = list;
            var scroll = select.Find("Scroll View");
            if (scroll != null && scroll.TryGetComponent(out Image scrollBg)) scrollBg.color = list;
            var bar = select.Find("Scroll View/Scrollbar Vertical");
            if (bar != null)
            {
                if (bar.TryGetComponent(out Image track)) track.color = new Color(.08f, .10f, .09f, 1f);
                var handle = bar.Find("Sliding Area/Handle");
                if (handle != null && handle.TryGetComponent(out Image grip)) grip.color = new Color(Gold.r, Gold.g, Gold.b, .75f);
            }
        }

        foreach (var row in picker.GetComponentsInChildren<Button>(true))
        {
            if (row.name == "ExitButton") continue;
            var img = row.GetComponent<Image>();
            if (img != null)
            {
                img.color = Color.white;
                row.targetGraphic = img;
                if (!img.TryGetComponent(out UnityEngine.UI.Outline o)) o = img.gameObject.AddComponent<UnityEngine.UI.Outline>();
                o.effectColor = new Color(Gold.r, Gold.g, Gold.b, .25f); o.effectDistance = new Vector2(0, -1.5f);
            }
            var c = row.colors;
            c.normalColor = new Color(1, 1, 1, .03f);
            c.highlightedColor = c.selectedColor = new Color(Gold.r, Gold.g, Gold.b, .22f);
            c.pressedColor = new Color(Gold.r, Gold.g, Gold.b, .38f);
            c.disabledColor = new Color(0, 0, 0, .35f);
            c.colorMultiplier = 1; c.fadeDuration = .08f;
            row.colors = c; row.transition = Selectable.Transition.ColorTint;
            foreach (var t in row.GetComponentsInChildren<TMP_Text>(true))
                t.color = t.name.StartsWith("Price") ? Gold : Cream;
        }

        var exit = picker.Find("LabelPanel/ExitButton") ?? picker.Find("ExitButton");
        if (exit != null)
        {
            ((RectTransform)exit).sizeDelta = new Vector2(48, 40);
            StyleButton(exit.GetComponent<Button>(), "X", 24);
        }
    }

    static void StyleTown(Transform town)
    {
        var units = town.Find("UnitPanel");
        if (units == null) return;
        Section(units.Find("OutsidePanel"), "Colonists Outside the Town", "Drag onto a land hex or a workshop");
        Section(units.Find("PortPanel"), "Ships in Harbor", "Click a ship to load or unload");
        var food = units.Find("FoodText (TMP)");
        if (food != null) { var t = food.GetComponent<TMP_Text>(); t.color = Cream; }
    }

    // Small heading strip along the top edge of an unlabeled panel.
    static void Section(Transform panel, string heading, string help)
    {
        if (panel == null || panel.Find("SectionLabel") != null) return;
        var go = new GameObject("SectionLabel", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
        go.GetComponent<LayoutElement>().ignoreLayout = true; // some panels lay out their unit icons
        go.transform.SetParent(panel, false);
        var r = (RectTransform)go.transform;
        r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(.5f, 1);
        r.offsetMin = new Vector2(14, -52); r.offsetMax = new Vector2(-10, -4);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = $"<b><color=#dbb35c>{heading.ToUpperInvariant()}</color></b>\n<size=75%>{help}</size>";
        t.fontSize = 21; t.color = Cream; t.lineSpacing = -8;
        t.alignment = TextAlignmentOptions.TopLeft; t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Ellipsis;
        go.transform.SetAsLastSibling(); // above sibling panels that overlap the top edge
    }

    static void Outline(GameObject go, float alpha)
    {
        if (!go.TryGetComponent(out UnityEngine.UI.Outline o)) o = go.AddComponent<UnityEngine.UI.Outline>();
        o.effectColor = new Color(Gold.r, Gold.g, Gold.b, alpha); o.effectDistance = new Vector2(1.5f, -1.5f);
    }
}
