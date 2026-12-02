using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class WorkshopDrop : MonoBehaviour, IDropHandler
{
    public int Index;
    public WorkshopBoard Board;
    public void OnDrop(PointerEventData data)
    {
        var drag=data.pointerDrag ? data.pointerDrag.GetComponent<UnitDrag>() : null;
        if(drag==null || WorkshopRules.Inputs[Index]<0) return;
        var works=Board.Workshops;
        if(works==null || works.Workers[Index]!=null || drag.LandUnit.CurHex!=GameManager.instance.CurTown.CurHex) return;
        drag.QuitOldTerrainSlot();
        if(!works.Assign(Index,drag.LandUnit))return;
        drag.IconParent=transform;drag.transform.position=transform.position;
        Board.Refresh();
    }
}
