using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

[InitializeOnLoad]
public static class DialogueLayoutCheck
{
    static DialogueLayoutCheck(){EditorApplication.update+=RunRequested;}
    static void RunRequested()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlaying||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists("Temp/dialogue-check.request"))return;
        File.Delete("Temp/dialogue-check.request");Run();
    }
    [MenuItem("Assignment/Check Dialogue Layouts and Hex Bounds")]
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Map01.unity");
        int count=0;
        foreach(var dialog in Object.FindObjectsByType<Dialog>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            dialog.ApplyPortraitLayout();
            var so=new SerializedObject(dialog);var portrait=so.FindProperty("charImage").objectReferenceValue as Image;
            if(portrait==null||dialog.NotiText==null)continue;
            var art=portrait.rectTransform;var text=dialog.NotiText.rectTransform;
            if(art.anchoredPosition.x+art.sizeDelta.x/2>text.anchoredPosition.x-text.sizeDelta.x/2)throw new System.Exception("Portrait overlaps text: "+dialog.name);
            count++;
        }
        Camera.main.backgroundColor=Color.black;
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
        var go=new GameObject("Hex bounds test");var center=go.AddComponent<Hex>();
        try
        {
            var grid=new Hex[1,1];grid[0,0]=center;
            if(HexCalculator.GetHexAround(grid,null).Count!=0||HexCalculator.GetHexAround(grid,center).Count!=0||HexCalculator.FindHexByDir(center,HexDirection.Right,null)!=null)throw new System.Exception("Hex boundary regression");
        }
        finally{Object.DestroyImmediate(go);}
        Debug.Log("DIALOGUE_HEX_CHECK_PASSED: "+count+" portrait layouts; absent hex and small-grid boundaries.");
    }
}
