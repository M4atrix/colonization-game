using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

// Editor-only helper for checking UI legibility. Write a scene name into
// Temp/ui-start.request ("MainMenu" or "Map01") to enter Play mode, then write a
// step into Temp/ui-shot.request: "map", "town", "europe", "menu". Screenshots go
// to Temp/ui-shots/<step>.png. Refuses to switch scenes when the open scene has
// unsaved edits.
[InitializeOnLoad]
public static class UIScreenshotCheck
{
    static string pending; static int framesLeft;
    static UIScreenshotCheck()
    {
        EditorApplication.update += Check;
        // Lets outside tooling notice that scripts finished (re)compiling.
        File.WriteAllText("Temp/ui-domain.stamp", System.DateTime.Now.Ticks.ToString());
    }

    static void Check()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (File.Exists("Temp/ui-start.request") && EditorApplication.isPlaying)
        {
            EditorApplication.isPaused = false; EditorApplication.isPlaying = false; return; // stop first, start next tick
        }
        if (!EditorApplication.isPlayingOrWillChangePlaymode && File.Exists("Temp/ui-start.request"))
        {
            string scene = File.ReadAllText("Temp/ui-start.request").Trim();
            File.Delete("Temp/ui-start.request");
            if (EditorSceneManager.GetActiveScene().isDirty) { Debug.LogWarning("UI_SHOT_SKIPPED: open scene has unsaved changes"); return; }
            EditorSceneManager.OpenScene("Assets/Scenes/" + scene + ".unity");
            EditorApplication.isPlaying = true;
            return;
        }
        if (File.Exists("Temp/ui-stop.request") && EditorApplication.isPlaying) { File.Delete("Temp/ui-stop.request"); EditorApplication.isPlaying = false; return; }
        if (!EditorApplication.isPlaying) return;

        if (pending != null)
        {
            if (--framesLeft > 0) return;
            Directory.CreateDirectory("Temp/ui-shots");
            ScreenCapture.CaptureScreenshot("Temp/ui-shots/" + pending + ".png");
            Debug.Log("UI_SHOT_TAKEN " + pending);
            pending = null; return;
        }
        if (!File.Exists("Temp/ui-shot.request")) return;
        string step;
        try { step = File.ReadAllText("Temp/ui-shot.request").Trim(); } catch (IOException) { return; } // still being written
        File.Delete("Temp/ui-shot.request");

        if (step.StartsWith("click:"))
        {
            string key = step.Substring(6).ToLowerInvariant();
            foreach (var b in Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
            {
                var label = b.GetComponentInChildren<TMPro.TMP_Text>();
                string txt = (b.name + " " + (label != null ? label.text : "")).ToLowerInvariant();
                if (b.isActiveAndEnabled && txt.Contains(key)) { b.onClick.Invoke(); Debug.Log("UI_CLICKED " + b.name); break; }
            }
            step = "after-" + key.Replace(' ', '_');
        }
        else if (step == "tree")
        {
            var sb = new System.Text.StringBuilder(); var corners = new Vector3[4];
            foreach (var rt in Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None))
            {
                if (!rt.gameObject.activeInHierarchy || rt.GetComponentInParent<Canvas>() == null) continue;
                if (rt.name.StartsWith("StockSlot") && rt.parent.name.StartsWith("StockSlot")) continue;
                rt.GetWorldCorners(corners);
                var img = rt.GetComponent<UnityEngine.UI.Image>();
                string path = rt.name; for (var p = rt.parent; p != null; p = p.parent) path = p.name + "/" + path;
                sb.AppendLine($"{path} [{corners[0].x:0},{Screen.height - corners[1].y:0} {corners[2].x - corners[0].x:0}x{corners[1].y - corners[0].y:0}]" +
                    (img != null ? $" img={(img.sprite ? img.sprite.name : "-")} col={ColorUtility.ToHtmlStringRGBA(img.color)}" : ""));
            }
            Directory.CreateDirectory("Temp/ui-shots");
            File.WriteAllText("Temp/ui-shots/tree.txt", sb.ToString());
            return;
        }
        else if (step == "dump")
        {
            var sb = new System.Text.StringBuilder();
            foreach (var t in Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
                if (t.isActiveAndEnabled && t.text.Trim().Length > 0)
                    sb.AppendLine($"{t.fontSize:0} auto={t.enableAutoSizing} col={ColorUtility.ToHtmlStringRGB(t.color)} {t.transform.parent?.name}/{t.name}: {t.text.Replace('\n', ' ')}");
            foreach (var b in Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
                if (b.isActiveAndEnabled) sb.AppendLine($"BUTTON {b.transform.parent?.name}/{b.name} interactable={b.interactable}");
            foreach (var t in Object.FindObjectsByType<UnityEngine.UI.Text>(FindObjectsSortMode.None))
                if (t.isActiveAndEnabled) sb.AppendLine($"LEGACY {t.fontSize} {t.name}: {t.text}");
            File.WriteAllText("Temp/ui-shots/dump.txt", sb.ToString());
            return;
        }

        var gm = GameManager.instance; var ui = UIManager.instance;
        if (gm != null && ui != null)
        {
            if (step == "town")
            {
                if (gm.CurTown == null) File.WriteAllText("Temp/town-check.request", "");
                else gm.SetupCurrentTown(gm.CurTown);
            }
            else if (step == "europe" && !ui.InEurope) gm.EuropePanel();
            else if (step == "esc") ui.CloseOpenPanel();
            else if (step == "endturn") gm.Endturn();
            else if (step == "seas" && gm.CurUnit is NavalUnit ship) EuropeManager.instance.QuestionGoToEurope(ship);
            else if (step == "map")
            {
                if (ui.InEurope) ui.ToggleEuropePanel(false);
                if (ui.TownPanel.activeSelf) ui.ToggleTownPanel(false);
            }
        }
        pending = step; framesLeft = 40;
        EditorApplication.QueuePlayerLoopUpdate();
    }
}
