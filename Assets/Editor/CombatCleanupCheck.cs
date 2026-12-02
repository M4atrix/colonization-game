using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Reflection;
using System.IO;

[InitializeOnLoad]
public static class CombatCleanupCheck
{
    static CombatCleanupCheck(){EditorApplication.update+=RunRequested;}
    static void RunRequested()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists("Temp/combat-check.request"))return;
        File.Delete("Temp/combat-check.request");Run();
    }
    [MenuItem("Assignment/Check Combat Cleanup")]
    public static void Run()
    {
        var managerObject=new GameObject("Cleanup test manager");
        var a=new GameObject("Destroyed casualty");var b=new GameObject("Reserved fighter");
        try
        {
            var manager=managerObject.AddComponent<GameManager>();
            var casualty=a.AddComponent<LandUnit>();var fighter=b.AddComponent<LandUnit>();
            Object.DestroyImmediate(a);
            manager.SetupDeadUnit(casualty);manager.SetupDeadUnit(casualty);manager.SetupDeadUnit(null);
            manager.StartCombat(casualty,fighter);manager.StartCombat(fighter,fighter);
            var reserved=(HashSet<Unit>)typeof(GameManager).GetField("combatants",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(manager);
            reserved.Add(fighter);
            a=new GameObject("Other fighter");var other=a.AddComponent<LandUnit>();
            manager.StartCombat(fighter,other);
            if(reserved.Count!=1)throw new System.Exception("Overlapping combat was accepted");
            Debug.Log("COMBAT_CLEANUP_CHECK_PASSED: repeated destroyed-unit cleanup and overlapping combat rejected.");
        }
        finally{Object.DestroyImmediate(managerObject);if(a!=null)Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
    }
}
