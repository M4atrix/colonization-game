using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class WorkshopReport:MonoBehaviour
{
    TextMeshProUGUI label;
    void Awake(){foreach(var layout in GetComponents<LayoutGroup>())layout.enabled=false;foreach(Transform child in transform)child.gameObject.SetActive(false);}
    void Start(){var obj=new GameObject("Production summary",typeof(RectTransform),typeof(TextMeshProUGUI));obj.transform.SetParent(transform,false);var r=obj.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(18,18);r.offsetMax=new Vector2(-18,-18);label=obj.GetComponent<TextMeshProUGUI>();label.fontSize=22;label.color=new Color(1,.94f,.77f);label.raycastTarget=false;}
    void Update(){var town=GameManager.instance?.CurTown;if(label==null||town==null)return;var w=town.GetComponent<TownWorkshops>();label.text="TOWN WORKSHOPS\n"+(w==null?"":w.LastReport)+"\n\n3 goods per worker / turn. Matching experts: 6.\nEach output consumes one raw material.\nClick an occupied workshop to release its worker.";}
}
