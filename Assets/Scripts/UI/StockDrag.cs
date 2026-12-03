using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class StockDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private StockSlot stockSlot;

    [SerializeField]
    private Image image;
    public Image Image { get { return image; } set { image = value; } }

    [SerializeField]
    private Cargo cargo;
    public Cargo Cargo { get { return cargo; } set { cargo = value; } }

    [SerializeField]
    private Transform iconParent;
    public Transform IconParent { get { return iconParent; } set { iconParent = value; } }

    private bool dragging;

    public void StockDragInit(StockSlot slot)
    {
        stockSlot = slot;
        image.sprite = stockSlot.Image.sprite;
    }

    public void StockDragSetQuantity()
    {
        int qnty = Mathf.Clamp(stockSlot.Quantity, 0, 100);

        stockSlot.UpdateQuantityStock(-qnty);

        cargo = new Cargo(stockSlot.ProductId, qnty);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("Begin Drag");
        iconParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
        dragging = true;

        StockDragSetQuantity();
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("On Drag");
        transform.position = Mouse.current.position.value;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging)
            return;
        dragging = false;

        //Debug.Log("End Drag");
        transform.SetParent(iconParent);
        image.raycastTarget = true;
        transform.position = stockSlot.Image.transform.position;

        // Return whatever was not loaded onto a ship.
        if (cargo != null && cargo.Quantity > 0)
            stockSlot.UpdateQuantityStock(cargo.Quantity);

        if (UIManager.instance.InEurope && EuropeManager.instance != null)
        {
            EuropeManager.instance.UpdateEuropePrice(stockSlot.ProductId);
            UIManager.instance.RefreshEuropeStockTexts();
        }
        else
        {
            stockSlot.UpdateStockText();
        }
    }
}
