using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    private Camera cam;

    private InputAction moveAction;
    private Vector2 moveValue;

    [SerializeField]
    private float moveSpeed;

    private InputAction zoomAction;
    private Vector2 zoomValue;

    [SerializeField]
    private float zoomSpeed;
    [SerializeField]
    private float zoomModifier;

    public static CameraController instance;

    void Awake()
    {
        instance = this;
        cam = Camera.main;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        zoomAction = InputSystem.actions.FindAction("Zoom");
    }

    // Update is called once per frame
    void Update()
    {
        MoveByKB();
        ZoomInOut();
        ClampToMap();
    }

    public void MoveByKB()
    {
        if (moveAction == null) return;
        moveValue = moveAction.ReadValue<Vector2>();
        Vector3 dir = new Vector3(moveValue.x, moveValue.y, 0f);

        // Pan faster when zoomed out so crossing the map does not take forever.
        float zoomFactor = cam != null ? cam.orthographicSize / 5f : 1f;
        transform.position += dir * moveSpeed * zoomFactor * Time.deltaTime;
    }

    // Keep the camera over the map (it could be scrolled off into the void).
    private void ClampToMap()
    {
        GameManager gm = GameManager.instance;
        if (gm == null || gm.AllHexes == null) return;
        Hex min = gm.AllHexes[0, 0];
        Hex max = gm.AllHexes[GameManager.WIDTH - 1, GameManager.HEIGHT - 1];
        if (min == null || max == null) return;

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, Mathf.Min(min.Pos.x, max.Pos.x), Mathf.Max(min.Pos.x, max.Pos.x));
        p.y = Mathf.Clamp(p.y, Mathf.Min(min.Pos.y, max.Pos.y), Mathf.Max(min.Pos.y, max.Pos.y));
        transform.position = p;
    }

    public void ZoomInOut()
    {
        if (zoomAction == null) return;
        zoomValue = zoomAction.ReadValue<Vector2>();
        zoomModifier = zoomValue.y * 0.05f;

        if (Keyboard.current.zKey.isPressed)
            zoomModifier = -0.005f;
        if (Keyboard.current.xKey.isPressed)
            zoomModifier = 0.005f;

        cam.orthographicSize += zoomModifier * zoomSpeed;
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, 4, 10);
    }

    public void MoveCamera(Vector3 pos)
    {
        transform.position = new Vector3(pos.x, pos.y, -10f);
    }
}
