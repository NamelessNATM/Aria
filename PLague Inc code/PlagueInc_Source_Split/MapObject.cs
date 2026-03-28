// Extracted from Monolith
public class MapObject : ScaleObject
{
	public GameObject stateOn;

	public GameObject stateOff;

	public GameObject stateFaded;

	public CountryView country;

	protected bool isOn = true;

	protected float fadeTimer;

	protected bool isFaded;

	public virtual void Initialise(bool initialState, CountryView parent)
	{
		ExitFadedState();
		country = parent;
		base.transform.parent = country.transform;
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one;
		SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		StartCoroutine(CoSetState(initialState));
	}

	protected IEnumerator CoSetState(bool state)
	{
		yield return null;
		SetState(state);
	}

	public virtual void SetState(bool state)
	{
		if (stateOn != null)
		{
			stateOn.SetActive(state);
		}
		if (stateOff != null)
		{
			stateOff.SetActive(!state);
		}
		if (state || isOn)
		{
			ExitFadedState();
		}
		isOn = state;
	}

	protected void Update()
	{
		if (!isOn && fadeTimer > 0f)
		{
			fadeTimer -= Time.deltaTime;
			if (fadeTimer <= 0f)
			{
				EnterFadedState();
			}
		}
	}

	protected virtual void EnterFadedState()
	{
		if (stateOn != null)
		{
			stateOn.SetActive(value: false);
		}
		if (stateOff != null)
		{
			stateOff.SetActive(value: false);
		}
		if (stateFaded != null)
		{
			stateFaded.SetActive(value: true);
		}
		isFaded = true;
	}

	protected virtual void ExitFadedState()
	{
		if (stateFaded != null)
		{
			stateFaded.SetActive(value: false);
		}
		fadeTimer = CInterfaceManager.instance.closedDestroyedFadedDelay;
		isFaded = false;
	}
}
