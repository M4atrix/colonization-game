using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private Grid grid;

    [SerializeField]
    private Transform hexParent;

    [SerializeField]
    private GameObject hexPrefab;

    public const int WIDTH = 50; //no. of Column in this map
    public const int HEIGHT = 60; //no. of Row in this map

    [SerializeField]
    private Hex[,] allHexes = new Hex[WIDTH, HEIGHT];
    public Hex[,] AllHexes { get { return allHexes; } }

    [SerializeField]
    private HexData[] hexData;
    public HexData[] HexData { get { return hexData; } }

    [SerializeField]
    private bool showingText;

    [SerializeField]
    private int oceanEdgeIndex;

    [SerializeField]
    private Faction playerFaction;
    public Faction PlayerFaction { get { return playerFaction; } }

    [SerializeField]
    private Faction[] factions; //England, France, Spain, Netherland, Portugal
    public Faction[] Factions { get { return factions; } }

    [SerializeField]
    private FactionData[] factionData;
    public FactionData[] FactionData { get { return factionData; } }

    [SerializeField]
    private GameObject landUnitPrefab;

    [SerializeField]
    private GameObject navalUnitPrefab;

    [SerializeField]
    private GameObject townPrefab;

    [SerializeField]
    private Unit curUnit;
    public Unit CurUnit { get { return curUnit; } set { curUnit = value; } }

    [SerializeField]
    private Unit curTarget;
    public Unit CurTarget { get { return curTarget; } set { curTarget = value; } }

    [SerializeField]
    private Unit curAiUnit;
    public Unit CurAiUnit { get { return curAiUnit; } set { curAiUnit = value; } }

    [SerializeField]
    private LandUnitData[] landUnitData;
    public LandUnitData[] LandUnitData { get { return landUnitData; } }

    [SerializeField]
    private NavalUnitData[] navalUnitData;
    public NavalUnitData[] NavalUnitData { get { return navalUnitData; } }

    [SerializeField]
    private bool playerTurn = true;
    public bool PlayerTurn { get { return playerTurn; } set { playerTurn = value; } }

    [SerializeField]
    private int gameTurn = 1;
    public int GameTurn { get { return gameTurn; } set { gameTurn = value; } }

    [SerializeField]
    private int nativeTownNum;

    [SerializeField]
    private Town curTown;
    public Town CurTown { get { return curTown; } set { curTown = value; } }

    public const int ARCTICNORTH = HEIGHT - 2; //58
    public const int ARCTICSOUTH = 2;

    public const int TUNDRANORTH = HEIGHT - 6; //54
    public const int TUNDRASOUTH = 6;

    public const int GRASSNORTH = HEIGHT - 12; //48
    public const int GRASSSOUTH = 12;

    public const int PRAIRIENORTH = HEIGHT - 20; //40
    public const int PRAIRIESOUTH = 20;

    public const int SAVANNANORTH = HEIGHT - 24; //36
    public const int SAVANNASOUTH = 24;

    public const int TROPICALNORTH = HEIGHT - 30; //30
    public const int TROPICALSOUTH = 30;

    [SerializeField]
    private ProductData[] productData;
    public ProductData[] ProductData { get { return productData; } }

    [SerializeField]
    private int year = 1600;
    public int Year { get { return year; } set { year = value; } }

    [SerializeField]
    private Unit winner;

    [SerializeField]
    private Unit loser;

    [SerializeField]
    private Faction curForeignFaction; //cur Faction that player's meeting
    public Faction CurForeignFaction { get { return curForeignFaction; } set { curForeignFaction = value; } }

    private bool foundNewLand = false; //has player found a new world?
    public bool FoundNewLand { get { return foundNewLand; } set { foundNewLand = value; } }

    private bool firstTimeMakeLandfall = false;
    public bool FirstTimeMakeLandfall { get { return firstTimeMakeLandfall; } set { firstTimeMakeLandfall = value; } }

    public static GameManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetUpFaction();
        SelectPlayerFaction();
        DetermineOcean();
        GenerateAllHexes();

        GenerateAllEuropeanShips();
        GenerateAllEuropeanExplorerUnits();
        GenerateAllNativeTowns();
        GenerateAllNativeUnits();

        ShowFirstKingDialogText();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.iKey.wasPressedThisFrame)
            ToggleHexText();

        if (Keyboard.current.tabKey.wasPressedThisFrame)
            SelectNextPlayerUnit();

        if (Keyboard.current.backspaceKey.wasPressedThisFrame)
            Endturn();

        if (Keyboard.current.eKey.wasPressedThisFrame)
            EuropePanel();

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            UIManager.instance.CloseOpenPanel();
    }

    private void GenerateAllHexes()
    {
        for (int x = 0; x < WIDTH; x++)
        {
            for (int y = 0; y < HEIGHT; y++)
            {
                Vector3 hexPos = grid.GetCellCenterWorld(new Vector3Int(x, y));
                //Debug.Log(hexPos);

                GameObject hexObj = Instantiate(hexPrefab, hexPos, Quaternion.identity, hexParent);
                Hex hex = hexObj.GetComponent<Hex>();

                int n = Random.Range(oceanEdgeIndex - 3, oceanEdgeIndex + 4);

                if (x >= n)
                    hex.HexInit(x, y, hexPos, this, 0);//Ocean
                else
                {
                    /*int i = Random.Range(1, hexData.Length);
                    hex.HexInit(x, y, hexPos, this, i);//Land*/
                    GenerateAllBiomes(x, y, hex, hexPos);//Land
                }

                //Debug.Log($"{x}:{y}");
                allHexes[x, y] = hex;
            }
        }
    }

    private void ToggleHexText()
    {
        foreach (Hex hex in allHexes)
            hex.ToggleAllBasicText(!showingText);

        showingText = !showingText;
    }

    private void DetermineOcean()
    {
        oceanEdgeIndex = WIDTH - Random.Range(7, 10);
        //Debug.Log($"min:{oceanEdgeIndex}");
    }

    private void SetUpFaction()
    {
        for (int i = 0; i < factions.Length; i++)
        {
            factions[i].FactionInit(factionData[i]);
        }
    }

    public void SelectPlayerFaction()
    {
        int i = Settings.playerNationId;
        playerFaction = factions[i];
    }

    private void GenerateEuropeanShip(Faction faction, int yPos)
    {
        int x = WIDTH - 2; //near right edge of a map
        int y = yPos;
        Hex hex = allHexes[x, y];

        GameObject obj = Instantiate(navalUnitPrefab, hex.Pos, Quaternion.identity, faction.UnitParent);
        NavalUnit ship = obj.GetComponent<NavalUnit>();

        ship.UnitInit(this, faction, navalUnitData[0]); //Caravel
        ship.SetupPosition(hex);
        faction.Units.Add(ship); //First Unit of European nations is a ship

        if (faction == playerFaction)
        {
            ClearDarkFogAroundUnit(ship);
            SelectPlayerUnit(ship);
            CameraController.instance.MoveCamera(ship.CurPos);
            ship.Visible = true;
        }
        else
        {
            Hex destinationHex = FindNearestLandHexToLand(yPos);
            if (destinationHex != null)
                ship.SetUnitDestination(destinationHex);
        }
    }

    private void GenerateAllEuropeanShips()
    {
        int interval = HEIGHT / 5;
        int n = HEIGHT;

        List<int> spots = new List<int>();

        for (int i = 0; i < 5; i++)
        {
            n -= Random.Range(5, interval);
            spots.Add(n);
        }

        for (int i = 0; i < 5; i++)
        {
            int index = Random.Range(0, spots.Count);
            int yPosition = spots[index];
            spots.RemoveAt(index);
            GenerateEuropeanShip(factions[i], yPosition);
        }
    }

    public void ShowToggleBorder(Unit unit)
    {
        if (unit.Faction == playerFaction)
            unit.ToggleBorder(true, Color.green);
        else
            unit.ToggleBorder(true, Color.red);
    }

    public void ClearToggleBorder(Unit unit)
    {
        unit.ToggleBorder(false, Color.green);
    }

    public void FocusPlayerUnit(Unit unit)
    {
        ShowToggleBorder(unit);
    }

    public void ClearDarkFogAroundUnit(Unit unit)
    {
        if (unit == null)
            return;

        if (unit.CurHex == null)
            return;

        unit.CurHex.DiscoverHex();

        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, unit.CurHex);

        //Debug.Log(adjHexes.Count);

        foreach (Hex hex in adjHexes)
        {
            hex.DiscoverHex();
        }
    }

    public void SelectPlayerUnit(Unit unit)
    {
        if (unit is LandUnit passenger) passenger.SyncWithTransport();
        if (curUnit != null)
        {
            ClearToggleBorder(curUnit);
            curUnit.SetUnitToNormalLayerOrder();

            if (curUnit.UnitStatus == UnitStatus.OnBoard)
                curUnit.gameObject.SetActive(false);
        }

        if (unit.UnitType == UnitType.Land && unit.UnitStatus != UnitStatus.WorkInField
            && unit.UnitStatus != UnitStatus.WorkInTown && unit.UnitStatus != UnitStatus.Hidden && unit.CurHex != null)
        {
            unit.gameObject.SetActive(true);
            unit.SetUnitToFrontLayerOrder();
        }

        curUnit = unit;

        if (unit.UnitStatus != UnitStatus.Hidden)
            CameraController.instance.MoveCamera(curUnit.transform.position);

        HideOtherLandUnits(curUnit);
        FocusPlayerUnit(curUnit);
        //Debug.Log(curUnit);
    }

    public bool CheckIfHexIsAdjacent(Hex centerHex, Hex targetHex)
    {
        if (centerHex == null || targetHex == null) return false;
        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, centerHex);

        return (adjHexes.Contains(targetHex)) ? true : false;
    }

    public void LeaveSeenFogAroundUnit(Unit unit)
    {
        unit.CurHex.SeenHex();

        List<Hex> adjHexes = HexCalculator.GetHexAround(allHexes, unit.CurHex);

        //Debug.Log(adjHexes.Count);

        foreach (Hex hex in adjHexes)
        {
            hex.SeenHex();
        }
    }

    public void ClearDarkFogAroundEveryUnit(Faction faction)
    {
        foreach (Unit unit in faction.Units)
        {
            //Debug.Log($"{unit.UnitName} discovers:");
            ClearDarkFogAroundUnit(unit);
        }
    }

    private void GenerateBiome(int x, int y, Hex hex, Vector3 hexPos, int defaultTerrain, List<int> otherTerrain)
    {
        int n = Random.Range(1, 101);

        if (n <= 50)
            hex.HexInit(x, y, hexPos, this, defaultTerrain);//Main Biome Land
        else
        {
            int i = Random.Range(0, otherTerrain.Count);
            hex.HexInit(x, y, hexPos, this, otherTerrain[i]);//Other Biome Land
        }
    }

    private void GenerateAllBiomes(int x, int y, Hex hex, Vector3 hexPos)
    {
        int n = Random.Range(1, 101);

        //Arctic
        if ((y >= 0 && y < ARCTICSOUTH) || (y >= ARCTICNORTH && y < HEIGHT))
        {
            GenerateBiome(x, y, hex, hexPos, 8, new List<int> { 5 });//Tundra
        }

        //Tundra
        else if ((y >= ARCTICSOUTH && y < TUNDRASOUTH) || (y >= TUNDRANORTH && y < ARCTICNORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 5, new List<int> { 1 });//Grassland
        }

        //Grassland
        else if ((y >= TUNDRASOUTH && y < GRASSSOUTH) || (y >= GRASSNORTH && y < TUNDRANORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 1, new List<int> { 2, 5 });//Prairie, Tundra
        }

        //Prairie
        else if ((y >= GRASSSOUTH && y < PRAIRIESOUTH) || (y >= PRAIRIENORTH && y < GRASSNORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 2, new List<int> { 1, 3, 4 });//Grassland, Savanna, Plain
        }

        //Savanna
        else if ((y >= PRAIRIESOUTH && y < SAVANNASOUTH) || (y >= SAVANNANORTH && y < PRAIRIENORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 3, new List<int> { 1, 2, 4, 6 });//Grassland, Prairie, Plain, Desert
        }

        //Tropical
        else if ((y >= SAVANNASOUTH && y < TROPICALSOUTH) || (y >= 30 && y < SAVANNANORTH))
        {
            GenerateBiome(x, y, hex, hexPos, 4, new List<int> { 1, 7 });//Plain, Swamp
        }

        //**Special Conditions**
        //Hills
        if (n > 80)
        {
            hex.ClearForest();
            GenerateBiome(x, y, hex, hexPos, 9, new List<int> { 10 });//Mountains
        }
    }

    private void GeneratePassengerUnit(Faction faction, Hex hex, int unitId, bool show, NavalUnit ship)//ship passengers
    {
        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, ship.PassengerParent.transform);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, faction, landUnitData[unitId]);
        unit.SetupPosition(hex);

        unit.UnitStatus = UnitStatus.OnBoard;
        unit.TransportShip = ship;
        obj.SetActive(false);

        faction.Units.Add(unit);
        ship.Passengers.Add(unit);
    }

    private void GenerateAllEuropeanExplorerUnits()
    {
        for (int i = 0; i < 5; i++)
        {
            NavalUnit firstShip = factions[i].Units[0].gameObject.GetComponent<NavalUnit>();

            GeneratePassengerUnit(factions[i], firstShip.CurHex, 1, false, firstShip); //Veteran Soldiers
            GeneratePassengerUnit(factions[i], firstShip.CurHex, 2, false, firstShip); //Hardy Pioneers
        }
    }

    private int FindIndexOfCurUnit()
    {
        if (playerFaction.Units.Contains(curUnit))
        {
            for (int i = 0; i < playerFaction.Units.Count; i++)
            {
                if (curUnit == playerFaction.Units[i])
                    return i;
            }
            return -1;
        }
        else
            return -1;
    }

    // A unit can be commanded on the map only when it is physically there and not
    // busy in a colony, waiting in Europe, or sailing to/from Europe.
    public bool IsSelectableOnMap(Unit unit)
    {
        if (unit == null || unit.CurHex == null) return false;
        if (unit.UnitStatus == UnitStatus.Hidden || unit.UnitStatus == UnitStatus.WorkInField
            || unit.UnitStatus == UnitStatus.WorkInTown) return false;
        if (unit.UnitType == UnitType.Naval && !unit.gameObject.activeSelf) return false;
        return true;
    }

    public void SelectNextPlayerUnit()
    {
        int count = playerFaction.Units.Count;
        if (count == 0) return;

        int start = FindIndexOfCurUnit();
        Unit fallback = null;

        // Prefer units that still have moves left, then any unit on the map.
        for (int step = 1; step <= count; step++)
        {
            Unit unit = playerFaction.Units[((start < 0 ? -1 : start) + step + count) % count];
            if (!IsSelectableOnMap(unit)) continue;
            if (fallback == null) fallback = unit;
            if (unit.MovePoint > 0 && unit.UnitStatus != UnitStatus.Clearing && unit.UnitStatus != UnitStatus.Building)
            {
                SelectPlayerUnit(unit);
                return;
            }
        }

        if (fallback != null)
            SelectPlayerUnit(fallback);
    }

    public void GenerateTown(Faction faction, Hex curHex)
    {
        GameObject obj = Instantiate(townPrefab, curHex.Pos, Quaternion.identity, faction.TownParent);
        Town town = obj.GetComponent<Town>();

        town.TownInit(this, faction);
        town.CurHex = curHex;
        town.CurPos = town.CurHex.Pos;
        faction.Towns.Add(town);
        if(faction == playerFaction) AssignmentStory.ShowOnce("06_first_colony");

        curHex.HasTown = true;
        curHex.Town = town;

        curTown = town;
    }

    private void GenerateAllNativeTowns()
    {
        for (int i = 5; i < factions.Length; i++)
        {
            nativeTownNum = Random.Range(5, 10);

            for (int j = 0; j < nativeTownNum; j++)
            {
                int landEdge = oceanEdgeIndex - 1;

                int x = Random.Range(0, landEdge);
                int y = Random.Range(0, HEIGHT);
                Hex hex = allHexes[x, y];

                if (HexCalculator.CheckIfHexAroundHasTown(allHexes, hex))
                    continue;

                if (hex.HexType == HexType.Mountains || hex.HexType == HexType.Ocean)
                    continue;

                if (hex.HexType != HexType.Ocean)
                    GenerateTown(factions[i], hex);
            }
        }
    }

    private void GenerateLandUnit(Faction faction, Hex hex, int unitId, bool show)//normal land units
    {
        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, faction.UnitParent);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, faction, landUnitData[unitId]);
        unit.SetupPosition(hex);
        unit.ShowHideSprite(show);
        // Units must be registered on their hex, otherwise they are invisible to
        // combat, first-contact and boarding checks until their first move.
        if (!hex.UnitsInHex.Contains(unit)) hex.UnitsInHex.Add(unit);

        faction.Units.Add(unit);
    }

    private void GenerateAllNativeUnits()
    {
        for (int i = 5; i < factions.Length; i++)
        {
            foreach (Town town in factions[i].Towns)
            {
                int id = factions[i].IsTropicalNatives ? 4 : 3;  //Tropical or Plain Indians

                for (int j = 0; j < 2; j++)
                {
                    GenerateLandUnit(factions[i], town.CurHex, id, false);
                }
            }
        }
    }

    public void CheckUnitClearingLand(Faction faction, Unit unit)
    {
        if (unit.UnitStatus == UnitStatus.Clearing)
        {
            unit.CurHex.ClearForest();
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
        }
    }

    public void CheckUnitBuildingSettlement(Faction faction, Unit unit)
    {
        if (unit.UnitStatus == UnitStatus.Building)
        {
            // Another colony may have been founded on/next to this hex meanwhile.
            if (unit.CurHex != null && !unit.CurHex.HasTown && !CheckIfAroundHexHasTown(unit.CurHex))
                GenerateTown(faction, unit.CurHex);
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
        }
    }

    // Pioneers standing in one of their own colonies restock tools from its warehouse.
    private void RefillPioneerTools(Unit unit)
    {
        if (unit is not LandUnit land || land.LandUnitType != LandUnitType.HardyPioneers) return;
        if (land.CurHex == null || !land.CurHex.HasTown || land.CurHex.Town == null) return;
        Town town = land.CurHex.Town;
        if (town.Faction != land.Faction) return;

        const int toolsId = 14;
        int need = 100 - land.ToolsNum;
        int take = Mathf.Min(need, town.Warehouse[toolsId]);
        if (take <= 0) return;
        town.Warehouse[toolsId] -= take;
        land.ToolsNum += take;
    }

    public void ResetAllUnits(Faction faction)
    {
        // Copy: founding a colony or other events must not break the iteration.
        foreach (Unit unit in new List<Unit>(faction.Units))
        {
            if (unit == null) continue;
            CheckUnitClearingLand(faction, unit);
            CheckUnitBuildingSettlement(faction, unit);
            RefillPioneerTools(unit);
            unit.MovePoint = unit.MovePointMax;
        }
    }

    public void SelectAiUnit(Unit unit)
    {
        //Debug.Log($"{unit.Faction}:{unit.UnitName}");

        if (curUnit != null)
            ClearToggleBorder(curUnit);

        // Do not leave red selection rings on every AI unit that acted this turn.
        if (curAiUnit != null)
            ClearToggleBorder(curAiUnit);

        curAiUnit = unit;
        //UpdateCanGoHex();

        FocusPlayerUnit(curAiUnit);
        //Debug.Log($"{curAiUnit.Faction}:{curAiUnit.UnitName}");
    }

    public void SelectPlayerFirstUnit()
    {
        foreach (Unit unit in playerFaction.Units)
        {
            if (!IsSelectableOnMap(unit)) continue;
            SelectPlayerUnit(unit);
            return;
        }
    }

    public void Endturn()
    {
        if (playerTurn == false)
            return;

        if (curUnit != null)
            curUnit.ToggleBorder(false, Color.green);

        year++;
        DialogManager.instance.ToggleAiMoveDialog(true);

        // Ending the turn from the Europe screen keeps the player there; the screen is
        // rebuilt so ships that arrived or left this turn move to the right list.
        bool stayInEurope = UIManager.instance.InEurope;
        UIManager.instance.CheckActiveUIPanel();
        EuropeManager.instance.UpdateShipInTransitTurn();
        if (stayInEurope) UIManager.instance.ToggleEuropePanel(true);

        Debug.Log("End Turn");
        playerTurn = false;
        AIManager.instance.StartAITurn();
    }

    public NavalUnit CheckIfHexHasOurShipToBoard(Hex hex)
    {
        return CheckIfHexHasShipToBoard(hex, playerFaction);
    }

    // Natives must never be able to board a player's ship.
    public NavalUnit CheckIfHexHasShipToBoard(Hex hex, Faction faction)
    {
        if (hex == null) return null;
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit != null && unit.UnitType == UnitType.Naval && unit.Faction == faction)
            {
                NavalUnit ship = (NavalUnit)unit;
                if (ship.Passengers.Count + ship.CargoList.Count < ship.CargoHoldNum)
                    return ship;
            }
        }
        return null;
    }

    public void SetupCurrentTown(Town town)//setup town panel
    {
        if (town == null || town.CurHex == null) return;

        // Re-opening/refreshing an open panel must tear down the old icons first,
        // otherwise every unit, ship and yield icon is duplicated.
        if (UIManager.instance.TownPanel.activeSelf && curTown != null)
            UIManager.instance.ToggleTownPanel(false);
        if (UIManager.instance.InEurope)
            UIManager.instance.ToggleEuropePanel(false);

        curTown = town;
        Hex[] aroundHexes = HexCalculator.GetHexAroundToArray(allHexes, curTown.CurHex);

        UIManager.instance.ToggleTownPanel(true);
        UIManager.instance.SetupCurrentTown(curTown.CurHex, aroundHexes);
    }

    public void AccumulateStockAllTowns()
    {
        for (int i = 0; i < factions.Length; i++)
        {
            for (int j = 0; j < factions[i].Towns.Count; j++)
            {
                factions[i].Towns[j].AccumulateToWarehouse();
            }
        }
    }

    public const int FOOD_FOR_NEW_COLONIST = 200;

    // Colony growth: a colony that stockpiles enough food gives birth to a Free Colonist.
    private void CheckColonyGrowth()
    {
        foreach (Town town in new List<Town>(playerFaction.Towns))
        {
            if (town == null || town.CurHex == null) continue;
            if (town.Warehouse[0] < FOOD_FOR_NEW_COLONIST) continue;

            town.Warehouse[0] -= FOOD_FOR_NEW_COLONIST;
            GenerateLandUnit(playerFaction, town.CurHex, 0, true);
            Unit born = playerFaction.Units[playerFaction.Units.Count - 1];
            if (!town.CurHex.UnitsInHex.Contains(born)) town.CurHex.UnitsInHex.Add(born);
            born.gameObject.SetActive(false); // shown when selected or in the colony panel

            DialogManager.instance.ShowColonyGrowthText(FOOD_FOR_NEW_COLONIST);
        }
    }

    public void StartNewTurn()
    {
        playerTurn = true;
        if (curAiUnit != null) ClearToggleBorder(curAiUnit);
        SelectPlayerFirstUnit();
        AccumulateStockAllTowns();
        CheckColonyGrowth();

        EuropeManager.instance.RandomImmigrantsToNewWorld();

        EuropeManager.instance.ConsumeEUStock();

        DialogManager.instance.ToggleAiMoveDialog(false);
    }

    public void HideOtherLandUnits(Unit thisUnit)
    {
        if (thisUnit.CurHex == null)
            return;

        foreach (Unit other in thisUnit.CurHex.UnitsInHex)
        {
            if (other.UnitType == UnitType.Land && other.Faction == playerFaction)
            {
                if (other != thisUnit)
                    other.gameObject.SetActive(false);
            }
        }
    }

    public void ShowOtherLandUnits(Unit thisUnit)
    {
        if (thisUnit.CurHex == null)
            return;

        foreach (Unit other in thisUnit.CurHex.UnitsInHex)
        {
            if (other.UnitType == UnitType.Land && other.Faction == playerFaction)
            {
                if (other != thisUnit && other.UnitStatus != UnitStatus.WorkInField && other.UnitStatus != UnitStatus.OnBoard
                    && other.UnitStatus != UnitStatus.WorkInTown && other.UnitStatus != UnitStatus.Hidden)
                {
                    other.gameObject.SetActive(true);
                    return;
                }
            }
        }
    }

    public void EuropePanel()
    {
        UIManager.instance.CheckEuropePanel();
    }

    // Only the player's ship that just arrived on the eastern edge is asked to sail to Europe
    // (previously any ship, even an AI one, re-triggered the question for every player ship).
    public void CheckShipToEurope(NavalUnit ship)
    {
        if (ship == null || ship.Faction != playerFaction || ship.CurHex == null) return;
        if (ship.CurHex.X != WIDTH - 1) return;

        CameraController.instance.MoveCamera(ship.CurPos);
        EuropeManager.instance.QuestionGoToEurope(ship);
    }

    private void MoveEuropeanShip(NavalUnit ship)
    {
        int x = WIDTH - 2; //near right edge of a map
        int y = Random.Range(0, HEIGHT);
        Hex hex = allHexes[x, y];

        Debug.Log($"Position: {hex.Pos}");

        if (ship.CurHex != null) ship.CurHex.UnitsInHex.Remove(ship);
        ship.UnitStatus = UnitStatus.None; // ships bought in Europe start as Hidden
        ship.MovePoint = ship.MovePointMax;
        ship.SetupPosition(hex);
        if (!hex.UnitsInHex.Contains(ship)) hex.UnitsInHex.Add(ship);
        foreach (var passenger in ship.Passengers) passenger.SyncWithTransport();
        ship.gameObject.SetActive(true);
        ship.gameObject.transform.position = ship.CurPos;

        ClearDarkFogAroundUnit(ship);
        SelectPlayerUnit(ship);
        CameraController.instance.MoveCamera(ship.CurPos);
        ship.Visible = true;
    }

    public void CheckToGenerateShipFromEurope(NavalUnit ship)
    {
        int y = Random.Range(0, HEIGHT);

        if (!playerFaction.Units.Contains(ship))
        {
            Debug.Log("New Ship");
            GenerateEuropeanShip(playerFaction, y);
        }
        else
        {
            Debug.Log("Old Ship");
            MoveEuropeanShip(ship);
        }
    }

    private IEnumerator ShowCasualtyReportWait(float seconds)
    {
        //attacking animation
        yield return new WaitForSeconds(seconds);
        Debug.Log("Show Combat Dialog");
        DialogManager.instance.ToggleCombatPanel(true);
    }

    // Defender gets +50% in its own colony/village and +25% in forest or hills.
    public static float GetCombatStrength(Unit unit, bool defending)
    {
        float str = Mathf.Max(1, unit.Strength);
        if (!defending || unit.CurHex == null) return str;
        if (unit.CurHex.HasTown) str *= 1.5f;
        else if (unit.CurHex.HasForest || unit.CurHex.HexType == HexType.Hills) str *= 1.25f;
        return str;
    }

    public static float GetWinChance(Unit attacker, Unit defender)
    {
        float a = GetCombatStrength(attacker, false);
        float d = GetCombatStrength(defender, true);
        return a / (a + d);
    }

    // Combat is now a weighted dice roll instead of "stronger unit always wins".
    private void CalculateCombatLogic(Unit ourUnit, Unit enemyUnit)
    {
        if (Random.value < GetWinChance(ourUnit, enemyUnit))
        {
            winner = ourUnit;
            loser = enemyUnit;
        }
        else
        {
            winner = enemyUnit;
            loser = ourUnit;
        }
    }

    private readonly HashSet<Unit> combatants = new HashSet<Unit>();

    public void SetupDeadUnit(Unit deadUnit)
    {
        // Unity objects can retain a managed reference after native destruction.
        if (deadUnit == null) return;
        combatants.Remove(deadUnit);
        Faction faction = deadUnit.Faction;
        Hex hex = deadUnit.CurHex;

        if (deadUnit.UnitType == UnitType.Naval)
        {
            NavalUnit ship = (NavalUnit)deadUnit;

            foreach (LandUnit passenger in ship.Passengers)
            {
                if (passenger == null) continue;
                if (hex != null && hex.UnitsInHex.Contains(passenger))
                    hex.UnitsInHex.Remove(passenger);

                faction.Units.Remove(passenger);
                Destroy(passenger.gameObject);
            }
        }

        if (hex != null && hex.UnitsInHex.Contains(deadUnit))
            hex.UnitsInHex.Remove(deadUnit);

        if (hex != null && hex.Labor == deadUnit)
            hex.Labor = null;

        faction.Units.Remove(deadUnit);

        bool wasSelected = deadUnit == curUnit;

        if (deadUnit.gameObject != null)
            Destroy(deadUnit.gameObject);

        if (wasSelected)
        {
            curUnit = null;
            if (playerTurn) SelectPlayerFirstUnit();
        }
    }

    private void ShowMilitaryResultDialog(Unit winner, Unit loser)
    {
        if (winner == null || loser == null) return;
        Unit playerUnit = null;

        if (winner.Faction == playerFaction)
            playerUnit = winner;
        else if (loser.Faction == playerFaction)
            playerUnit = loser;

        if (playerUnit != null)
        {
            if (playerUnit.UnitType == UnitType.Naval)
                DialogManager.instance.ShowNavalCombatResult(winner, loser);
            else
                DialogManager.instance.ShowArmyCombatResult(winner, loser);
        }
        else if (winner.Faction.MetByPlayer || loser.Faction.MetByPlayer)
            DialogManager.instance.ShowScoutCombatResult(winner, loser);
    }

    private IEnumerator ShowUnitDies(float seconds, Unit winner, Unit loser)
    {
        yield return new WaitForSeconds(seconds);
        Debug.Log("Hide Combat Dialog");
        DialogManager.instance.ToggleCombatPanel(false);

        //loser dies animation
        Debug.Log("Animation");

        try
        {
            // Render the result while both units still exist. A sunk ship may
            // already have removed a passenger involved in another event.
            ShowMilitaryResultDialog(winner, loser);
            SetupDeadUnit(loser);
        }
        finally
        {
            combatants.Remove(winner);
            combatants.Remove(loser);
        }
    }

    public void StartCombat(Unit attacker, Unit defender)
    {
        if (attacker == null || defender == null || attacker == defender ||
            combatants.Contains(attacker) || combatants.Contains(defender)) return;
        combatants.Add(attacker);
        combatants.Add(defender);
        attacker.MovePoint = 0; // attacking ends the unit's turn (was unlimited attacks)
        DialogManager.instance.CombatAnalysisInit(attacker, defender);

        if (attacker.Faction == playerFaction || defender.Faction == playerFaction)
            StartCoroutine(ShowCasualtyReportWait(0.5f));

        CalculateCombatLogic(attacker, defender);

        StartCoroutine(ShowUnitDies(4f, winner, loser));
    }

    public void ShowFirstKingDialogText()
    {
        DialogManager.instance.ShowFirstKingQuestDialogText();
    }

    public bool CheckIfAroundHexHasTown(Hex hex)
    {
        return HexCalculator.CheckIfHexAroundHasTown(allHexes, hex);
    }

    public void CheckUnmetFaction(Unit unit)
    {
        Faction faction = null;

        if (unit.Faction == playerFaction)
            faction = HexCalculator.CheckNeverMetFaction(allHexes, unit);
        else if (unit.Faction.MetByPlayer == false)
            faction = HexCalculator.UnMetFactionCheckForPlayer(allHexes, unit);

        if (faction != null)
        {
            curForeignFaction = faction;
            DialogManager.instance.ToggleForeignDialog(true);
        }
    }

    //Ship bought from Europe in Map01 as hidden ship at x, y (0, 0)
    public NavalUnit GenerateHiddenShip(int id)
    {
        Hex hex = allHexes[0, 0];

        GameObject obj = Instantiate(navalUnitPrefab, hex.Pos, Quaternion.identity, playerFaction.UnitParent);
        NavalUnit ship = obj.GetComponent<NavalUnit>();

        ship.UnitInit(this, playerFaction, navalUnitData[id]);
        ship.SetupPosition(hex);
        playerFaction.Units.Add(ship);
        ship.UnitStatus = UnitStatus.Hidden;

        return ship;
    }

    public bool CheckShipPriceAndMoney(int i)
    {
        if (playerFaction.Money < navalUnitData[i].price)
            return false;
        else
            return true;
    }

    public void PayShipPrice(int i)
    {
        playerFaction.Money -= navalUnitData[i].price;
    }

    public bool CheckLandUnitPriceAndMoney(int i)
    {
        if (playerFaction.Money < landUnitData[i].price)
            return false;
        else
            return true;
    }

    //Land Unit bought from Europe in Map01 as hidden land unit at x, y (0, 0)
    public LandUnit GenerateHiddenLandUnit(int id)
    {
        Hex hex = allHexes[0, 0];

        GameObject obj = Instantiate(landUnitPrefab, hex.Pos, Quaternion.identity, playerFaction.UnitParent);
        LandUnit unit = obj.GetComponent<LandUnit>();

        unit.UnitInit(this, UIManager.instance, playerFaction, landUnitData[id]);
        unit.SetupPosition(hex);
        playerFaction.Units.Add(unit);
        unit.UnitStatus = UnitStatus.Hidden;

        return unit;
    }

    public void PayUnitPrice(int i)
    {
        playerFaction.Money -= landUnitData[i].price;
    }

    public void CheckIfPassengerReadyToBoardShip(NavalUnit ship, Hex hex, Faction faction)
    {
        List<Unit> unitsToRemove = new List<Unit>();

        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Land && unit.UnitStatus == UnitStatus.ToBoard)
            {
                if ((ship.Passengers.Count + ship.CargoList.Count) < ship.CargoHoldNum)
                {
                    LandUnit landUnit = (LandUnit)unit;
                    landUnit.BoardingShip(ship);
                    landUnit.gameObject.SetActive(false);
                    unitsToRemove.Add(unit);
                }
            }
        }

        foreach (Unit unit in unitsToRemove)
            hex.UnitsInHex.Remove(unit);
    }

    public void CheckPassengerArriving(NavalUnit ship, Hex hex, Faction faction)
    {
        foreach (LandUnit unit in ship.Passengers)
        {
            if (unit == null) continue;
            //ArriveAtPort
            unit.CurHex = hex;
            unit.CurPos = hex.Pos;
            unit.transform.position = hex.Pos;
            if (!hex.UnitsInHex.Contains(unit)) hex.UnitsInHex.Add(unit);
            unit.UnitStatus = UnitStatus.None;
            unit.ChangeStatusIcon();
            // BUGFIX: this used to reparent the GameManager itself instead of the unit.
            unit.transform.SetParent(faction.UnitParent.transform, true);
            unit.TransportShip = null;
        }
        ship.Passengers.Clear();
    }

    private Hex FindNearestLandHexToLand(int y)
    {
        int min = oceanEdgeIndex - 3;
        int max = oceanEdgeIndex + 4;

        Hex destHex = null;

        for (int x = min; x <= max; x++)
        {
            //Debug.Log($"checking:{x},{y}");
            if (allHexes[x, y].HexType != HexType.Ocean)
            {
                //Debug.Log($"found:{x},{y}");
                destHex = allHexes[x, y];
            }
        }
        return destHex;
    }

    public int GetIfProductIDDoubledFromExpert(Hex hex)
    {
        LandUnit landUnit = (LandUnit)hex.Labor;
        if (landUnit == null)
            return -1;

        int productID = -1;

        switch (landUnit.LandUnitType)
        {
            case LandUnitType.Farmers:
                if (hex.HexType != HexType.Ocean)
                    productID = 0;//Corn
                break;
            case LandUnitType.Fishermen:
                if (hex.HexType == HexType.Ocean)
                    productID = 0;//Fish
                break;
            case LandUnitType.SugarPlanters:
                productID = 1;
                break;
            case LandUnitType.TobaccoPlanters:
                productID = 2;
                break;
            case LandUnitType.CottonPlanters:
                productID = 3;
                break;
            case LandUnitType.FurTrappers:
                productID = 4;
                break;
            case LandUnitType.Lumberjacks:
                productID = 5;
                break;
            case LandUnitType.OreMiners:
                productID = 6;
                break;
            case LandUnitType.SilverMiners:
                productID = 7;
                break;
            case LandUnitType.Ranchers:
                productID = 8;
                break;
            case LandUnitType.RumDistillers:
                productID = 9;
                break;
            case LandUnitType.Tobacconists:
                productID = 10;
                break;
            case LandUnitType.CottonWeavers:
                productID = 11;
                break;
            case LandUnitType.FurTraders:
                productID = 12;
                break;
            case LandUnitType.Blacksmiths:
                productID = 14;
                break;
            case LandUnitType.Gunsmiths:
                productID = 15;
                break;
            case LandUnitType.Carpenters:
                productID = 16;//Hammers
                break;
            case LandUnitType.FirebrandPreachers:
                productID = 17;//Crosses
                break;
            case LandUnitType.Statesmen:
                productID = 18;//Bells
                break;
        }
        return productID;
    }

    public void ToAttackNationAtPeace(Unit defender)
    {
        if (defender.Faction != null)
        {
            curForeignFaction = defender.Faction;
            curTarget = defender;
            DialogManager.instance.ToggleArmyDialog(true);
            DialogManager.instance.WhetherToDeclareWarOnNation();
        }
    }

    public bool CheckIfHexAroundHasLand(Hex hex)
    {
        return HexCalculator.CheckIfHexAroundHasLand(allHexes, hex);
    }

    public void CheckIfFoundNewLand(Hex hex)
    {
        if (foundNewLand == false)
        {
            if (CheckIfHexAroundHasLand(hex))
            {
                DialogManager.instance.ToggleNewLandEvent(true);
                foundNewLand = true;
            }
        }
    }

    public void CheckIfFirstTimeMakeLandfall(Hex hex)
    {
        if (firstTimeMakeLandfall == false && hex.HexType != HexType.Ocean)
        {
            DialogManager.instance.ToggleMakeLandfallEvent(true);
            firstTimeMakeLandfall = true;
        }
    }
}

