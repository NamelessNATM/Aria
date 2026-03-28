// Extracted from Monolith
public class AbilityTimedObject : TimedObject
{
	public Animator anim;

	protected override void Update()
	{
		if (timer > 0f && CGameManager.game != null)
		{
			timer -= CGameManager.game.DeltaGameTime;
			if (timer <= 0f)
			{
				StartCoroutine(CoFinish());
			}
		}
	}

	protected IEnumerator CoFinish()
	{
		anim.SetTrigger("Death");
		yield return new WaitForSeconds(1.5f);
		if (OnTimerFinish != null)
		{
			OnTimerFinish(this);
		}
	}

	public override void CleanUp()
	{
		StopAllCoroutines();
	}
}
