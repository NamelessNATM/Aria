// Extracted from Monolith
public class FortObject : MapObject
{
	public MapObject icons;

	public Renderer healthRenderer;

	public LocalDisease localDisease;

	private float lastHealthState = -1f;

	public Animator animator;

	public new void Update()
	{
		base.Update();
		if ((bool)healthRenderer && localDisease != null && healthRenderer.gameObject.activeSelf)
		{
			float num = Mathf.Clamp01(localDisease.fortHealth / localDisease.fortHealthMax);
			if (lastHealthState != num)
			{
				healthRenderer.material.SetFloat("_HealthState", num);
				lastHealthState = num;
			}
			if (animator != null && animator.isActiveAndEnabled)
			{
				animator.SetBool("Attack", localDisease.consumeFlag > 0);
			}
		}
	}

	public override void Initialise(bool initialState, CountryView parent)
	{
		country = parent;
		country.AttachFort(this);
		if ((bool)healthRenderer)
		{
			localDisease = country.GetCountry().GetLocalDisease(World.instance.diseases[0]);
			float value = Mathf.Clamp01(localDisease.fortHealth / localDisease.fortHealthMax);
			healthRenderer.material.SetFloat("_HealthState", value);
			lastHealthState = value;
		}
		StartCoroutine(CoSetState(initialState));
	}

	public override void SetState(bool state)
	{
		base.SetState(state);
		icons.SetState(state);
	}

	public override void SetScaleFactor(float factor)
	{
		icons.SetScaleFactor(factor);
		if (!isFaded)
		{
			float z = min + factor * (max - min);
			Vector3 one = Vector3.one;
			one.z = z;
			base.transform.localScale = one;
		}
	}

	protected override void EnterFadedState()
	{
		base.EnterFadedState();
		Vector3 one = Vector3.one;
		one.z = 0.001f;
		base.transform.localScale = one;
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
