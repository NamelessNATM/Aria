// Extracted from Monolith
public class ApeLabObject : MapObject
{
	protected EApeLabState currentState;

	protected bool beingAttacked;

	public MapObject mapObject;

	public GameObject[] attackedObjects;

	public GameObject activeState;

	public GameObject inactiveState;

	public GameObject destroyedState;

	public void Remove()
	{
		Cleanup();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void InitialiseLab(EApeLabState labState, CountryView parent)
	{
		country = parent;
		country.AttachLab(this);
		StartCoroutine(CoSetState(labState));
	}

	private IEnumerator CoSetState(EApeLabState state)
	{
		yield return null;
		SetState(state);
	}

	public void SetState(EApeLabState state)
	{
		if (state != EApeLabState.APE_LAB_DESTROYED || currentState != EApeLabState.APE_LAB_DESTROYED)
		{
			ExitFadedState();
		}
		if (currentState != state)
		{
			currentState = state;
			SetCurrentState();
		}
	}

	public void SetAttackedState(bool b)
	{
		if (b != beingAttacked)
		{
			beingAttacked = b;
			SetCurrentState();
		}
	}

	public void SetCurrentState()
	{
		mapObject.SetState(currentState != EApeLabState.APE_LAB_DESTROYED);
		for (int i = 0; i < attackedObjects.Length; i++)
		{
			GameObject gameObject = attackedObjects[i];
			if (gameObject != null)
			{
				gameObject.SetActive(beingAttacked && currentState != EApeLabState.APE_LAB_DESTROYED);
			}
		}
		activeState.SetActive(!beingAttacked && currentState == EApeLabState.APE_LAB_ACTIVE);
		inactiveState.SetActive(!beingAttacked && currentState == EApeLabState.APE_LAB_INACTIVE);
		destroyedState.SetActive(currentState == EApeLabState.APE_LAB_DESTROYED);
		stateOff.SetActive(currentState == EApeLabState.APE_LAB_DESTROYED);
		stateOn.SetActive(currentState != EApeLabState.APE_LAB_DESTROYED);
		if (currentState == EApeLabState.APE_LAB_NONE)
		{
			Remove();
		}
	}

	public override void SetScaleFactor(float factor)
	{
		mapObject.SetScaleFactor(factor);
		if (!isFaded)
		{
			float z = min + factor * (max - min);
			Vector3 one = Vector3.one;
			one.z = z;
			base.transform.localScale = one;
		}
	}

	private new void Update()
	{
		if (currentState == EApeLabState.APE_LAB_DESTROYED && fadeTimer > 0f)
		{
			fadeTimer -= Time.deltaTime;
			if (fadeTimer <= 0f)
			{
				EnterFadedState();
			}
		}
	}

	protected override void EnterFadedState()
	{
		stateOff.SetActive(value: false);
		stateOn.SetActive(value: false);
		Vector3 one = Vector3.one;
		one.z = 0.01f;
		base.transform.localScale = one;
		isFaded = true;
	}

	protected override void ExitFadedState()
	{
		if (stateFaded != null)
		{
			stateFaded.SetActive(value: false);
		}
		fadeTimer = CInterfaceManager.instance.closedDestroyedFadedDelay;
		isFaded = false;
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
