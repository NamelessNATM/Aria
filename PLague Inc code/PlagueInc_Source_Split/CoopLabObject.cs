// Extracted from Monolith
public class CoopLabObject : MapObject
{
	protected int diseaseId;

	protected ECoopLabState currentState;

	protected bool beingAttacked;

	public MapObject mapObject;

	public GameObject p1Highlight;

	public GameObject p2Highlight;

	public GameObject[] attackedObjects;

	public GameObject inactiveState;

	public GameObject destroyedState;

	public TooltipObject tooltip;

	public void Remove()
	{
		Cleanup();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void InitialiseLab(int diseaseId, ECoopLabState labState, CountryView parent)
	{
		this.diseaseId = diseaseId;
		country = parent;
		country.AttachCoopLab(this);
		StartCoroutine(CoSetState(labState));
		tooltip.Variables["s"] = ((diseaseId != CGameManager.game.GetMyDisease().id) ? CGameManager.game.GetTheirDisease().name : CGameManager.game.GetMyDisease().name);
		tooltip.LocalisationTag = "IG_MouseOver_Help_On_Cure_Lab";
	}

	private IEnumerator CoSetState(ECoopLabState state)
	{
		yield return null;
		SetState(state);
	}

	public void SetState(ECoopLabState state)
	{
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
		for (int i = 0; i < attackedObjects.Length; i++)
		{
			GameObject gameObject = attackedObjects[i];
			if (gameObject != null)
			{
				gameObject.SetActive(beingAttacked && currentState != ECoopLabState.COOP_LAB_DESTROYED);
			}
		}
		p1Highlight.SetActive(currentState != ECoopLabState.COOP_LAB_DESTROYED && diseaseId == CGameManager.game.GetMyDisease().id);
		p2Highlight.SetActive(currentState != ECoopLabState.COOP_LAB_DESTROYED && diseaseId == CGameManager.game.GetTheirDisease().id);
		inactiveState.SetActive(!beingAttacked && currentState == ECoopLabState.COOP_LAB_INACTIVE);
		destroyedState.SetActive(currentState == ECoopLabState.COOP_LAB_DESTROYED);
		stateOff.SetActive(currentState == ECoopLabState.COOP_LAB_DESTROYED);
		stateOn.SetActive(currentState != ECoopLabState.COOP_LAB_DESTROYED);
		if (currentState == ECoopLabState.COOP_LAB_NONE)
		{
			Remove();
		}
	}

	public override void SetScaleFactor(float factor)
	{
		mapObject.SetScaleFactor(factor);
		float z = min + factor * (max - min);
		Vector3 one = Vector3.one;
		one.z = z;
		base.transform.localScale = one;
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
