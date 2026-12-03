using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class CargoDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    [SerializeField]
    private TMP_Text cargoText;

    [SerializeField]
    private NavalUnit ship;
    public NavalUnit Ship { get { return ship; } set { ship = value; } }

    [SerializeField]
    private int cargoListId;

    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("Begin Drag");
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;

        CargoDragDeductQuantity();
        //Debug.Log("CargoDrag - Begin Drag");
        uiMgr.ToggleStockDragRaycast(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("On Drag");
        transform.position = Mouse.current.position.value;
    }

    // Set by StockSlot when the goods were unloaded/sold. OnEndDrag runs AFTER OnDrop,
    // and used to add the quantity back to the ship - duplicating goods into the next
    // hold (or throwing an out-of-range exception when it was the last hold).
    private bool delivered;
    public void MarkDelivered() { delivered = true; }

    public void OnEndDrag(PointerEventData eventData)
    {
        uiMgr.ToggleStockDragRaycast(true);

        if (delivered)
            return;

        //Debug.Log("End Drag");
        if (iconParent != null)
        {
            transform.SetParent(iconParent);
            transform.position = iconParent.transform.position;
        }
        image.raycastTarget = true;

        //return
        if (ship != null && cargoListId >= 0 && cargoListId < ship.CargoList.Count)
            ship.CargoList[cargoListId].Quantity += cargo.Quantity;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateCargoText()
    {
        cargoText.text = cargo.Quantity.ToString();
    }

    public void CargoDragDeductQuantity()
    {
        ship.CargoList[cargoListId].Quantity = 0;
    }

    public void CargoDragInit(NavalUnit ship, Sprite sprite, int id)
    {
        this.ship = ship;
        image.sprite = sprite;

        Cargo c = ship.CargoList[id];
        cargo = new Cargo(c.ProductID, c.Quantity);
        cargoListId = id;

        UpdateCargoText();
    }

    public void RemoveCargoListFromShip()
    {
        ship.CargoList.RemoveAt(cargoListId);
    }
}
