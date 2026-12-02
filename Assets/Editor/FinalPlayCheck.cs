using UnityEngine;
using UnityEditor;
using System.IO;
using System.Reflection;

[InitializeOnLoad]
public static class FinalPlayCheck
{
    static FinalPlayCheck(){EditorApplication.update+=Check;}
    static void Check()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||File.Exists("Temp/apply-final-art.request"))return;
        if(File.Exists("Temp/preview.request")&&!EditorApplication.isPlaying){File.Delete("Temp/preview.request");FinalProjectSetup.Preview();}
        if(File.Exists("Temp/build.request")&&!EditorApplication.isPlaying){File.Delete("Temp/build.request");FinalProjectSetup.Build();}
        if(File.Exists("Temp/production-check.request")&&EditorApplication.isPlaying)
        {
            File.Delete("Temp/production-check.request");
            var town=GameManager.instance.CurTown;
            var drag=Object.FindAnyObjectByType<UnitDrag>();
            var board=Object.FindAnyObjectByType<WorkshopBoard>();
            var drop=board.transform.GetChild(1).GetComponent<WorkshopDrop>();
            foreach(var candidate in board.GetComponentsInChildren<WorkshopDrop>())if(candidate.Index==1)drop=candidate;
            var data=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){pointerDrag=drag.gameObject};
            drop.OnDrop(data);
            var works=town.GetComponent<TownWorkshops>();
            if(works.Workers[1]!=drag.LandUnit)throw new System.Exception("Drop handler did not assign worker");
            town.AccumulateToWarehouse();
            if(town.Warehouse[6]!=4||town.Warehouse[14]!=6)throw new System.Exception("Runtime workshop production failed");
            GameManager.instance.SetupCurrentTown(town);
            Debug.Log("RUNTIME_WORKSHOP_CHECK_PASSED: 10 ore -> 4 ore and 6 tools, through real drop handler and town turn accumulation.");
        }
        if(!File.Exists("Temp/town-check.request")||!EditorApplication.isPlaying||GameManager.instance==null)return;
        File.Delete("Temp/town-check.request");
        var gm=GameManager.instance;
        foreach(var hex in gm.AllHexes)
        {
            if(hex==null||hex.HasTown||hex.HexType==HexType.Ocean||hex.X<2||hex.Y<2)continue;
            gm.GenerateTown(gm.PlayerFaction,hex);
            var town=gm.CurTown;
            typeof(GameManager).GetMethod("GenerateLandUnit",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(gm,new object[]{gm.PlayerFaction,hex,11,true});
            var worker=gm.PlayerFaction.Units[gm.PlayerFaction.Units.Count-1];hex.UnitsInHex.Add(worker);worker.UnitStatus=UnitStatus.None;
            town.Warehouse[6]=10;
            gm.SetupCurrentTown(town);
            Debug.Log("TOWN_UI_CHECK_READY");break;
        }
    }
}
