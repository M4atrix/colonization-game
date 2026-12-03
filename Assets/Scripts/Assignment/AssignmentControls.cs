using UnityEngine;

// Map HUD: turn/treasury info, the selected unit, the King's request and the
// command buttons. Drawn with IMGUI so it needs no scene changes, but styled to
// match the parchment/dark-green look of the rest of the game's UI.
public class AssignmentControls : MonoBehaviour
{
    static readonly Color Ink = new Color(.11f, .14f, .12f, .93f);
    static readonly Color InkLight = new Color(.20f, .26f, .21f, .97f);
    static readonly Color InkHover = new Color(.30f, .38f, .26f, 1f);
    static readonly Color Gold = new Color(.86f, .70f, .36f, 1f);
    static readonly Color Cream = new Color(1f, .94f, .77f, 1f);

    GUIStyle panel, title, text, small, hint, button, bar, barFill;
    bool stylesReady;

    static Texture2D Tex(Color c)
    {
        var t = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        t.SetPixel(0, 0, c); t.Apply(); return t;
    }

    static Texture2D Framed(Color fill, Color border)
    {
        const int s = 8;
        var t = new Texture2D(s, s) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
        for (int x = 0; x < s; x++) for (int y = 0; y < s; y++)
            t.SetPixel(x, y, x == 0 || y == 0 || x == s - 1 || y == s - 1 ? border : fill);
        t.Apply(); return t;
    }

    void BuildStyles()
    {
        if (stylesReady) return;
        stylesReady = true;
        panel = new GUIStyle(GUI.skin.box) { padding = new RectOffset(14, 14, 10, 12), border = new RectOffset(3, 3, 3, 3) };
        panel.normal.background = Framed(Ink, Gold);
        title = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, richText = true };
        title.normal.textColor = Gold;
        text = new GUIStyle(GUI.skin.label) { fontSize = 18, richText = true, wordWrap = true };
        text.normal.textColor = Cream;
        small = new GUIStyle(text) { fontSize = 17 };
        small.normal.textColor = new Color(.93f, .88f, .74f);
        hint = new GUIStyle(small) { fontSize = 15, fontStyle = FontStyle.Italic };
        hint.normal.textColor = new Color(.78f, .84f, .70f);
        button = new GUIStyle(GUI.skin.button) { fontSize = 17, fixedHeight = 36, richText = true, border = new RectOffset(3, 3, 3, 3), margin = new RectOffset(0, 0, 3, 3) };
        button.normal.background = Framed(InkLight, new Color(Gold.r, Gold.g, Gold.b, .6f));
        button.hover.background = Framed(InkHover, Gold);
        button.active.background = Framed(Gold * .7f, Gold);
        button.normal.textColor = button.hover.textColor = Cream;
        button.active.textColor = Color.white;
        bar = new GUIStyle { normal = { background = Framed(new Color(.04f, .05f, .04f, 1f), new Color(Gold.r, Gold.g, Gold.b, .45f)) }, border = new RectOffset(1, 1, 1, 1) };
        barFill = new GUIStyle { normal = { background = Tex(new Color(.48f, .70f, .33f, 1f)) } };
    }

    void OnGUI()
    {
        var gm = GameManager.instance;
        var ui = UIManager.instance;
        if (gm == null || ui == null || gm.PlayerFaction == null || ui.TownPanel.activeSelf || AssignmentStory.Showing) return;

        BuildStyles();
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float w = Screen.width / scale, h = Screen.height / scale;

        DrawStatus(gm, w);
        if (!ui.InEurope)
        {
            DrawUnitPanel(gm, h);
            DrawQuest(w);
        }
        GUI.enabled = true;
        GUI.matrix = Matrix4x4.identity;
    }

    void DrawStatus(GameManager gm, float screenW)
    {
        GUILayout.BeginArea(new Rect(14, 14, 290, 400));
        GUILayout.BeginVertical(panel);
        GUILayout.Label("Project Colonization", title);
        GUILayout.Label($"<b>{gm.PlayerFaction.Nation}</b>   •   Year <b>{gm.Year}</b>", text);
        GUILayout.Label($"Gold: <color=#f2c55c><b>{gm.PlayerFaction.Money}</b></color>   Colonies: <b>{gm.PlayerFaction.Towns.Count}</b>", text);
        GUILayout.Space(6);

        GUI.enabled = gm.PlayerTurn;
        if (GUILayout.Button("Next unit  [Tab]", button))
        {
            if (UIManager.instance.InEurope) UIManager.instance.ToggleEuropePanel(false);
            gm.SelectNextPlayerUnit();
        }
        if (GUILayout.Button("<b>End turn</b>  [Backspace]", button)) gm.Endturn();
        if (GUILayout.Button(UIManager.instance.InEurope ? "Return to map  [E]" : "Europe  [E]", button)) gm.EuropePanel();
        GUI.enabled = true;
        if (!gm.PlayerTurn) GUILayout.Label("<i>Other nations are moving...</i>", small);
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    void DrawUnitPanel(GameManager gm, float screenH)
    {
        Unit unit = gm.CurUnit;
        if (unit == null || unit.Faction != gm.PlayerFaction) return;

        LandUnit land = unit as LandUnit;
        NavalUnit ship = unit as NavalUnit;
        bool onMap = gm.IsSelectableOnMap(unit);

        GUILayout.BeginArea(new Rect(14, screenH - 414, 340, 400));
        GUILayout.FlexibleSpace();
        GUILayout.BeginVertical(panel);

        GUILayout.BeginHorizontal();
        Sprite s = unit.UnitSprite != null ? unit.UnitSprite.sprite : null;
        Rect iconRect = GUILayoutUtility.GetRect(64, 64, GUILayout.Width(64), GUILayout.Height(64));
        if (s != null && s.texture != null)
        {
            Rect tr = s.textureRect;
            Rect uv = new Rect(tr.x / s.texture.width, tr.y / s.texture.height, tr.width / s.texture.width, tr.height / s.texture.height);
            float aspect = tr.width / tr.height;
            Rect fit = aspect >= 1 ? new Rect(iconRect.x, iconRect.y + (64 - 64 / aspect) / 2, 64, 64 / aspect)
                                   : new Rect(iconRect.x + (64 - 64 * aspect) / 2, iconRect.y, 64 * aspect, 64);
            GUI.DrawTextureWithTexCoords(fit, s.texture, uv);
        }
        GUILayout.BeginVertical();
        GUILayout.Label($"<b>{unit.UnitName}</b>", text);
        GUILayout.Label(StatusText(unit, onMap), small);
        GUILayout.EndVertical();
        GUILayout.EndHorizontal();

        // Moves bar
        GUILayout.Label($"Moves {unit.MovePoint}/{unit.MovePointMax}    Strength {unit.Strength}", small);
        Rect barRect = GUILayoutUtility.GetRect(280, 10);
        GUI.Box(barRect, GUIContent.none, bar);
        float frac = unit.MovePointMax > 0 ? Mathf.Clamp01((float)unit.MovePoint / unit.MovePointMax) : 0;
        GUI.Box(new Rect(barRect.x, barRect.y, barRect.width * frac, barRect.height), GUIContent.none, barFill);

        if (ship != null)
            GUILayout.Label($"Hold: {ship.CargoList.Count + ship.Passengers.Count}/{ship.CargoHoldNum} slots  ({ship.CargoList.Count} goods, {ship.Passengers.Count} passengers)", small);

        GUI.enabled = gm.PlayerTurn && onMap;
        if (land != null)
        {
            if (land.LandUnitType == LandUnitType.HardyPioneers)
            {
                GUILayout.Label($"Tools: {land.ToolsNum}/100", small);
                if (GUILayout.Button("Clear forest  [P]", button)) land.ClearingLand();
            }
            if (land.CanFoundColony && GUILayout.Button("Found colony  [B]", button)) land.BuildSettlement();
        }
        if (unit.CurHex != null && unit.CurHex.HasTown && unit.CurHex.Town != null && unit.CurHex.Town.Faction == gm.PlayerFaction
            && GUILayout.Button("Open colony  [Enter]", button))
            gm.SetupCurrentTown(unit.CurHex.Town);
        GUI.enabled = true;
        if (onMap && unit.UnitStatus != UnitStatus.OnBoard)
            GUILayout.Label("Right-click an adjacent hex to move", hint);

        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    static string StatusText(Unit unit, bool onMap)
    {
        if (!onMap)
        {
            if (unit.CurHex == null) return "At sea / in Europe";
            switch (unit.UnitStatus)
            {
                case UnitStatus.WorkInField: return "Working the fields";
                case UnitStatus.WorkInTown: return "Working in a workshop";
                default: return "Waiting in Europe";
            }
        }
        switch (unit.UnitStatus)
        {
            case UnitStatus.OnBoard: return "Aboard ship - right-click land to disembark";
            case UnitStatus.Clearing: return "Clearing forest (done next turn)";
            case UnitStatus.Building: return "Founding a colony (done next turn)";
            default:
                if (unit.CurHex == null) return "";
                string terrain = unit.CurHex.HasForest ? unit.CurHex.HexName + " (forest)" : unit.CurHex.HexName;
                return "On " + terrain;
        }
    }

    void DrawQuest(float screenW)
    {
        var eu = EuropeManager.instance;
        if (eu == null) return;
        string[] names = { "Sugar", "Tobacco", "Cotton" };
        GUILayout.BeginArea(new Rect(screenW - 314, 14, 300, 400));
        GUILayout.BeginVertical(panel);
        GUILayout.Label("King's Request", title);
        if (eu.KingQuestDone)
        {
            GUILayout.Label($"<color=#9fe07a>Completed!</color> Trade income: {eu.TotalTradeIncome}", small);
        }
        else
        {
            for (int i = 0; i < EuropeManager.QuestProducts.Length; i++)
            {
                int id = EuropeManager.QuestProducts[i];
                int p = eu.QuestProgress(id);
                GUILayout.Label($"Sell {names[i]}: {p}/{EuropeManager.QUEST_AMOUNT}", small);
                Rect r = GUILayoutUtility.GetRect(260, 10);
                GUI.Box(r, GUIContent.none, bar);
                GUI.Box(new Rect(r.x, r.y, r.width * p / EuropeManager.QUEST_AMOUNT, r.height), GUIContent.none, barFill);
            }
            GUILayout.Space(4);
            GUILayout.Label($"Reward: <color=#f2c55c><b>{EuropeManager.QUEST_REWARD} gold</b></color>", small);
        }
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
}
