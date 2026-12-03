using UnityEngine;
using UnityEngine.InputSystem;

public enum LandUnitType
{
    FreeColonists,
    VeteranSoldiers,
    HardyPioneers,
    PlainIndians,
    TropicalIndians,
    SeasonedScouts,
    Farmers,
    Fishermen,
    Lumberjacks,
    Carpenters,
    OreMiners,
    Blacksmiths,
    SugarPlanters,
    TobaccoPlanters,
    CottonPlanters,
    FurTrappers,
    SilverMiners,
    Ranchers,
    RumDistillers,
    Tobacconists,
    CottonWeavers,
    FurTraders,
    Missionaries,
    FirebrandPreachers,
    Statesmen,
    Gunsmiths,
    PettyCriminals
}

public class LandUnit : Unit
{
    [SerializeField]
    private LandUnitType landUnitType;
    public LandUnitType LandUnitType { get { return landUnitType; } set { landUnitType = value; } }

    [SerializeField]
    private int toolsNum; //max 100
    public int ToolsNum { get { return toolsNum; } set { toolsNum = value; } }

    [SerializeField]
    private int musketsNum; //max 50
    public int MusketsNum { get { return musketsNum; } set { musketsNum = value; } }

    [SerializeField]
    private int horseNum; //max 50
    public int HorseNum { get { return horseNum; } set { horseNum = value; } }

    [SerializeField]
    private bool armed = false;
    public bool Armed { get { return armed; } set { armed = value; } }

    [SerializeField]
    private bool hasMusket = false;
    public bool HasMusket { get { return hasMusket; } set { hasMusket = value; } }

    [SerializeField]
    private bool hasHorse = false;
    public bool HasHorse { get { return hasHorse; } set { hasHorse = value; } }

    [SerializeField]
    private NavalUnit transportShip;
    public NavalUnit TransportShip { get { return transportShip; } set { transportShip = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                BuildSettlement();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                ClearingLand();
        }
    }

    public void UnitInit(GameManager gameMgr, UIManager uiMgr, Faction fact, LandUnitData data)
    {
        base.gameMgr = gameMgr;
        base.uiMgr = uiMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.unitIcon;
        unitStatus = UnitStatus.None;

        landUnitType = data.landUnitType;
        if (landUnitType == LandUnitType.HardyPioneers)
            toolsNum = 100;

        armed = data.armed;

        hasMusket = data.hasMusket;
        if (hasMusket)
            musketsNum = 50;

        hasHorse = data.hasHorse;
        if (hasHorse)
            horseNum = 50;
    }

    private void MakeLandFall()
    {
        unitStatus = UnitStatus.None;
        gameObject.transform.parent = faction.UnitParent.transform;
        if (transportShip != null) transportShip.Passengers.Remove(this);
        transportShip = null;
    }

    private bool CanReceiveOrders()
    {
        // Units in Europe, aboard ship or working in a colony have no map orders.
        return curHex != null && gameObject.activeInHierarchy && !isMoving
            && (unitStatus == UnitStatus.None || unitStatus == UnitStatus.Fortified);
    }

    public void ClearingLand()
    {
        if (!CanReceiveOrders())
            return;

        if (landUnitType != LandUnitType.HardyPioneers)
            return;

        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains
            || curHex.HexType == HexType.Hills || !curHex.HasForest)
        {
            //warning has to be cleared land
            Debug.Log("Must be on Forest");
            DialogManager.instance.ShowColonyMessage("There is no forest to clear here. Move your <color=yellow>Hardy Pioneers</color> onto a forested hex first.");
        }
        else if (toolsNum < 20)
        {
            //warning not enough tools
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else
        {
            Debug.Log("Clearing");
            unitStatus = UnitStatus.Clearing;
            toolsNum -= 20;
            movePoint = 0; // the work takes the rest of the turn
            ChangeStatusIcon();
        }
    }

    // Any European colonist may found a colony; Hardy Pioneers spend 20 tools to do it
    // (previously only pioneers could, so the player was capped at ~5 colonies forever).
    public bool CanFoundColony
    {
        get { return landUnitType != LandUnitType.PlainIndians && landUnitType != LandUnitType.TropicalIndians; }
    }

    public void BuildSettlement()
    {
        if (!CanReceiveOrders() || curHex.HasTown)
            return;

        if (!CanFoundColony)
            return;

        bool pioneer = landUnitType == LandUnitType.HardyPioneers;

        Debug.Log("Build Settlement");

        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains || curHex.HasForest)
        {
            //warning has to be cleared land
            Debug.Log("Must be on Cleared Land");
            uiMgr.ShowColonyClearLandText();
        }
        else if (pioneer && toolsNum < 20)
        {
            //warning not enough tools
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else if (gameMgr.CheckIfAroundHexHasTown(curHex))
        {
            Debug.Log("Must not be next to another town or village");
            uiMgr.ShowColonyHasOtherTownAroundText();
        }
        else
        {
            Debug.Log("Building");
            unitStatus = UnitStatus.Building;
            if (pioneer) toolsNum -= 20;
            movePoint = 0;
            ChangeStatusIcon();
        }
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        SyncWithTransport();
        if (targetHex == null || curHex == null || isMoving || !HasEnoughMoves(targetHex)) return;
        if (unitStatus == UnitStatus.WorkInField || unitStatus == UnitStatus.WorkInTown || unitStatus == UnitStatus.Hidden) return;

        if (targetHex.HexType != HexType.Ocean)
        {
            base.PrepareMoveToHex(targetHex);

            if (isMoving && transportShip != null)
                MakeLandFall();
        }
        else if (transportShip == null && gameMgr.CheckIfHexHasShipToBoard(targetHex, faction))
        {
            base.PrepareMoveToHex(targetHex);
        }
        // otherwise: water with no friendly ship - the order is simply ignored
    }

    public void BoardingShip(NavalUnit ship)
    {
        if (!ship.Passengers.Contains(this)) ship.Passengers.Add(this);
        transportShip = ship;
        gameObject.transform.parent = ship.PassengerParent.transform;
        unitStatus = UnitStatus.OnBoard;
        SyncWithTransport();
    }

    public void SyncWithTransport()
    {
        if (transportShip == null || transportShip.CurHex == null) return;
        if (curHex != null) curHex.UnitsInHex.Remove(this);
        SetupPosition(transportShip.CurHex);
        transform.position = curHex.Pos;
        if (!curHex.UnitsInHex.Contains(this)) curHex.UnitsInHex.Add(this);
        if (!transportShip.Passengers.Contains(this)) transportShip.Passengers.Add(this);
        unitStatus = UnitStatus.OnBoard;
    }

    public void ArriveAtEurope()
    {
        if (curHex != null) curHex.UnitsInHex.Remove(this);
        curHex = null;
        transportShip = null;
        transform.SetParent(faction.UnitParent.transform, true);
        unitStatus = UnitStatus.None;
        gameObject.SetActive(false);
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        if (destinationHex != null)
            CheckMoveToDestination();

        gameMgr.CheckUnmetFaction(this);

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFirstTimeMakeLandfall(curHex);

        if (hex.HexType != HexType.Ocean)
            return; //after this will be boarding ship process

        if (transportShip != null)
            return; //already aboard

        //Check again if this ship can be boarded
        NavalUnit ship = gameMgr.CheckIfHexHasShipToBoard(hex, faction);

        if (ship != null)
            BoardingShip(ship);
    }
}
