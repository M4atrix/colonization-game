using UnityEditor;
using UnityEngine;
using System.IO;
[InitializeOnLoad] public static class PassengerMovementCheck {
 static LandUnit passenger; static Hex shore; static double deadline;
 static PassengerMovementCheck(){EditorApplication.update+=Check;}
 static void Require(bool ok,string message){if(!ok)throw new System.Exception(message);}
 static void Check(){
  if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
  if(!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode && File.Exists("Temp/passenger-start.request")){File.Delete("Temp/passenger-start.request");UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Map01.unity");EditorApplication.isPlaying=true;return;}
  if(!EditorApplication.isPlaying||EditorApplication.isPaused)return;
  if(passenger!=null){
   if(passenger.IsMoving){if(EditorApplication.timeSinceStartup>deadline){passenger=null;throw new System.Exception("Landing timed out");}return;}
   Require(passenger.CurHex==shore,"Passenger did not land on shore");
   Debug.Log("PASSENGER_CHECK_PASSED: stale position repaired, rejected move preserves boarding, passenger lands, Europe arrival detaches.");passenger=null;return;
  }
  if(!File.Exists("Temp/passenger-check.request")||GameManager.instance==null)return;
  File.Delete("Temp/passenger-check.request");
  var gm=GameManager.instance;NavalUnit ship=null;
  foreach(var u in gm.PlayerFaction.Units)if(u is NavalUnit n&&n.Passengers.Count>0){ship=n;break;}
  Require(ship!=null,"No test ship");var p=ship.Passengers[0];
  // Europe arrival must detach passengers before a return journey.
  p.ArriveAtEurope();ship.Passengers.Remove(p);
  Require(p.TransportShip==null&&p.CurHex==null&&p.transform.parent==p.Faction.UnitParent.transform,"Europe left stale ship links");
  p.BoardingShip(ship);
  Hex ocean=null;shore=null;
  foreach(var h in gm.AllHexes){if(h.HexType!=HexType.Ocean||h.X<3||h.X>GameManager.WIDTH-4)continue;
   foreach(var near in HexCalculator.GetHexAround(gm.AllHexes,h))if(near.HexType!=HexType.Ocean&&near.MoveCost<=p.MovePointMax&&near.UnitsInHex.Count==0){ocean=h;shore=near;break;}
   if(shore!=null)break;
  }
  Require(shore!=null,"No test coast");
  ship.CurHex.UnitsInHex.Remove(ship);ship.SetupPosition(ocean);ship.transform.position=ocean.Pos;ocean.UnitsInHex.Add(ship);
  gm.SelectPlayerUnit(p);
  Require(p.CurHex==ocean&&p.CurPos==ocean.Pos,"Selected passenger kept stale coordinates");
  p.MovePoint=0;p.PrepareMoveToHex(shore);
  Require(p.TransportShip==ship&&ship.Passengers.Contains(p)&&!p.IsMoving,"Rejected move detached passenger");
  p.MovePoint=p.MovePointMax;p.PrepareMoveToHex(shore);
  Require(p.IsMoving&&p.TransportShip==null&&!ship.Passengers.Contains(p),"Landing was rejected");
  passenger=p;deadline=EditorApplication.timeSinceStartup+15;
 }
}
