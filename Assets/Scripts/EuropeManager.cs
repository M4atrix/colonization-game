using UnityEngine;
using System.Collections.Generic;

public class EuropeManager : MonoBehaviour
{
    private const int EUROPE_DISTANCE = 3;

    [SerializeField] //Ships To Europe
    private List<ShipInTransit> shipsToEurope = new List<ShipInTransit>();
    public List<ShipInTransit> ShipsToEurope { get { return shipsToEurope; } set { shipsToEurope = value; } }

    [SerializeField] //Ships From Europe
    private List<ShipInTransit> shipsFromEurope = new List<ShipInTransit>();
    public List<ShipInTransit> ShipsFromEurope { get { return shipsFromEurope; } set { shipsFromEurope = value; } }

    [SerializeField]
    private List<NavalUnit> shipsInEurope = new List<NavalUnit>();
    public List<NavalUnit> ShipsInEurope { get { return shipsInEurope; } set { shipsInEurope = value; } }

    [SerializeField]
    private EUStock[] europeStocks = new EUStock[16];
    public EUStock[] EuropeStocks { get { return europeStocks; } set { europeStocks = value; } }

    [SerializeField]
    private NavalUnit curShip;
    public NavalUnit CurShip { get { return curShip; } set { curShip = value; } }

    [SerializeField]
    private List<LandUnit> landUnitsInEurope; //people waiting at the port
    public List<LandUnit> LandUnitsInEurope { get { return landUnitsInEurope; } set { landUnitsInEurope = value; } }

    private int normalStock = 500;

    public static EuropeManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitStartPrice();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void InitStartPrice()
    {
        GameManager gameMgr = GameManager.instance;

        for (int i = 0; i < europeStocks.Length; i++)
        {
            europeStocks[i] =
                new EUStock(i,
                gameMgr.ProductData[i].startBid, gameMgr.ProductData[i].startAsk,
                normalStock);
        }
    }

    public void QuestionGoToEurope(NavalUnit ship)
    {
        curShip = ship;
        DialogManager.instance.GoToEuropeQuestion();
    }

    public void AllowToGoToEurope()
    {
        ShipInTransit shipInTransit = new ShipInTransit(curShip, EUROPE_DISTANCE);
        shipsToEurope.Add(shipInTransit);

        if (curShip == null || curShip.CurHex == null) return;

        GameManager.instance.LeaveSeenFogAroundUnit(curShip);
        curShip.CurHex.UnitsInHex.Remove(curShip);

        // Passengers sail with the ship: they used to stay behind as invisible "ghost"
        // units in the ocean hex (could be attacked / block the hex) for the whole voyage.
        foreach (LandUnit passenger in curShip.Passengers)
        {
            if (passenger == null) continue;
            if (passenger.CurHex != null) passenger.CurHex.UnitsInHex.Remove(passenger);
            passenger.CurHex = null;
        }

        curShip.CurHex = null;
        curShip.gameObject.SetActive(false);

        if (GameManager.instance.CurUnit == curShip)
            GameManager.instance.SelectNextPlayerUnit();
    }

    public void UpdateShipInTransitTurn()
    {
        //To Europe
        List<ShipInTransit> shipsReachEurope = new List<ShipInTransit>();

        foreach (ShipInTransit shipInTransit in shipsToEurope)
        {
            if (shipInTransit.TurnLeft == 1)
            {
                shipsInEurope.Add(shipInTransit.Ship);
                shipsReachEurope.Add(shipInTransit);

                //Passenger arrives Europe
                foreach (LandUnit passenger in shipInTransit.Ship.Passengers)
                {
                    passenger.ArriveAtEurope();
                    landUnitsInEurope.Add(passenger);
                }
                shipInTransit.Ship.Passengers.Clear();
            }
            else
            {
                shipInTransit.TurnLeft--;
                if (shipInTransit.TurnLeft < 1)
                    shipInTransit.TurnLeft = 1;
            }
        }
        //Remove from Transit
        foreach (ShipInTransit shipReachEU in shipsReachEurope)
        {
            if (shipsToEurope.Contains(shipReachEU))
                shipsToEurope.Remove(shipReachEU);
        }
        shipsReachEurope.Clear();

        //--------------

        //From Europe
        List<ShipInTransit> shipsReachNewWorld = new List<ShipInTransit>();

        foreach (ShipInTransit shipInTransit in shipsFromEurope)
        {
            if (shipInTransit.TurnLeft == 1)
            {
                NavalUnit ship = shipInTransit.Ship;

                //Show up in Map01
                GameManager.instance.CheckToGenerateShipFromEurope(ship);
                shipsReachNewWorld.Add(shipInTransit);
            }
            else
            {
                shipInTransit.TurnLeft--;
                if (shipInTransit.TurnLeft < 1)
                    shipInTransit.TurnLeft = 1;
            }
        }
        //Remove from Transit
        foreach (ShipInTransit shipReachNW in shipsReachNewWorld)
        {
            if (shipsFromEurope.Contains(shipReachNW))
                shipsFromEurope.Remove(shipReachNW);
        }
        shipsReachEurope.Clear();
    }

    // Returns true when the price moved.
    public bool UpdateEuropePrice(int i, bool notify = true)
    {
        int diffStock = europeStocks[i].Quantity - normalStock;
        //Debug.Log($"Diff Stock-{i} = {diffStock}");

        int diffPrice = diffStock / -100;
        //Debug.Log($"Diff Price-{i} = {diffPrice}");

        bool changed = europeStocks[i].UpdatePrice(diffPrice);

        // Only report real changes (the old code popped a dialog on almost every trade/turn).
        if (changed && notify)
            DialogManager.instance.PriceChangeNotification(i, europeStocks[i].BidPrice);
        return changed;
    }

    // ---- King's request: sell raw Sugar, Tobacco and Cotton (the opening quest) ----
    public static readonly int[] QuestProducts = { 1, 2, 3 };
    public const int QUEST_AMOUNT = 100;
    public const int QUEST_REWARD = 3000;
    private readonly int[] soldTotals = new int[16];
    public int[] SoldTotals { get { return soldTotals; } }
    public bool KingQuestDone { get; private set; }
    public int TotalTradeIncome { get; private set; }

    public void RecordSale(int productId, int quantity, int income)
    {
        if (productId < 0 || productId >= soldTotals.Length) return;
        soldTotals[productId] += quantity;
        TotalTradeIncome += income;
        CheckKingQuest();
    }

    public void RecordPurchase(int productId, int quantity)
    {
        // Hook for statistics; buying never counts towards the King's request.
    }

    public int QuestProgress(int productId)
    {
        return Mathf.Min(QUEST_AMOUNT, soldTotals[productId]);
    }

    private void CheckKingQuest()
    {
        if (KingQuestDone) return;
        foreach (int id in QuestProducts)
            if (soldTotals[id] < QUEST_AMOUNT) return;

        KingQuestDone = true;
        GameManager.instance.PlayerFaction.Money += QUEST_REWARD;
        UIManager.instance.UpdateMoneyEuropeText();
        DialogManager.instance.ShowKingMessage(
            $"His Majesty is delighted with the shipments of <color=yellow>Sugar</color>, " +
            $"<color=yellow>Tobacco</color> and <color=yellow>Cotton</color>. " +
            $"The Crown grants your colonies a reward of <color=yellow>{QUEST_REWARD} gold</color>!");
    }

    public void AllowToGoToNewWorld(NavalUnit ship)
    {
        ShipInTransit shipInTransit = new ShipInTransit(ship, EUROPE_DISTANCE);

        if (!shipsFromEurope.Contains(shipInTransit))
            shipsFromEurope.Add(shipInTransit);

        shipsInEurope.Remove(ship);

        UIManager.instance.UpdateIconsFromEuropeToNewWorld();
    }

    public void CheckIfPassengerInEuropeReadyToBoardShip(NavalUnit ship)
    {
        List<LandUnit> unitsToRemove = new List<LandUnit>();

        foreach (LandUnit landUnit in landUnitsInEurope)
        {
            if (landUnit.UnitType == UnitType.Land && landUnit.UnitStatus == UnitStatus.ToBoard)
            {
                if ((ship.Passengers.Count + ship.CargoList.Count) < ship.CargoHoldNum)
                {
                    landUnit.BoardingShip(ship);
                    landUnit.gameObject.SetActive(false);
                    unitsToRemove.Add(landUnit);
                }
            }
        }

        foreach (LandUnit unit in unitsToRemove)
            landUnitsInEurope.Remove(unit);
    }

    // Each turn the European market drifts back towards its normal stock level, so
    // selling a lot depresses a price only temporarily (it used to drain forever).
    public void ConsumeEUStock()
    {
        List<string> changes = new List<string>();
        for (int i = 0; i < europeStocks.Length; i++)
        {
            int q = europeStocks[i].Quantity;
            int step = Random.Range(5, 26);
            if (q > normalStock) europeStocks[i].UpdateQuantity(-Mathf.Min(step, q - normalStock));
            else if (q < normalStock) europeStocks[i].UpdateQuantity(Mathf.Min(step, normalStock - q));

            if (UpdateEuropePrice(i, false))
                changes.Add($"<color=yellow>{GameManager.instance.ProductData[i].productName}</color> {europeStocks[i].BidPrice}");
        }

        if (changes.Count > 0)
            DialogManager.instance.ShowTradeMessage("Prices in Europe changed: " + string.Join(", ", changes) + ".");

        if (UIManager.instance.InEurope)
            UIManager.instance.RefreshEuropeStockTexts();
    }

    public void RandomImmigrantsToNewWorld()
    {
        int n = Random.Range(0, 100);

        if (n < 10)
        {
            int max = GameManager.instance.LandUnitData.Length;
            int id = Random.Range(0, max);
            if (id == 3 || id == 4)//Indian
                return;
            UIManager.instance.CreateRandomImmigrantsUnitDragInEuropePort(id);
            DialogManager.instance.ImmigrantsNotification(id);
        }
    }
}
