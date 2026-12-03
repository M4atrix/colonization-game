using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private string nextScene;

    // The button labels are painted into the menu artwork, so the Button images
    // are invisible. Give them a soft hover highlight, and show Load Saved Game as
    // unavailable (saving is not implemented) instead of silently doing nothing.
    void Start()
    {
        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
        {
            var image = button.GetComponent<UnityEngine.UI.Image>();
            if (image == null) continue;
            image.color = Color.white;
            var colors = button.colors;
            colors.normalColor = new Color(1, 1, 1, 0);
            colors.highlightedColor = colors.selectedColor = new Color(1f, .92f, .6f, .22f);
            colors.pressedColor = new Color(.35f, .22f, .08f, .30f);
            colors.disabledColor = new Color(.08f, .05f, .03f, .55f);
            colors.colorMultiplier = 1; colors.fadeDuration = .08f;
            button.colors = colors;
            button.targetGraphic = image;
            button.transition = UnityEngine.UI.Selectable.Transition.ColorTint;

            if (button.name == "LoadGameButton" || button.name == "Load Saved Game")
            {
                button.interactable = false;
                var note = new GameObject("ComingSoon", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
                note.transform.SetParent(button.transform, false);
                var r = (RectTransform)note.transform;
                r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, .32f); r.offsetMin = r.offsetMax = Vector2.zero;
                var t = note.GetComponent<TMPro.TextMeshProUGUI>();
                t.text = "Not available yet"; t.fontSize = 22; t.fontStyle = TMPro.FontStyles.Italic;
                t.color = new Color(1f, .92f, .75f); t.alignment = TMPro.TextAlignmentOptions.Center; t.raycastTarget = false;
            }
        }
    }

    public void QuitGame() { Application.Quit(); }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
}
