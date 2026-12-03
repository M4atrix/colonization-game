using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    void Awake(){ApplyPortraitLayout();}

    public void ApplyPortraitLayout()
    {
        if(charImage==null || notiText==null)return;
        // Separate portrait, message and choices instead of placing art over
        // the instructor's differently sized notification panels.
        Place((RectTransform)transform,null,0,0,1200,620);
        Place(charImage.rectTransform,transform,-420,0,280,500);
        charImage.preserveAspect=true;charImage.raycastTarget=false;
        Place(notiText.rectTransform,transform,170,100,760,340);
        notiText.enableAutoSizing=true;notiText.fontSizeMin=22;notiText.fontSizeMax=34;
        notiText.alignment=TextAlignmentOptions.TopLeft;notiText.raycastTarget=false;
        LayoutChoice(btnYes,-130);LayoutChoice(btnNo,-225);LayoutChoice(btnOkay,-190);
        // Opaque panel so the map no longer shows through the message text.
        var panel=GetComponent<Image>();
        if(panel!=null){panel.color=new Color(UIPolish.Ink.r,UIPolish.Ink.g,UIPolish.Ink.b,1f);Frame(gameObject,.7f);}
        // The old text/answer backgrounds no longer line up with the new regions.
        foreach(var name in new[]{"NotiPanel","AnswerPanel"})
        {
            var old=transform.Find(name);
            if(old!=null&&old.TryGetComponent(out Image oldImage))oldImage.enabled=false;
        }
    }
    static void Frame(GameObject go,float alpha)
    {
        if(!go.TryGetComponent(out Outline o))o=go.AddComponent<Outline>();
        o.effectColor=new Color(UIPolish.Gold.r,UIPolish.Gold.g,UIPolish.Gold.b,alpha);o.effectDistance=new Vector2(2,-2);
    }
    void LayoutChoice(Button button,float y)
    {
        if(button==null)return;
        Place((RectTransform)button.transform,transform,170,y,760,75);
        // Replies looked like plain text; give them a visible button body.
        var body=button.GetComponent<Image>();
        if(body!=null){body.color=UIPolish.InkLight;Frame(button.gameObject,.85f);}
        foreach(var label in button.GetComponentsInChildren<TMP_Text>(true))
        {
            var r=label.rectTransform;r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;
            r.offsetMin=new Vector2(12,6);r.offsetMax=new Vector2(-12,-6);
            label.enableAutoSizing=true;label.fontSizeMin=20;label.fontSizeMax=30;
            label.alignment=TextAlignmentOptions.Center;label.raycastTarget=false;
        }
    }
    static void Place(RectTransform rect,Transform parent,float x,float y,float width,float height)
    {
        if(parent!=null)rect.SetParent(parent,false);
        rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
        rect.anchoredPosition=new Vector2(x,y);rect.sizeDelta=new Vector2(width,height);
        rect.localScale=Vector3.one;rect.SetAsLastSibling();
    }
    [SerializeField]
    private TMP_Text notiText;
    public TMP_Text NotiText { get { return notiText; } set { notiText = value; } }

    [SerializeField]
    private TMP_Text yesText;

    [SerializeField]
    private TMP_Text noText;

    [SerializeField]
    private Button btnYes;

    [SerializeField]
    private Button btnNo;

    [SerializeField]
    private Button btnOkay;

    [SerializeField]
    private TMP_Text okayText;

    [SerializeField]
    private Image charImage;

    [Header("Combat Dialog")]

    //Attacker
    [SerializeField]
    private Image attackerFactionImage;

    [SerializeField]
    private Image[] attackerImage;

    [SerializeField]
    private TMP_Text[] attackerNameText;

    [SerializeField]
    private TMP_Text[] attackerStrText;

    //Defender
    [SerializeField]
    private Image defenderFactionImage;

    [SerializeField]
    private Image[] defenderImage;

    [SerializeField]
    private TMP_Text[] defenderNameText;

    [SerializeField]
    private TMP_Text[] defenderStrText;

    private DialogManager dialogMgr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogMgr = DialogManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetOkayAction(UnityEngine.Events.UnityAction action)
    {
        if (btnOkay == null) return;
        btnOkay.onClick.RemoveAllListeners();
        if (action != null) btnOkay.onClick.AddListener(action);
    }

    public void DialogGoToEuropeInit(DialogData data)
    {
        if (notiText != null)
            notiText.text = data.question;

        if (yesText != null)
            yesText.text = data.answers[0];

        if (noText != null)
            noText.text = data.answers[1];

        // The naval dialog is shared with naval combat reports, which hide Yes/No.
        // Without re-enabling them the "Sail to Europe?" question had no answer buttons.
        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void DialogCombatAnalysisInit(Unit attacker, Unit defender)
    {
        //Debug.Log(attackerFactionImage);
        float a = GameManager.GetCombatStrength(attacker, false);
        float d = GameManager.GetCombatStrength(defender, true);
        int chance = Mathf.RoundToInt(GameManager.GetWinChance(attacker, defender) * 100f);

        attackerFactionImage.sprite = attacker.Faction.ShieldIcon;
        attackerImage[0].sprite = attacker.UnitSprite.sprite;
        attackerNameText[0].text = attacker.UnitName;
        attackerStrText[0].text = $"{a:0.#}  ({chance}%)";

        defenderFactionImage.sprite = defender.Faction.ShieldIcon;
        defenderImage[0].sprite = defender.UnitSprite.sprite;
        defenderNameText[0].text = defender.UnitName;
        defenderStrText[0].text = d > defender.Strength ? $"{d:0.#} (+terrain)" : $"{d:0.#}";
    }

    public void DialogCombatResultInit(Unit winner, Unit loser)
    {
        if (notiText != null)
            notiText.text =
                ($"<color=yellow>{winner.Faction.Nation} {winner.UnitName}</color> defeats " +
                $"<color=yellow>{loser.Faction.Nation} {loser.UnitName}</color> ");

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            // Close *this* dialog (naval/scout reports used to close the army dialog instead).
            SetOkayAction(() => gameObject.SetActive(false));
        }
    }

    public void DialogFactionIntroInit(Faction faction)
    {
        if (charImage != null && faction.LeaderSprite != null)
            charImage.sprite = faction.LeaderSprite;

        if (notiText != null)
        {
            if (faction.IsEuropean)
                notiText.text =
                    ($"Greetings and welcome to <color=yellow>New {faction.Nation}</color>. " +
                    $"We have justly claimed all of this land in the name of King of " +
                    $"<color=yellow>{faction.Nation}</color>. Please do not interfere with us. " +
                    $"We propose a <color=yellow>peace treaty</color>. Do you agree?");
            else
                notiText.text =
                    ($"The <color=yellow>{faction.Nation}</color> tribe welcomes you." +
                    $"To celebrate our friendship, we generously offer you " +
                    $"the land you now occupy as a gift. Will you accept our treaty " +
                    $"and live with us in peace as brothers?");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void ShowNotiText(string s)
    {
        notiText.text = s;

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void ThisMeansWar(Faction faction)
    {
        if (notiText != null)
        {
            if (faction.IsEuropean)
                notiText.text =
                    ($"This means you are at war with <color=yellow>{faction.Nation}</color> already. " +
                    $"See you on the battlefield!");
            else
                notiText.text =
                    ($"My tribe, <color=yellow>{faction.Nation}</color> tribe will kill all of you. " +
                    $"Prepare to Die!!!");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            // Refusing a treaty just closes the dialog; it used to fire an attack at
            // whatever stale target was remembered from an earlier war declaration.
            SetOkayAction(null);
        }
    }

    public void ToDeclareWarQuestion(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"We are currently at peace with <color=yellow>{faction.Nation}</color>. " +
                $"Do you really want to attack?");
        }

        if (yesText != null)
            yesText.text = ($"Yes, let's declare WAR on them!!!");

        if (noText != null)
            noText.text = ($"No, call off the attack.");

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void YouHaveDeclaredWarByAttack(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"You are now at war with <color=yellow>{faction.Nation}</color>.");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void PriceInEuropeChange(string productName, string newPrice)
    {
        if (notiText != null)
        {
            notiText.text = 
                $"<color=yellow>{productName}</color> price in Europe changes to <color=yellow>{newPrice}</color>.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleTradeDialog(false));
        }
    }

    public void NotifyAboutImmigrantsWaiting(string unitName)
    {
        if (notiText != null)
        {
            notiText.text =
                $"Due to religious unrest, <color=yellow>{unitName}</color> wants to immigrate to the new world. " +
                $"They are waiting at your Europe home port. Press <color=yellow>E</color>.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleReligiousDialog(false));
        }
    }

    public void NotifyAboutMakingLandFall()
    {
        if (notiText != null)
        {
            notiText.text =
                $"Press <color=yellow>Tab</color> to select other <color=yellow>Land Units</color>. " +
                $"Then right click on land to make landfall.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
        }
    }

    public void NotifyAboutBuildingSettlement()
    {
        if (notiText != null)
        {
            notiText.text =
                $"Find a suitable clear land and press <color=yellow>B</color> to build a settlement. " +
                $"You can press <color=yellow>P</color> to cut trees.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleColonyDialog(false));
        }
    }
}
