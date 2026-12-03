using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class TerrainSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private Hex hex;
    public Hex Hex { get { return hex; } }

    [SerializeField]
    private Image terrainImage;

    [SerializeField]
    private Image forestImage;

    [SerializeField]
    private Image townImage;

    [SerializeField]
    private Transform yieldParent;

    [SerializeField]
    private Transform laborParent;
    public Transform LaborParent { get { return laborParent; } }

    //0-food, 1-sugar, 2-tobacco 3-cotton 4-fur 5-lumber 6-ore 7-silver
    [SerializeField]
    private int[] normalYield = new int[8];
    public int[] NormalYield { get { return normalYield; } set { normalYield = value; } }

    [SerializeField]
    private int[] actualYield = new int[8]; //Actual Yield labor is currently working
    public int[] ActualYield { get { return actualYield; } set { actualYield = value; } }

    [SerializeField]
    private bool centerHex;

    [SerializeField]
    private TMP_Text yieldText;

    [SerializeField]
    private List<GameObject> yieldIconList = new List<GameObject>();
    public List<GameObject> YieldIconList { get { return yieldIconList; } set { yieldIconList = value; } }

    [SerializeField]
    private GameManager gameMgr;
    [SerializeField]
    private UIManager uiMgr;

    void Awake()
    {
        gameMgr = GameManager.instance;
        uiMgr = UIManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (hex == null || centerHex || hex.Labor != null || hex.HasTown)
            return;

        GameObject unitObj = eventData.pointerDrag;
        UnitDrag unitDrag = unitObj == null ? null : unitObj.GetComponent<UnitDrag>();

        if (unitDrag == null || unitDrag.LandUnit == null)
            return;

        // Land owned by an unfriendly unit cannot be worked.
        Unit occupant = HexCalculator.CheckIfThisHexHasOtherFactionUnit(hex, unitDrag.LandUnit.Faction);
        if (occupant != null)
            return;

        unitDrag.QuitOldTerrainSlot(); //old slot remove this labor
        unitDrag.WorkAtNewTerrainSlot(this); //this slot is remembered in this labor

        unitDrag.IconParent = laborParent;
        unitObj.transform.position = laborParent.position;

        unitDrag.LandUnit.UnitStatus = UnitStatus.WorkInField;
        hex.Labor = unitDrag.LandUnit;

        uiMgr.SelectProfession(this);
    }

    public void HexSlotInit(Hex hexData)
    {
        forestImage.gameObject.SetActive(false);
        townImage.gameObject.SetActive(false);

        // Colonies on the map edge have fewer than 6 neighbours: the slot must not keep
        // showing (and letting units work) the hex of the previously opened colony.
        hex = hexData;
        terrainImage.enabled = hexData != null;
        if (hexData == null)
        {
            yieldText.gameObject.SetActive(false);
            return;
        }

        {
            terrainImage.sprite = hex.TerrainSprite.sprite;
            SetupNormalYield();

            if (hex.HasForest)
            {
                forestImage.sprite = hex.ForestSprite.sprite;
                forestImage.gameObject.SetActive(true);
            }

            if (hex.HasTown)
            {
                townImage.sprite = hex.Town.TownSprite.sprite;
                townImage.gameObject.SetActive(true);
            }
        }
    }

    public GameObject GenerateYieldIcon(int i)
    {
        GameObject yieldObj = Instantiate(uiMgr.YieldIconPrefab, yieldParent);
        Image iconImg = yieldObj.GetComponent<Image>();

        iconImg.sprite = gameMgr.ProductData[i].icons[0];

        if (i == 0)
        {
            if (hex.HexType == HexType.Ocean)
                iconImg.sprite = gameMgr.ProductData[0].icons[1];
            else
                iconImg.sprite = gameMgr.ProductData[0].icons[0];
        }

        return yieldObj;
    }

    public void GenerateYieldIcons(int id)
    {
        yieldText.text = actualYield[id].ToString();
        yieldText.gameObject.SetActive(true);

        for (int i = 0; i < actualYield[id]; i++)
        {
            GameObject iconobj = GenerateYieldIcon(id);
            yieldIconList.Add(iconobj);
        }
        uiMgr.SetupParentSpacing(actualYield[id], yieldParent, 64, 250);
    }

    public void AdjustActualYield()
    {
        ConvertNormalToActualYield(hex.YieldID);

        //generate all yield icons in one hex
        GenerateYieldIcons(hex.YieldID);
    }

    private void Accumulate()
    {
        //accumulate actual yield to total production
        gameMgr.CurTown.TotalYieldThisTurn[hex.YieldID] += actualYield[hex.YieldID];
    }

    public void ReduceTownYield()
    {
        if (hex.YieldID != -1)
        {
            gameMgr.CurTown.TotalYieldThisTurn[hex.YieldID] -= actualYield[hex.YieldID];
            actualYield[hex.YieldID] = 0;
        }
    }

    public void RemoveYieldIcons()
    {
        foreach (GameObject obj in yieldIconList)
        {
            Destroy(obj);
        }
        yieldIconList.Clear();
        yieldText.gameObject.SetActive(false);

        if (hex != null && hex.YieldID == 0)
            uiMgr.UpdateTotalFoodIcons();
    }

    private void SetupNormalYield()
    {
        for (int i = 0; i < 8; i++)
        {
            normalYield[i] = hex.ResourceYield[i];

            if (i == 4 || i == 5) //Fur or Lumber
            {
                if (!hex.HasForest)
                    normalYield[i] = 0;
            }
            else //Agriculture
            {
                if (hex.HasForest)
                    normalYield[i] -= 2; //Reduce agriculture
            }

            if (hex.HasTown)
                normalYield[i] = Mathf.CeilToInt(normalYield[i] / 2f);

            if (normalYield[i] < 0)
                normalYield[i] = 0;
        }
    }

    public void SelectYield(int i)
    {
        hex.YieldID = i;
        AdjustActualYield();
        Accumulate();
    }

    public void ConvertNormalToActualYield(int id)
    {
        if (hex.YieldID == -1)
            return;

        //Formula to Adjust NormalYield *
        int result = gameMgr.GetIfProductIDDoubledFromExpert(hex);

        if (result == id)
            actualYield[id] = normalYield[id] * 2;
        else
            //convert normal Yield to actual yield
            actualYield[id] = normalYield[id];
    }
}
