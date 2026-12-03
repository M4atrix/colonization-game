using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public static class FinalProjectSetup
{
    [MenuItem("Assignment/Preview Main Menu")]
    public static void Preview(){EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");EditorApplication.isPlaying=true;}
    const string Art="Assets/Resources/AssignmentArt/";
    static Color Ink=new Color(.15f,.19f,.17f,.95f),Cream=new Color(1,.94f,.77f);
    static Sprite Sprite(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>(Art+name+".png");
    static GameObject Find(string name)=>UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(t=>t.name==name)?.gameObject;
    static void Rect(GameObject o,float x,float y,float w,float h){var r=o.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);r.localScale=Vector3.one;}
    static void Full(GameObject o){var r=o.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;r.localScale=Vector3.one;}
    static Image Image(GameObject o,Sprite sprite){var image=o.GetComponent<Image>()??o.AddComponent<Image>();image.sprite=sprite;image.color=Color.white;return image;}
    static void Event(string obj,string art)
    {
        var o=Find(obj);if(o==null)return;Image(o,Sprite("Story/"+art));Full(o);
        foreach(var t in o.GetComponentsInChildren<TMP_Text>(true))t.gameObject.SetActive(false);
        foreach(var im in o.GetComponentsInChildren<Image>(true))if(im.gameObject!=o&&im.GetComponent<Button>()==null)im.enabled=false;
        foreach(var b in o.GetComponentsInChildren<Button>(true)){Rect(b.gameObject,770,-440,320,115);b.GetComponent<Image>().color=Color.clear;}
    }
    [MenuItem("Assignment/Apply Final Artwork and Check Production")]
    public static void Apply()
    {
        foreach(var file in Directory.GetFiles("Assets","*.png",SearchOption.AllDirectories))
        {
            if(!file.Replace('\\','/').Contains("AssignmentArt"))continue;
            var ti=(TextureImporter)AssetImporter.GetAtPath(file.Replace('\\','/'));if(ti==null)continue;
            ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.alphaIsTransparency=true;ti.mipmapEnabled=false;ti.maxTextureSize=2048;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.SaveAndReimport();
        }
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        var canvas=UnityEngine.Object.FindFirstObjectByType<Canvas>();var menu=UnityEngine.Object.FindFirstObjectByType<MainMenu>();
        var old=Find("Assignment Main Menu");if(old!=null)UnityEngine.Object.DestroyImmediate(old);
        foreach(Transform child in canvas.transform)child.gameObject.SetActive(false);
        var bg=new GameObject("Assignment Main Menu",typeof(RectTransform),typeof(Image));bg.transform.SetParent(canvas.transform,false);Image(bg,Sprite("Story/01_main_menu"));Full(bg);
        var start=MakeButton(bg.transform,"Start New Game",-598,8,510,100,true);UnityEventTools.AddPersistentListener(start.onClick,menu.LoadNextScene);
        var load=MakeButton(bg.transform,"Load Saved Game",-598,-156,510,100,false);load.interactable=false;
        var quit=MakeButton(bg.transform,"Exit Game",-598,-320,510,100,true);UnityEventTools.AddPersistentListener(quit.onClick,menu.QuitGame);
        // Cover the painted menu labels with readable live labels; leave scenic art intact.
        Rect(start.gameObject,-638,-23,510,125);Rect(load.gameObject,-638,-190,510,125);Rect(quit.gameObject,-638,-355,510,125);
        foreach(var button in new[]{start,load,quit}){button.GetComponentInChildren<TMP_Text>().enabled=false;button.GetComponent<Image>().color=button==load?new Color(0,0,0,.25f):Color.clear;}
        foreach(var sc in UnityEngine.Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include,FindObjectsSortMode.None)){sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;}
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();

        EditorSceneManager.OpenScene("Assets/Scenes/SelectNation.unity");
        var background=Find("Background");if(background!=null)Image(background,Sprite("EuropeBackground"));
        Event("KingsCommandPanel","02_royal_orders");Event("PrepareToLeavePanel","03_departure");Event("LeftThePortPanel","03_departure");
        foreach(var text in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(text.gameObject.activeInHierarchy)text.color=Cream;
        foreach(var sc in UnityEngine.Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include,FindObjectsSortMode.None)){sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;}
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();

        EditorSceneManager.OpenScene("Assets/Scenes/Map01.unity");
        var town=Find("TownPanel");Image(town,Sprite("TownBackground"));
        var europe=Find("EuropePanel");Image(europe,Sprite("EuropeBackground"));
        foreach(var panel in new[]{town,europe})foreach(var im in panel.GetComponentsInChildren<Image>(true))
        {
            if(im.gameObject==panel)continue;
            if(im.name.EndsWith("Panel") && !im.name.Contains("Block")){im.sprite=null;im.color=Ink;}
        }
        foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))t.color=Cream;
        var building=Find("BuildingPanel");if(building.GetComponent<WorkshopBoard>()==null)building.AddComponent<WorkshopBoard>();
        var special=Find("SpecialPanel");if(special.GetComponent<WorkshopReport>()==null)special.AddComponent<WorkshopReport>();
        string[] dialogs={"ScoutDialog","NavalDialog","KingDialog","ColonyDialog","ArmyDialog","ReligiousDialog","TradeDialog"};
        string[] portraits={"03_exploration","04_naval","05_king","06_colony_news","07_military","08_religion","09_trade"};
        for(int i=0;i<dialogs.Length;i++)
        {
            var obj=Find(dialogs[i]);if(obj==null)continue;
            var so=new SerializedObject(obj.GetComponent<Dialog>());var prop=so.FindProperty("charImage");var character=prop.objectReferenceValue as Image;
            if(character==null){var portrait=new GameObject("Assignment character",typeof(RectTransform),typeof(Image));portrait.transform.SetParent(obj.transform,false);Rect(portrait,-420,0,320,500);character=portrait.GetComponent<Image>();character.raycastTarget=false;prop.objectReferenceValue=character;so.ApplyModifiedPropertiesWithoutUndo();}
            if(character!=null){character.sprite=Sprite("Portraits/"+portraits[i]);character.preserveAspect=true;character.color=Color.white;}
            foreach(var im in obj.GetComponentsInChildren<Image>(true))if(im!=character && (im.name.EndsWith("Panel")||im.gameObject==obj)){im.sprite=null;im.color=Ink;}
        }
        foreach(var dialog in UnityEngine.Object.FindObjectsByType<Dialog>(FindObjectsInactive.Include,FindObjectsSortMode.None))dialog.ApplyPortraitLayout();
        Camera.main.backgroundColor=Color.black;
        Event("NewLandPanel","04_discovery");Event("LandFirstTimePanel","05_first_landing");
        var manager=UnityEngine.Object.FindFirstObjectByType<GameManager>();if(manager.GetComponent<AssignmentControls>()==null)manager.gameObject.AddComponent<AssignmentControls>();
        var managerData=new SerializedObject(manager);managerData.FindProperty("townPrefab").objectReferenceValue=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Town/Town.prefab");managerData.ApplyModifiedPropertiesWithoutUndo();
        foreach(var sc in UnityEngine.Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include,FindObjectsSortMode.None)){sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1920,1080);sc.matchWidthOrHeight=.5f;}
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity",true),new EditorBuildSettingsScene("Assets/Scenes/SelectNation.unity",true),new EditorBuildSettingsScene("Assets/Scenes/Map01.unity",true)};
        PlayerSettings.productName="Project Colonization";PlayerSettings.companyName="College Project";
        PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        ValidateProduction();AssetDatabase.SaveAssets();Debug.Log("FINAL_SETUP_SUCCESS");
    }
    static Button MakeButton(Transform parent,string title,float x,float y,float w,float h,bool enabled)
    {
        var obj=new GameObject(title,typeof(RectTransform),typeof(Image),typeof(Button));obj.transform.SetParent(parent,false);Rect(obj,x,y,w,h);obj.GetComponent<Image>().color=Ink;
        var t=new GameObject("Label",typeof(RectTransform),typeof(TextMeshProUGUI));t.transform.SetParent(obj.transform,false);Full(t);var text=t.GetComponent<TextMeshProUGUI>();text.text=title;text.fontSize=34;text.alignment=TextAlignmentOptions.Center;text.color=enabled?Cream:Color.gray;text.raycastTarget=false;
        return obj.GetComponent<Button>();
    }
    public static void ValidateProduction()
    {
        var go=new GameObject("Production test");var town=go.AddComponent<Town>();var ws=go.AddComponent<TownWorkshops>();
        var wo=new GameObject("Worker");var worker=wo.AddComponent<LandUnit>();worker.UnitStatus=UnitStatus.WorkInTown;worker.LandUnitType=LandUnitType.Blacksmiths;
        town.Warehouse[6]=5;ws.Workers[1]=worker;ws.Produce();
        if(town.Warehouse[6]!=0 || town.Warehouse[14]!=5)throw new Exception("Workshop input cap/expert test failed");
        ws.Produce();if(town.Warehouse[14]!=5)throw new Exception("Workshop empty stock test failed");
        worker.LandUnitType=LandUnitType.FreeColonists;town.Warehouse[6]=20;ws.Produce();if(town.Warehouse[14]!=8)throw new Exception("Normal worker rate test failed");
        ws.Release(worker);ws.Produce();if(town.Warehouse[14]!=8)throw new Exception("Unassigned worker produced goods");
        worker.LandUnitType=LandUnitType.Carpenters;ws.Workers[2]=worker;town.Warehouse[5]=4;ws.Produce();if(ws.Hammers!=4 || town.Warehouse[5]!=0)throw new Exception("Hammer production failed");
        UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(wo);Debug.Log("PRODUCTION_CHECKS_PASSED");
    }
    [MenuItem("Assignment/Build Windows Game")]
    public static void Build()
    {
        var result=BuildPipeline.BuildPlayer(EditorBuildSettings.scenes,"../../builds/ProjectColonization/ProjectColonization.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new Exception("Build failed");Debug.Log("FINAL_BUILD_SUCCESS");
    }
}
