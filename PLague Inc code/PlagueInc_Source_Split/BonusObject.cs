// Extracted from Monolith
public class BonusObject : ScaleObject
{
	public GameObject bonusParent;

	public Animator bonusAnimator;

	public float lifeMax = 6.25f;

	public float soundDelay = 0.2f;

	public string bubbleSoundFX;

	public string bubbleInteractFX;

	public string bubblePopFX;

	[HideInInspector]
	public BonusIcon.EBonusIconType type;

	[HideInInspector]
	public CountryView mpCountry;

	[HideInInspector]
	public BonusIcon mpBonus;

	internal bool mbUnclickable;

	internal bool mbHideTrigger;

	internal bool mbClicked;

	internal bool mbDieing;

	internal bool mbDead;

	internal bool mbBlocked;

	internal int bonusID;

	private float mfLifeCurrent;

	internal bool autoPop;

	internal Disease owner;

	public Collider bonusCollider;

	public bool startHide;

	public bool hide;

	public bool initialised;

	public bool hovered;

	public bool isVisible = true;

	private Renderer[] renderers;

	public bool HasBeenClicked => mbClicked;

	private void Awake()
	{
		renderers = GetComponentsInChildren<Renderer>();
	}

	private bool RecheckPos(Vector3 pos)
	{
		if (pos.y > 7.3f || pos.x > 18f || pos.x < -18f)
		{
			return true;
		}
		if ((CGameManager.gameType == IGame.GameType.VersusMP || CGameManager.gameType == IGame.GameType.CoopMP) && pos.y > 6f && pos.x > -8f && pos.x < 8f)
		{
			return true;
		}
		return false;
	}

	public void Initialise(BonusIcon bonus, CountryView country, Vector3? startPos = null)
	{
		initialised = true;
		bonusParent.SetActive(value: true);
		mbUnclickable = false;
		mbHideTrigger = false;
		mbClicked = false;
		mbDieing = false;
		mbDead = false;
		mbBlocked = false;
		mfLifeCurrent = 0f;
		lifeMax = bonus.showTime + 1.25f;
		autoPop = false;
		type = bonus.type;
		bonusID = bonus.id;
		mpBonus = bonus;
		mpCountry = country;
		Vector3 vector = ((!startPos.HasValue) ? mpCountry.GetRandomPositionInsideCountry() : startPos.Value);
		int num = 0;
		while (RecheckPos(vector) && num < 100)
		{
			vector = mpCountry.GetRandomPositionInsideCountry();
			num++;
		}
		base.transform.position = vector;
		bonus.position = vector - country.transform.position;
		if (!hide)
		{
			if (!startHide)
			{
				bonusAnimator.SetTrigger("Restart");
			}
			StartCoroutine(PlaySFX(bubbleSoundFX));
		}
		if (bonusCollider == null)
		{
			bonusCollider = GetComponent<Collider>();
		}
	}

	private void Update()
	{
		IGame game = CGameManager.game;
		if (game == null || game.CurrentGameState == IGame.GameState.EndGame)
		{
			return;
		}
		mfLifeCurrent += game.DeltaGameTime;
		if (autoPop)
		{
			if (mfLifeCurrent > 1f && !mbClicked && !mbDieing && !mpBonus.disableAutoHide)
			{
				autoPop = false;
				CInterfaceManager.instance.RegisterBubbleClick(this);
				game.ClickBonusIcon(mpBonus);
				mbClicked = true;
			}
		}
		else if (mfLifeCurrent > lifeMax && !mbHideTrigger && !mbDieing && !mbClicked && lifeMax != 0f && !mpBonus.disableAutoHide)
		{
			mbHideTrigger = true;
			game.StartHideBonusIcon(mpBonus);
		}
	}

	public bool IsEnding()
	{
		return mbClicked || mbDieing;
	}

	public void DoHide()
	{
		if (!initialised)
		{
			startHide = true;
			return;
		}
		mbDieing = true;
		bonusAnimator.SetBool("Dead", value: true);
	}

	public void DoHideImmediate()
	{
		if (!initialised)
		{
			hide = true;
			return;
		}
		mbUnclickable = true;
		DoHide();
		if (!isVisible)
		{
			lifeMax = 6.25f;
			CInterfaceManager.instance.RecycleObject(base.gameObject);
		}
	}

	private void OnMouseOver()
	{
		if (CGameManager.game.CurrentGameState == IGame.GameState.EndGame)
		{
			return;
		}
		bool flag = CUIManager.instance.IsHovering();
		if (!mbClicked && !mbUnclickable && !flag)
		{
			hovered = true;
		}
		if (!mbClicked && !mbDieing && !mbUnclickable && !flag)
		{
			bonusAnimator.SetBool("Hover", value: true);
			if (type == BonusIcon.EBonusIconType.COUNTRY_SELECT)
			{
				CCountrySelect.instance.SetBonusDNA(mpCountry);
			}
		}
	}

	private void OnMouseExit()
	{
		bonusAnimator.SetBool("Hover", value: false);
		hovered = false;
	}

	public void OnMouseDown()
	{
		if (!CInterfaceManager.instance.CanClickBubble() || mbUnclickable || mbBlocked || CUIManager.instance.IsHovering() || mbClicked || mbDead || !isVisible || CGameManager.game.CurrentGameState == IGame.GameState.EndGame || (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("15A")))
		{
			return;
		}
		mbBlocked = type != BonusIcon.EBonusIconType.NUKE;
		if (!string.IsNullOrEmpty(bubbleInteractFX))
		{
			CSoundManager.instance.PlaySFX(bubbleInteractFX);
		}
		if (type == BonusIcon.EBonusIconType.COUNTRY_SELECT)
		{
			DoBubblePop(CNetworkManager.network.LocalPlayerInfo.disease);
			CCountrySelect.instance.CountrySelected(mpCountry, base.transform.position);
			if (TutorialSystem.IsModuleActive("2A"))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
		}
		else
		{
			if (type == BonusIcon.EBonusIconType.NEURAX || type == BonusIcon.EBonusIconType.NECROA)
			{
				bonusCollider.enabled = false;
				bonusAnimator.SetTrigger("Pulse");
				bonusAnimator.speed = 1f;
			}
			if (type == BonusIcon.EBonusIconType.NUKE)
			{
				CInterfaceManager.instance.nukeBubble = this;
			}
			else
			{
				DoBubblePop(CNetworkManager.network.LocalPlayerInfo.disease, type != BonusIcon.EBonusIconType.NEURAX);
			}
			CInterfaceManager.instance.RegisterBubbleClick(this);
			CGameManager.game.ClickBonusIcon(mpBonus);
		}
		CInterfaceManager.instance.mbBubbleClick = true;
	}

	private void DeathCallback()
	{
		if (CGameManager.game != null && !mbClicked)
		{
			CGameManager.game.HideBonusIcon(mpBonus);
			if (mpBonus.type == BonusIcon.EBonusIconType.NEXUS_FOUND)
			{
				CInterfaceManager.instance.DestroyNexus(mpCountry.GetCountry());
			}
		}
		mfLifeCurrent = 0f;
		mbClicked = false;
		mbDieing = false;
		mbDead = true;
		StartCoroutine(Recycle());
	}

	private IEnumerator Recycle()
	{
		yield return null;
		CInterfaceManager.instance.RecycleObject(base.gameObject);
	}

	public static BonusObject CreateBonus(BonusIcon.EBonusIconType type, Disease owner)
	{
		BonusObject bonusObject = UnityEngine.Object.Instantiate(CInterfaceManager.instance.GetBonusTemplate(type, CNetworkManager.network.LocalPlayerInfo.disease == owner));
		bonusObject.transform.parent = CInterfaceManager.instance.transform;
		bonusObject.owner = owner;
		bonusObject.lifeMax = 6.25f;
		return bonusObject;
	}

	public void ForgetBubbleClick()
	{
		if (isVisible)
		{
			bonusCollider.enabled = true;
		}
		if (mbDieing)
		{
			bonusAnimator.speed = Mathf.Clamp01(CGameManager.game.ActualSpeed);
			bonusAnimator.SetTrigger("ReDead");
		}
		else
		{
			bonusAnimator.SetTrigger("ReIdle");
		}
		mbBlocked = false;
	}

	public void DoBubblePop(Disease clicker = null, bool isPlaySound = true)
	{
		if (clicker != null)
		{
			clicker.bubblesPopped += 1f;
		}
		else
		{
			owner.bubblesPopped += 1f;
		}
		GetComponent<Collider>().enabled = false;
		bonusAnimator.speed = 1f;
		mbClicked = true;
		bonusAnimator.SetBool((clicker != null && owner != null && clicker != owner) ? "Clicked_MP" : "Clicked", mbClicked);
		if (isPlaySound)
		{
			StartCoroutine(PlaySFX(bubblePopFX));
		}
	}

	private IEnumerator PlaySFX(string bubbleSound)
	{
		yield return new WaitForSeconds(soundDelay);
		if (isVisible)
		{
			CSoundManager.instance.PlaySFX(bubbleSound);
		}
	}

	public void SetVisible(bool b)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].enabled = b;
		}
		bonusCollider.enabled = b;
		isVisible = b;
	}

	public void SetUnclickable(bool b)
	{
		mbUnclickable = b;
	}
}
