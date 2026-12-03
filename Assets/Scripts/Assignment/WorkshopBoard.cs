using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WorkshopBoard : MonoBehaviour
{
    public TownWorkshops Workshops;
    Town shown;
    readonly TextMeshProUGUI[] labels = new TextMeshProUGUI[16];
    readonly Image[] backgrounds = new Image[16];
    readonly Transform[] cells = new Transform[16];
    bool built;
    float refreshTimer;

    static readonly Color IdleColor = new Color(.16f, .20f, .17f, .9f);
    static readonly Color WorkingColor = new Color(.22f, .34f, .20f, .95f);
    static readonly Color DecorColor = new Color(.13f, .15f, .14f, .85f);

    public static readonly string[] Files = {"01_armory","02_blacksmiths_house","03_carpenters_shop","04_church","05_dock","06_fur_traders_house","07_printing_press","08_rum_distillers_house","09_schoolhouse","10_stable","11_tobacconists_house","12_town_hall","13_warehouse","14_weavers_house","15_stockade","16_custom_house"};

    void Start()
    {
        EnsureBuilt();
        Refresh();
    }

    public Transform GetCell(int i)
    {
        return i >= 0 && i < cells.Length ? cells[i] : null;
    }

    // Builds the 4x4 grid on demand (Start runs too late when the colony screen is
    // opened for the first time and workers need to be placed immediately).
    public void EnsureBuilt()
    {
        if (built) return;
        built = true;

        foreach (Transform child in transform) child.gameObject.SetActive(false);
        for (int i = 0; i < 16; i++)
        {
            var cell = new GameObject(WorkshopRules.Names[i], typeof(RectTransform), typeof(Image), typeof(WorkshopDrop));
            cell.transform.SetParent(transform, false);
            cells[i] = cell.transform;
            var rt = cell.GetComponent<RectTransform>(); int c = i % 4, r = i / 4;
            rt.anchorMin = new Vector2(c * .25f, 1 - (r + 1) * .25f); rt.anchorMax = new Vector2((c + 1) * .25f, 1 - r * .25f);
            rt.offsetMin = new Vector2(5, 5); rt.offsetMax = new Vector2(-5, -5);
            backgrounds[i] = cell.GetComponent<Image>();
            backgrounds[i].color = WorkshopRules.Inputs[i] >= 0 ? IdleColor : DecorColor;
            var outline = cell.AddComponent<Outline>();
            outline.effectColor = new Color(1, .85f, .5f, .35f); outline.effectDistance = new Vector2(1.5f, -1.5f);

            var drop = cell.GetComponent<WorkshopDrop>(); drop.Index = i; drop.Board = this;

            var pic = new GameObject("Building", typeof(RectTransform), typeof(Image)); pic.transform.SetParent(cell.transform, false);
            var pr = pic.GetComponent<RectTransform>(); pr.anchorMin = new Vector2(.08f, .40f); pr.anchorMax = new Vector2(.92f, .97f); pr.offsetMin = pr.offsetMax = Vector2.zero;
            var im = pic.GetComponent<Image>(); im.sprite = Resources.Load<Sprite>("AssignmentArt/Buildings/" + Files[i]); im.preserveAspect = true; im.raycastTarget = false;

            var label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)); label.transform.SetParent(cell.transform, false);
            var lr = label.GetComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = new Vector2(1, .40f); lr.offsetMin = new Vector2(3, 2); lr.offsetMax = new Vector2(-3, 0);
            labels[i] = label.GetComponent<TextMeshProUGUI>();
            labels[i].fontSize = 17; labels[i].enableAutoSizing = true; labels[i].fontSizeMin = 13; labels[i].fontSizeMax = 18;
            labels[i].alignment = TextAlignmentOptions.Center; labels[i].color = new Color(1, .94f, .76f); labels[i].raycastTarget = false;

            if (WorkshopRules.Inputs[i] >= 0) { var b = cell.AddComponent<Button>(); int slot = i; b.onClick.AddListener(() => Release(slot)); }
        }
    }

    void Update()
    {
        if (GameManager.instance == null) return;
        refreshTimer -= Time.unscaledDeltaTime;
        if (shown != GameManager.instance.CurTown || refreshTimer <= 0f) Refresh();
    }

    void Release(int slot)
    {
        if (Workshops == null || Workshops.Workers[slot] == null) return;
        var worker = Workshops.Workers[slot]; Workshops.Release(worker); worker.UnitStatus = UnitStatus.None;
        GameManager.instance.SetupCurrentTown(shown); Refresh();
    }

    static string ProductName(int id)
    {
        if (id == 16) return "Hammers";
        var data = GameManager.instance == null ? null : GameManager.instance.ProductData;
        return data != null && id >= 0 && id < data.Length && data[id] != null ? data[id].productName : "?";
    }

    public void Refresh()
    {
        refreshTimer = .25f;
        shown = GameManager.instance == null ? null : GameManager.instance.CurTown;
        Workshops = shown == null ? null : shown.GetComponent<TownWorkshops>();
        for (int i = 0; i < 16; i++) if (labels[i] != null)
        {
            bool producer = WorkshopRules.Inputs[i] >= 0;
            bool working = producer && Workshops != null && Workshops.Workers[i] != null;
            string state = "";
            if (producer)
            {
                string recipe = ProductName(WorkshopRules.Inputs[i]) + " > " + ProductName(WorkshopRules.Outputs[i]);
                if (working)
                {
                    var w = Workshops.Workers[i];
                    int rate = w.LandUnitType == WorkshopRules.Experts[i] ? 6 : 3;
                    int stock = shown.Warehouse[WorkshopRules.Inputs[i]];
                    state = $"<color=#9fe07a>{recipe}: {Mathf.Min(rate, stock)}/turn</color>";
                }
                else
                    state = recipe + " <color=#e6d6a8>(drop a worker)</color>";
            }
            labels[i].text = "<b>" + WorkshopRules.Names[i] + "</b>\n<size=85%>" + state + "</size>";
            if (backgrounds[i] != null) backgrounds[i].color = producer ? (working ? WorkingColor : IdleColor) : DecorColor;
        }
    }
}
