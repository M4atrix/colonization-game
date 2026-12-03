using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] leaderSprites;

    [SerializeField]
    private Image leaderImage;

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TidyLayout();
    }

    // Legibility fixes: the leader art overflowed onto the title, nation names ran
    // into the leader portraits, "Choose Nation" was hidden behind the list and the
    // empty panels were plain light grey.
    void TidyLayout()
    {
        Color panel = new Color(.14f, .10f, .09f, .92f);
        foreach (string path in new[] { "Canvas/FramePanel/LeaderPanel", "Canvas/FramePanel/NationAttributesPanel",
                                        "Canvas/FramePanel/ChooseNationPanel/Scroll View" })
        {
            GameObject go = GameObject.Find(path);
            if (go != null && go.TryGetComponent(out Image img)) img.color = panel;
        }

        if (leaderImage != null)
        {
            RectTransform r = leaderImage.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(.5f, .5f);
            r.offsetMin = new Vector2(10, 10); r.offsetMax = new Vector2(-10, -10);
            leaderImage.preserveAspect = true;
        }

        GameObject choose = GameObject.Find("Canvas/FramePanel/ChooseNationPanel/ChooseText (TMP)");
        if (choose != null)
        {
            RectTransform r = (RectTransform)choose.transform;
            r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(.5f, 1);
            r.offsetMin = new Vector2(20, -80); r.offsetMax = new Vector2(-20, -14);
            choose.transform.SetAsLastSibling();
        }

        // Back had no click handler; return to the main menu.
        GameObject back = GameObject.Find("Canvas/DownPanel/BackButton");
        if (back != null && back.TryGetComponent(out Button backButton) && backButton.onClick.GetPersistentEventCount() == 0)
            backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));

        GameObject scrollbar =GameObject.Find("Canvas/FramePanel/ChooseNationPanel/Scroll View/Scrollbar Horizontal");
        if (scrollbar != null) scrollbar.SetActive(false);

        foreach (TMPro.TMP_Text t in FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None))
        {
            if (t.name != "NationText (TMP)") continue;
            RectTransform r = t.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = new Vector2(100, 8); r.offsetMax = new Vector2(-180, -8);
            t.enableAutoSizing = true; t.fontSizeMin = 22; t.fontSizeMax = 36;
            t.alignment = TMPro.TextAlignmentOptions.Center;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectEuropeNation(int i)
    {
        index = i;
        Settings.playerNationId = index;

        if (leaderSprites[index] != null)
            leaderImage.sprite = leaderSprites[index];
    }

    public void StartGame()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ShowKingsCommand()
    {
        blackPanel.SetActive(true);
        panels[0].SetActive(true);
    }

    public void ShowPrepareToLeave()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}
