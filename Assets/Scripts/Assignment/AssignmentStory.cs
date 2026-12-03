using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class AssignmentStory : MonoBehaviour
{
    static HashSet<string> seen=new HashSet<string>();
    static GameObject current;
    public static bool Showing=>current!=null; // lets the IMGUI map HUD stay out of the way
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset(){seen.Clear();}
    public static void ShowOnce(string name)
    {
        if(!seen.Add(name))return;
        var sprite=Resources.Load<Sprite>("AssignmentArt/Story/"+name);if(sprite==null)return;
        var root=new GameObject("Story event",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));current=root;
        var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=300;
        var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
        var image=new GameObject("Event artwork",typeof(RectTransform),typeof(Image),typeof(Button));image.transform.SetParent(root.transform,false);
        var rect=image.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
        image.GetComponent<Image>().sprite=sprite;image.GetComponent<Button>().onClick.AddListener(()=>Destroy(root));
    }
}
