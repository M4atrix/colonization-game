using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class WorkshopBoard : MonoBehaviour
{
    public TownWorkshops Workshops;
    Town shown;
    TextMeshProUGUI[] labels=new TextMeshProUGUI[16];
    public static readonly string[] Files={"01_armory","02_blacksmiths_house","03_carpenters_shop","04_church","05_dock","06_fur_traders_house","07_printing_press","08_rum_distillers_house","09_schoolhouse","10_stable","11_tobacconists_house","12_town_hall","13_warehouse","14_weavers_house","15_stockade","16_custom_house"};
    void Start()
    {
        foreach(Transform child in transform)child.gameObject.SetActive(false);
        for(int i=0;i<16;i++)
        {
            var cell=new GameObject(WorkshopRules.Names[i],typeof(RectTransform),typeof(Image),typeof(WorkshopDrop));cell.transform.SetParent(transform,false);
            var rt=cell.GetComponent<RectTransform>();int c=i%4,r=i/4;
            rt.anchorMin=new Vector2(c*.25f,1-(r+1)*.25f);rt.anchorMax=new Vector2((c+1)*.25f,1-r*.25f);rt.offsetMin=new Vector2(5,5);rt.offsetMax=new Vector2(-5,-5);
            cell.GetComponent<Image>().color=new Color(.16f,.20f,.17f,.9f);
            var drop=cell.GetComponent<WorkshopDrop>();drop.Index=i;drop.Board=this;
            var pic=new GameObject("Building",typeof(RectTransform),typeof(Image));pic.transform.SetParent(cell.transform,false);
            var pr=pic.GetComponent<RectTransform>();pr.anchorMin=new Vector2(.12f,.32f);pr.anchorMax=new Vector2(.88f,.97f);pr.offsetMin=pr.offsetMax=Vector2.zero;
            var im=pic.GetComponent<Image>();im.sprite=Resources.Load<Sprite>("AssignmentArt/Buildings/"+Files[i]);im.preserveAspect=true;im.raycastTarget=false;
            var label=new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI));label.transform.SetParent(cell.transform,false);
            var lr=label.GetComponent<RectTransform>();lr.anchorMin=Vector2.zero;lr.anchorMax=new Vector2(1,.34f);lr.offsetMin=lr.offsetMax=Vector2.zero;
            labels[i]=label.GetComponent<TextMeshProUGUI>();labels[i].fontSize=15;labels[i].alignment=TextAlignmentOptions.Center;labels[i].color=new Color(1,.94f,.76f);labels[i].raycastTarget=false;
            if(WorkshopRules.Inputs[i]>=0){var b=cell.AddComponent<Button>();int slot=i;b.onClick.AddListener(()=>Release(slot));}
        }
        Refresh();
    }
    void Update(){if(GameManager.instance!=null && shown!=GameManager.instance.CurTown)Refresh();}
    void Release(int slot)
    {
        if(Workshops==null || Workshops.Workers[slot]==null)return;
        var worker=Workshops.Workers[slot];Workshops.Release(worker);worker.UnitStatus=UnitStatus.None;
        GameManager.instance.SetupCurrentTown(shown);Refresh();
    }
    public void Refresh()
    {
        shown=GameManager.instance==null?null:GameManager.instance.CurTown;
        Workshops=shown==null?null:shown.GetComponent<TownWorkshops>();
        for(int i=0;i<16;i++)if(labels[i]!=null)
        {
            string state=WorkshopRules.Inputs[i]<0?"":(Workshops!=null && Workshops.Workers[i]!=null?"Working • click to release":"Drop worker here");
            labels[i].text=WorkshopRules.Names[i]+"\n<size=12>"+state+"</size>";
        }
    }
}
