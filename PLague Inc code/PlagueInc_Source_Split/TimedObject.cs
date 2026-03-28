// Extracted from Monolith
public class TimedObject : ScaleObject
{
	public Action<TimedObject> OnTimerFinish;

	[HideInInspector]
	public float timer;

	[NonSerialized]
	public CountryView countryView;

	[NonSerialized]
	public EAbilityType abiltyType;

	public void SetTime(float time, Action<TimedObject> finishCallback = null)
	{
		timer = time;
		OnTimerFinish = finishCallback;
	}

	protected virtual void Update()
	{
		if (CGameManager.game.CurrentGameState != IGame.GameState.EndGame && timer > 0f && CGameManager.game != null)
		{
			timer -= CGameManager.game.DeltaGameTime;
			if (timer <= 0f && OnTimerFinish != null)
			{
				OnTimerFinish(this);
			}
		}
	}

	public virtual void CleanUp()
	{
	}
}
