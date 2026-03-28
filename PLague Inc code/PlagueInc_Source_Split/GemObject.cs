// Extracted from Monolith
public class GemObject : ScaleObject
{
	public Animator gemAnimator;

	public string gemSoundFX;

	public string gemInteractFX;

	public string gemPlaceFX;

	public string gemExpireFX;

	public ParticleSystem spawnParticles;

	public Renderer cooldown;

	private Material cooldownMaterial;

	public GameObject fxIncreaseObj;

	public GameObject fxDecreaseObj;

	public GameObject gemFillShatteredObj;

	public GameObject gemFillObj;

	public GameObject icon_Biohazard;

	public GameObject icon_NoBiohazard;

	public GameObject icon_Visibility;

	[HideInInspector]
	public CountryView mpCountry;

	[HideInInspector]
	public GemEffect gemEffect;

	internal bool mbUnclickable;

	internal bool mbClicked;

	internal bool mbBlocked;

	internal int gemID;

	internal int lifetime;

	internal bool isMine;

	public Collider gemCollider;

	public bool initialised;

	private bool isVisible = true;

	private Renderer[] renderers;

	public Vector3 currentPosition;

	private void Awake()
	{
		renderers = GetComponentsInChildren<Renderer>();
	}

	public void Initialise(GemEffect gem, CountryView country, bool isMine, Vector3? startPos = null)
	{
		initialised = true;
		mbUnclickable = false;
		mbBlocked = false;
		gemID = gem.id;
		gemEffect = gem;
		lifetime = gemEffect.lifeTime;
		mpCountry = country;
		this.isMine = isMine;
		Vector3 position = ((!startPos.HasValue) ? mpCountry.GetRandomPositionInsideCountry() : startPos.Value);
		if (position.y > 7.3f)
		{
			position.y = 7.3f;
		}
		position.x = Mathf.Clamp(position.x, -16.5f, 17.5f);
		base.transform.position = position;
		currentPosition = position;
		if (isMine && !string.IsNullOrEmpty(gemSoundFX) && CSoundManager.instance != null)
		{
			CSoundManager.instance.PlaySFX(gemSoundFX);
		}
		if (gemCollider == null)
		{
			gemCollider = GetComponent<Collider>();
		}
		cooldownMaterial = cooldown.material;
		cooldown.material = cooldownMaterial;
	}

	private void Update()
	{
		if (gemEffect != null)
		{
			float t = (float)gemEffect.lifeTime / (float)lifetime;
			cooldownMaterial.SetFloat("_MinAngle", Mathf.Lerp(6.3f, 1E-05f, t));
			return;
		}
		if (cooldownMaterial == null)
		{
			cooldownMaterial = cooldown.material;
			cooldown.material = cooldownMaterial;
		}
		cooldownMaterial.SetFloat("_MinAngle", Mathf.Lerp(0.0001f, 6.3f, 0.25f));
	}

	private void OnMouseOver()
	{
		if (!mbClicked && !mbUnclickable && !CUIManager.instance.IsHovering())
		{
			gemAnimator.SetBool("Hover", value: true);
		}
	}

	private void OnMouseExit()
	{
		gemAnimator.SetBool("Hover", value: false);
	}

	private void OnMouseDown()
	{
		if ((!(CInterfaceManager.instance != null) || CInterfaceManager.instance.CanClickBubble()) && !mbUnclickable && !mbBlocked && !CUIManager.instance.IsHovering() && isVisible)
		{
			mbBlocked = true;
			if (isMine && !string.IsNullOrEmpty(gemInteractFX) && CSoundManager.instance != null)
			{
				CSoundManager.instance.PlaySFX(gemInteractFX);
			}
			if (CInterfaceManager.instance != null)
			{
				CInterfaceManager.instance.mbBubbleClick = true;
			}
			gemAnimator.SetBool("Clicked", value: true);
			CInterfaceManager.instance.DoGemClick(this);
			CInterfaceManager.instance.mpTargetBubbleStart = mpCountry;
		}
	}

	public void SetVisible(bool isVisible)
	{
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].enabled = isVisible;
		}
		gemCollider.enabled = isVisible;
		this.isVisible = isVisible;
	}

	internal void Expire()
	{
		StartCoroutine(DoExpire());
	}

	private IEnumerator DoExpire()
	{
		if (mbBlocked)
		{
			CHUDScreen.instance.Default();
		}
		gemAnimator.SetBool("Times_up", value: true);
		mbBlocked = true;
		yield return new WaitForSeconds(6f);
		UnityEngine.Object.Destroy(base.gameObject);
		CInterfaceManager.instance.RemoveScaleObject(this);
	}

	private void OnDestroy()
	{
		if (cooldownMaterial != null)
		{
			UnityEngine.Object.Destroy(cooldownMaterial);
		}
	}

	internal void CancelMove(Vector3? pos = null)
	{
		StartCoroutine(DoCancel(pos));
	}

	private IEnumerator DoCancel(Vector3? pos = null)
	{
		gemAnimator.SetBool("Clicked", value: false);
		gemAnimator.SetBool("Placed", value: true);
		mbBlocked = false;
		if (isMine && !string.IsNullOrEmpty(gemPlaceFX) && CSoundManager.instance != null)
		{
			CSoundManager.instance.PlaySFX(gemPlaceFX);
		}
		if (gemAnimator.GetCurrentAnimatorStateInfo(0).IsName("Gem_Clicked"))
		{
			UnityEngine.Debug.LogWarning("Lenght: " + gemAnimator.GetCurrentAnimatorStateInfo(0).length + " normalizedTime: " + gemAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime);
			UnityEngine.Debug.LogWarning("LOL gross api name");
			float sleepTime = gemAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime * gemAnimator.GetCurrentAnimatorStateInfo(0).length;
			yield return new WaitForSeconds(sleepTime);
		}
		else if (gemAnimator.GetCurrentAnimatorStateInfo(0).IsName("Gem_Hover"))
		{
			UnityEngine.Debug.LogWarning("LOLOLOL");
			yield return new WaitForSeconds(0.6f);
		}
		yield return null;
		gemAnimator.SetBool("Placed", value: false);
		base.transform.position = ((!pos.HasValue) ? currentPosition : pos.Value);
	}

	internal void Place(CountryView country, Vector3 position)
	{
		mpCountry = country;
		(CGameManager.game as MultiplayerGame).MoveGem(gemEffect, country.GetCountry());
		StartCoroutine(DoPlaced(position));
		currentPosition = position;
	}

	private IEnumerator DoPlaced(Vector3 position)
	{
		StopAllCoroutines();
		gemAnimator.SetBool("Clicked", value: false);
		gemAnimator.SetBool("Placed", value: true);
		mbBlocked = false;
		if (isMine && !string.IsNullOrEmpty(gemPlaceFX) && CSoundManager.instance != null)
		{
			CSoundManager.instance.PlaySFX(gemPlaceFX);
		}
		yield return null;
		gemAnimator.SetBool("Placed", value: false);
	}

	public void SetGemType(string GemAbility)
	{
		switch (GemAbility)
		{
		case "MP_Gems_Help_Strength":
			icon_Biohazard.SetActive(value: true);
			fxIncreaseObj.SetActive(value: true);
			break;
		case "MP_Gems_Help_Weaken":
			icon_NoBiohazard.SetActive(value: true);
			fxDecreaseObj.SetActive(value: true);
			break;
		case "MP_Gems_Help_Visibility":
			icon_Visibility.SetActive(value: true);
			gemFillObj.SetActive(value: true);
			gemFillShatteredObj.SetActive(value: false);
			break;
		case "MP_Gems_Help_Destroy":
			icon_Biohazard.SetActive(value: true);
			gemFillObj.SetActive(value: false);
			gemFillShatteredObj.SetActive(value: true);
			break;
		}
	}
}
