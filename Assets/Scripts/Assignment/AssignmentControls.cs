using UnityEngine;
public class AssignmentControls:MonoBehaviour
{
    void OnGUI()
    {
        var gm=GameManager.instance;if(gm==null||UIManager.instance==null||UIManager.instance.TownPanel.activeSelf||UIManager.instance.InEurope)return;
        GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1920f,Screen.height/1080f,1));
        GUILayout.BeginArea(new Rect(12,12,230,210),GUI.skin.box);GUILayout.Label("Harbors & Horizons");GUILayout.Label("Year "+gm.Year);
        GUI.enabled=gm.PlayerTurn;
        if(GUILayout.Button("Next unit [Tab]"))gm.SelectNextPlayerUnit();
        if(GUILayout.Button("End turn [Backspace]"))gm.Endturn();
        if(GUILayout.Button("Europe"))gm.EuropePanel();
        if(gm.CurUnit is LandUnit land){if(GUILayout.Button("Clear forest [P]"))land.ClearingLand();if(GUILayout.Button("Build colony [B]"))land.BuildSettlement();}
        GUILayout.EndArea();GUI.enabled=true;
    }
}

