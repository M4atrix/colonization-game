using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class WorkshopReport : MonoBehaviour
{
    TextMeshProUGUI label;
    void Awake() { foreach (var layout in GetComponents<LayoutGroup>()) layout.enabled = false; foreach (Transform child in transform) child.gameObject.SetActive(false); }
    void Start()
    {
        var obj = new GameObject("Production summary", typeof(RectTransform), typeof(TextMeshProUGUI)); obj.transform.SetParent(transform, false);
        var r = obj.GetComponent<RectTransform>(); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(18, 18); r.offsetMax = new Vector2(-18, -18);
        label = obj.GetComponent<TextMeshProUGUI>(); label.fontSize = 22; label.enableAutoSizing = true; label.fontSizeMin = 12; label.fontSizeMax = 22;
        label.color = new Color(1, .94f, .77f); label.raycastTarget = false;
    }
    void Update()
    {
        var town = GameManager.instance?.CurTown; if (label == null || town == null) return;
        var w = town.GetComponent<TownWorkshops>();
        int food = town.Warehouse[0], need = GameManager.FOOD_FOR_NEW_COLONIST, foodPerTurn = town.TotalYieldThisTurn[0];
        string growth = foodPerTurn > 0
            ? $"Food {food}/{need} (+{foodPerTurn}/turn): new colonist in {Mathf.Max(0, Mathf.CeilToInt((need - food) / (float)foodPerTurn))} turn(s)."
            : $"Food {food}/{need}: put a farmer or fisherman to work to grow.";
        label.text = "<b><color=#dbb35c>TOWN WORKSHOPS</color></b>\n" + (w == null ? "" : w.LastReport) +
            "\n\n<b><color=#dbb35c>GROWTH</color></b>\n" + growth +
            "\n\n<size=85%>3 goods per worker / turn, matching experts make 6. Each output consumes one raw material. " +
            "Click an occupied workshop (or drag the worker out) to release them. Pioneers in a colony restock tools from the warehouse.</size>";
    }
}
