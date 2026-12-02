using UnityEditor;
using UnityEngine;
using System.IO;

[InitializeOnLoad]
public static class FinalSetupBootstrap
{
    static FinalSetupBootstrap(){EditorApplication.update+=Run;}
    static void Run()
    {
        const string request="Temp/apply-final-art.request";
        if(!File.Exists(request) || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)return;
        File.Delete(request);
        try{FinalProjectSetup.Apply();}
        catch(System.Exception e){Debug.LogException(e);}
    }
}
