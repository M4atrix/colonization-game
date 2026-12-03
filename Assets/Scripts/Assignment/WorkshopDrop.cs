using UnityEngine;
using UnityEngine.EventSystems;

public class WorkshopDrop : MonoBehaviour, IDropHandler
{
    public int Index;
    public WorkshopBoard Board;
    public void OnDrop(PointerEventData data)
    {
        var drag = data.pointerDrag ? data.pointerDrag.GetComponent<UnitDrag>() : null;
        if (drag == null || drag.LandUnit == null || WorkshopRules.Inputs[Index] < 0) return;
        var works = Board.Workshops;
        var town = GameManager.instance.CurTown;
        if (works == null || town == null || works.Workers[Index] != null || drag.LandUnit.CurHex != town.CurHex) return;
        drag.QuitOldTerrainSlot();
        if (!works.Assign(Index, drag.LandUnit))
        {
            // The unit already left its field; don't leave it flagged as a field worker.
            drag.LandUnit.UnitStatus = UnitStatus.None;
            return;
        }
        drag.IconParent = transform;
        var rt = drag.GetComponent<RectTransform>();
        if (rt != null) { rt.SetParent(transform, false); rt.anchorMin = rt.anchorMax = new Vector2(.82f, .72f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(64, 64); }
        else drag.transform.position = transform.position;
        Board.Refresh();
    }
}
