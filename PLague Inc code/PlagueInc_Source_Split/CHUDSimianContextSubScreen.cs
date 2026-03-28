// Extracted from Monolith
public class CHUDSimianContextSubScreen : CHUDContextSubScreen
{
	[Header("Percentage Bars")]
	public HudBarObject secondBar;

	public HudBarObject apeBar;

	private HudBarObject currentApeBar;

	[Header("Text")]
	public HudTextObject secondText;

	public HudTextObject apeText;

	[Header("Pre/Post Intelligent Apes Anchors")]
	public GameObject firstParent;

	public GameObject secondParent;

	[Header("Toggles")]
	public GameObject togglesParent;

	public GameObject apeToggleParent;

	public GameObject humanToggleParent;

	public UIImageButton apeToggle;

	public UIImageButton humanToggle;

	public UILabel apeToggleKey;

	[Header("Tweens")]
	public TweenAlpha apeFlashTween;

	public TweenAlpha humanFlashTween;

	private HudTextObject currentApeText;

	private int apeEscapeFlag;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(apeToggle.onClick, ApeToggle);
		EventDelegate.Add(humanToggle.onClick, HumanToggle);
		CActionManager.instance.AddListener("INPUT_APE_TOGGLE", SetHumanApeToggle, base.gameObject);
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			CheckAbilities();
			return;
		}
		StopAllCoroutines();
		apeFlashTween.gameObject.SetActive(value: false);
		apeFlashTween.Reset();
		humanFlashTween.gameObject.SetActive(value: false);
		humanFlashTween.Reset();
	}

	public override void Setup()
	{
		base.Setup();
		currentApeBar = apeBar;
		currentApeText = apeText;
		apeEscapeFlag = 0;
		SetApeUIVisible(active: false, force: true);
		UpdateApeState();
		firstParent.SetActive(value: true);
		secondParent.SetActive(value: false);
	}

	public override void Refresh()
	{
		if (mpDisease != null)
		{
			SetApeUIVisible(mpDisease.apeEscapeFlag > 0);
		}
		apeToggleKey.text = CActionManager.FriendlyName(CActionManager.instance.ActionGetKey("INPUT_APE_TOGGLE"));
		base.Refresh();
	}

	private void ApeToggle()
	{
		CInterfaceManager.instance.TabMode = EHudTabMode.APES;
		if (hudScreen.HudInterfaceMode == EHudMode.Normal)
		{
			CInterfaceManager.instance.SetHighlightMode(Disease.EDiseaseType.SIMIAN_FLU);
			CInterfaceManager.instance.SetCountryHighlights();
		}
		UpdateApeState();
		Refresh();
	}

	private void HumanToggle()
	{
		CInterfaceManager.instance.TabMode = EHudTabMode.NORMAL;
		if (hudScreen.HudInterfaceMode == EHudMode.Normal)
		{
			CInterfaceManager.instance.SetHighlightMode(null);
			CInterfaceManager.instance.SetCountryHighlights();
		}
		UpdateApeState();
		Refresh();
	}

	private void SetHumanApeToggle(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && apeEscapeFlag == 1)
		{
			if (CInterfaceManager.instance.TabMode == EHudTabMode.APES)
			{
				HumanToggle();
			}
			else
			{
				ApeToggle();
			}
		}
	}

	private void UpdateApeState()
	{
		bool flag = CInterfaceManager.instance.TabMode == EHudTabMode.APES;
		if (base.gameObject.activeSelf)
		{
			StopAllCoroutines();
			humanFlashTween.Reset(allowReverse: false);
			apeFlashTween.Reset(allowReverse: false);
			if (flag)
			{
				humanFlashTween.gameObject.SetActive(value: false);
				apeFlashTween.gameObject.SetActive(value: true);
				apeFlashTween.PlayForward();
				if (base.gameObject.activeInHierarchy)
				{
					StartCoroutine(StopFlash(apeFlashTween));
				}
			}
			else
			{
				apeFlashTween.gameObject.SetActive(value: false);
				humanFlashTween.gameObject.SetActive(value: true);
				humanFlashTween.PlayForward();
				if (base.gameObject.activeInHierarchy)
				{
					StartCoroutine(StopFlash(humanFlashTween));
				}
			}
			Refresh();
		}
		apeToggleParent.SetActive(!flag);
		humanToggleParent.SetActive(flag);
		currentApeText.gameObject.SetActive(flag);
		currentHumanText.gameObject.SetActive(!flag);
	}

	private IEnumerator StopFlash(TweenAlpha tween)
	{
		yield return new WaitForSeconds(1f);
		tween.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (mpDisease != null && mpDisease.apeEscapeFlag != apeEscapeFlag)
		{
			apeEscapeFlag = mpDisease.apeEscapeFlag;
			Refresh();
		}
	}

	public override void CheckAbilities()
	{
		if (mpDisease.apeEscapeFlag > 0)
		{
			SetApeUIVisible(active: true, force: true);
			base.CheckAbilities();
		}
	}

	protected override void RefreshContextCountry()
	{
		base.RefreshContextCountry();
		if (CInterfaceManager.instance.TabMode == EHudTabMode.APES)
		{
			long apeInfectedPopulation = mpLocalDisease.apeInfectedPopulation;
			long apeDeadPopulation = mpLocalDisease.apeDeadPopulation;
			currentApeText.SetInfectedNumber(apeInfectedPopulation.ToString());
			currentApeText.SetDeadNumber(apeDeadPopulation.ToString());
		}
	}

	protected override void RefreshContextWorld()
	{
		base.RefreshContextWorld();
		if (CInterfaceManager.instance.TabMode == EHudTabMode.APES)
		{
			long currentTotalInfectedApes = mpDisease.GetCurrentTotalInfectedApes();
			long currentTotalDeadApes = mpDisease.GetCurrentTotalDeadApes();
			currentApeText.SetInfectedNumber(currentTotalInfectedApes.ToString());
			currentApeText.SetDeadNumber(currentTotalDeadApes.ToString());
		}
	}

	public void SetApeUIVisible(bool active, bool force = false)
	{
		if (!active && !force)
		{
			return;
		}
		if (!active)
		{
			apeToggleParent.SetActive(value: true);
			humanToggleParent.SetActive(value: false);
			if ((bool)CGameManager.game && CGameManager.game.CurrentGameState == IGame.GameState.InProgress)
			{
				SetBar();
			}
		}
		else
		{
			currentHumanBar = secondBar;
			currentHumanText = secondText;
			firstParent.SetActive(value: false);
			secondParent.SetActive(value: true);
			if (!force)
			{
				base.Refresh();
			}
		}
		togglesParent.SetActive(active);
	}

	protected override void SetBar()
	{
		currentHumanBar.Population = Population(global::Population.Type.Standard);
		currentApeBar.Population = Population(global::Population.Type.Simian);
	}
}
