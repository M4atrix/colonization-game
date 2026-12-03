using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum UnitType
{
    Land,
    Naval
}

public enum UnitStatus
{
    None,
    OnBoard,
    Fortified,
    Clearing,
    Building,
    WorkInField,
    WorkInTown,
    Hidden,
    ToBoard
}

public class Unit : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    protected string unitName;
    public string UnitName { get { return unitName; } }

    [SerializeField]
    protected UnitType unitType;
    public UnitType UnitType { get { return unitType; } }

    [SerializeField]
    protected UnitStatus unitStatus;
    public UnitStatus UnitStatus { get { return unitStatus; } set { unitStatus = value; } }

    [SerializeField]
    protected int strength;
    public int Strength { get { return strength; } set { strength = value; } }

    [SerializeField]
    protected int movePoint;
    public int MovePoint { get { return movePoint; } set { movePoint = value; } }

    [SerializeField]
    protected int movePointMax;
    public int MovePointMax { get { return movePointMax; } }

    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [SerializeField]
    protected Hex targetHex;
    public Hex TargetHex { get { return targetHex; } set { targetHex = value; } }

    [SerializeField]
    protected Unit targetUnit;
    public Unit TargetUnit { get { return targetUnit; } set { targetUnit = value; } }

    [SerializeField]
    protected bool isMoving = false;
    public bool IsMoving { get { return isMoving; } set { isMoving = value; } }

    [SerializeField]
    protected bool visible = false;
    public bool Visible { get { return visible; } set { visible = value; } }

    [Header("Unit")]
    [SerializeField]
    protected SpriteRenderer unitSprite;
    public SpriteRenderer UnitSprite { get { return unitSprite; } }

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Status")]
    [SerializeField]
    protected SpriteRenderer statusSprite;
    public SpriteRenderer StatusSprite { get { return statusSprite; } }

    [Header("Status Sprites")]
    [SerializeField]
    private Sprite[] statusSpritesList;
    public Sprite[] StatusSpritesList { get { return statusSpritesList; } }

    [SerializeField]
    protected Hex destinationHex;
    public Hex DestinationHex { get { return destinationHex; } set { destinationHex = value; } }

    [SerializeField]
    protected GameManager gameMgr;

    [SerializeField]
    protected UIManager uiMgr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (isMoving == true)
        {
            MoveToHex();
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit && curHex != null && curHex.HasTown
                && curHex.Town != null && curHex.Town.Faction == gameMgr.PlayerFaction)
                gameMgr.SetupCurrentTown(curHex.Town);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (gameMgr == null)
            return;

        //Debug.Log("Mouse Click");
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (faction == gameMgr.PlayerFaction)
            {
                gameMgr.SelectPlayerUnit(this);
            }
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Unit cur = gameMgr.CurUnit;
            if (!gameMgr.PlayerTurn || cur == null || cur.Faction != gameMgr.PlayerFaction
                || !gameMgr.IsSelectableOnMap(cur) || cur.IsMoving)
                return;

            if (gameMgr.CheckIfHexIsAdjacent(gameMgr.CurUnit.CurHex, curHex))
            {
                if (faction == gameMgr.PlayerFaction)//same side unit
                    gameMgr.CurUnit.PrepareMoveToHex(curHex);
                else//diff side unit
                {
                    Debug.Log($"{gameMgr.CurUnit} Attacks {unitName}");

                    if (!gameMgr.CurUnit.CanAttack(this))
                        return;

                    if (faction.AtPeaceWithPlayer == false)//normal attack
                        gameMgr.CurUnit.AttackUnit(curHex, this);
                    else//declare war
                        gameMgr.ToAttackNationAtPeace(this);
                }
            }
        }
    }

    public void SetupPosition(Hex hex)
    {
        curHex = hex;
        curPos = hex.Pos;
    }

    public void ToggleBorder(bool flag, Color32 color)
    {
        borderSprite.gameObject.SetActive(flag);
        borderSprite.color = color;
    }

    public void ShowHideSprite(bool flag)
    {
        unitSprite.gameObject.SetActive(flag);
        flagSprite.gameObject.SetActive(flag);
    }

    public void SetUnitToFrontLayerOrder()
    {
        unitSprite.sortingOrder = 5;
        flagSprite.sortingOrder = 6;
    }

    public void SetUnitToNormalLayerOrder()
    {
        unitSprite.sortingOrder = 2;
        flagSprite.sortingOrder = 3;
    }

    // A unit may always spend its whole turn to enter a costly hex (forest, hills,
    // mountains) - otherwise colonists could get permanently stuck.
    public bool HasEnoughMoves(Hex target)
    {
        if (target == null || movePoint <= 0) return false;
        return target.MoveCost <= movePoint || movePoint == movePointMax;
    }

    // Land units fight on land, ships fight ships.
    public bool CanAttack(Unit defender)
    {
        if (defender == null || defender.CurHex == null || curHex == null || movePoint <= 0) return false;
        if (defender.Faction == faction) return false;
        // Colonists working fields/buildings or sitting aboard a ship are not field targets.
        if (defender.UnitStatus == UnitStatus.WorkInField || defender.UnitStatus == UnitStatus.WorkInTown
            || defender.UnitStatus == UnitStatus.OnBoard || defender.UnitStatus == UnitStatus.Hidden) return false;
        bool targetOnWater = defender.CurHex.HexType == HexType.Ocean;
        if (unitType == UnitType.Land && (targetOnWater || defender.UnitType == UnitType.Naval)) return false;
        if (unitType == UnitType.Naval && defender.UnitType != UnitType.Naval) return false;
        if (unitType == UnitType.Land && unitStatus == UnitStatus.OnBoard) return false;
        return true;
    }

    public virtual void PrepareMoveToHex(Hex target) //Begin to move by RC or AI auto movement
    {
        //Debug.Log($"MoveCost-{target.MoveCost}");
        //Debug.Log($"UnitMovementP-{movePoint}");

        if (target == null || curHex == null || isMoving || !HasEnoughMoves(target))
            return;

        // Units cannot walk into another faction's colony or village.
        if (target.HasTown && target.Town != null && target.Town.Faction != faction)
            return;

        isMoving = true;
        targetHex = target;
        //Debug.Log($"Target Pos:{targetHex.transform.position.x},{targetHex.transform.position.y}");

        if (faction == gameMgr.PlayerFaction)
            gameMgr.LeaveSeenFogAroundUnit(this);

        gameMgr.ShowOtherLandUnits(this);
    }

    public virtual void StayOnHex(Hex targetHex)
    {
        //Old Hex
        curHex.UnitsInHex.Remove(this);

        isMoving = false;
        curHex = targetHex;
        targetHex = null;
        transform.position = curHex.transform.position; //confirm position to match this hex

        //New Hex
        curHex.UnitsInHex.Add(this);

        if (faction == gameMgr.PlayerFaction)
        {
            gameMgr.ClearDarkFogAroundUnit(this);
            ToggleBorder(true, Color.green);
        }
        gameMgr.HideOtherLandUnits(this);
    }

    private void MoveToHex()
    {
        ToggleBorder(false, Color.green);
        //Debug.Log($"CurPos-{curPos.x}:{curPos.y}");
        //Debug.Log(targetHex);

        transform.position = Vector2.MoveTowards(curPos, targetHex.transform.position, 4 * Time.deltaTime);
        curPos = transform.position;

        if (curPos == targetHex.Pos) //Reach Destination
        {
            movePoint = Mathf.Max(0, movePoint - targetHex.MoveCost);
            StayOnHex(targetHex);

            if (faction == gameMgr.PlayerFaction)
                gameMgr.ClearDarkFogAroundEveryUnit(faction);
        }
    }

    public void AttackUnit(Hex target, Unit defender) //Begin to Attack
    {
        //Debug.Log($"MoveCost-{target.MoveCost}");
        //Debug.Log($"UnitMovementP-{movePoint}");
        //Debug.Log("Attack");

        if (!CanAttack(defender))
            return;

        //isMoving = true;
        targetHex = target;
        targetUnit = defender;
        //Debug.Log($"Target Pos:{targetHex.transform.position.x},{targetHex.transform.position.y}");

        //Attack Animation

        gameMgr.StartCombat(this, defender);
    }

    public void ChangeStatusIcon()
    {
        if (statusSprite == null)
            return;

        switch (unitStatus)
        {
            case UnitStatus.Clearing:
                statusSprite.gameObject.SetActive(true);
                statusSprite.sprite = statusSpritesList[0];
                break;
            case UnitStatus.Building:
                statusSprite.gameObject.SetActive(true);
                statusSprite.sprite = statusSpritesList[1];
                break;
            default:
                statusSprite.gameObject.SetActive(false);
                statusSprite.sprite = null;
                break;
        }
    }

    public void CheckMoveToDestination()
    {
        if (destinationHex == null)
            return;

        Hex nextHex = null;

        //Find destination hex

        //Debug.Log($"dest:{destinationHex.X}, {destinationHex.Y}");
        nextHex = HexCalculator.FindNextHexToGo(this, CurHex, destinationHex, gameMgr.AllHexes);

        if (nextHex == null)
        {
            // Arrived, or blocked even with a full turn of moves: give up the order so
            // the unit is not frozen forever (AI ships used to get stuck at the coast).
            if (curHex == destinationHex || movePoint == movePointMax)
                destinationHex = null;
            return;
        }

        PrepareMoveToHex(nextHex);
    }

    public void SetUnitDestination(Hex hex)
    {
        destinationHex = hex;
    }
}
