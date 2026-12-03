using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private NavalUnit ship;

    [SerializeField]
    private int holdId;

    [SerializeField]
    private CargoDrag cargoDrag;
    public CargoDrag CargoDrag { get { return cargoDrag; } set { cargoDrag = value; } }

    [SerializeField]
    private UIManager uiMgr;

    [SerializeField]
    private GameManager gameMgr;

    [SerializeField]
    private EuropeManager EUMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
        gameMgr = GameManager.instance;
        EUMgr = EuropeManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SlotInit(NavalUnit ship, int holdId)
    {
        this.ship = ship;
        this.holdId = holdId;
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log($"Drop on Slot:{holdId}");
        if (ship == null)
            return;

        GameObject obj = eventData.pointerDrag;
        StockDrag stockDrag = obj == null ? null : obj.GetComponent<StockDrag>();

        if (stockDrag == null || stockDrag.Cargo == null || stockDrag.Cargo.Quantity <= 0)
            return; // dragging an empty warehouse slot used to waste a whole hold

        Cargo offer = stockDrag.Cargo;
        int productId = offer.ProductID;
        int price = 0;

        if (uiMgr.InEurope)
        {
            // Only buy what the player can actually pay for (money could go negative).
            price = EUMgr.EuropeStocks[productId].AskPrice;
            if (price > 0)
            {
                int affordable = gameMgr.PlayerFaction.Money / price;
                if (affordable <= 0)
                {
                    DialogManager.instance.ShowTradeMessage("You cannot afford any <color=yellow>" +
                        gameMgr.ProductData[productId].productName + "</color>.");
                    return;
                }
                if (affordable < offer.Quantity)
                {
                    // Return the part we cannot pay for to the market right away.
                    Cargo partial = new Cargo(productId, affordable);
                    int notLoaded = ship.AddCargo(holdId, partial);
                    int bought = affordable - notLoaded;
                    offer.Quantity -= bought;
                    PayAndRefresh(productId, bought, price);
                    return;
                }
            }
        }

        int cargoLeft = ship.AddCargo(holdId, offer);
        int loaded = offer.Quantity - cargoLeft;

        if (uiMgr.InEurope)
            PayAndRefresh(productId, loaded, price);
        else
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlots);

        // Whatever did not fit is returned to the warehouse/market by StockDrag.OnEndDrag.
        offer.Quantity = cargoLeft;
    }

    private void PayAndRefresh(int productId, int bought, int price)
    {
        uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlotsEurope);
        // Pay only for the goods that were actually loaded (used to charge the full drag).
        gameMgr.PlayerFaction.Money -= bought * price;
        uiMgr.UpdateMoneyEuropeText();
        EUMgr.RecordPurchase(productId, bought);
        // Market price is recalculated in StockDrag.OnEndDrag once unsold goods are returned.
    }
}
