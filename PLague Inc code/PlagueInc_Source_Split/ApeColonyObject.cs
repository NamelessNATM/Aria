// Extracted from Monolith
public class ApeColonyObject : ScaleObject
{
	public MapObject mapObject;

	public GameObject[] activeObjects;

	public GameObject[] destroyedObjects;

	public GameObject scaleObject;

	public TweenScale tweenScale;

	public GameObject explosionObject;

	public ParticleSystem leafParticles;

	public float leafEmitterTimeout = 2.5f;

	private void OnEnable()
	{
		tweenScale.PlayForward();
		leafParticles.Play();
		StartCoroutine(StopParticles(leafEmitterTimeout));
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private IEnumerator StopParticles(float time)
	{
		yield return new WaitForSeconds(time);
		leafParticles.Stop();
	}

	public void Remove()
	{
		Cleanup();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Initialise(EApeColonyState state, CountryView parent)
	{
		parent.AttachColony(this);
		explosionObject.SetActive(value: false);
		StartCoroutine(CoSetState(state));
	}

	public void SetState(EApeColonyState state)
	{
		if (state == EApeColonyState.APE_COLONY_ALIVE && base.gameObject.activeSelf)
		{
			leafParticles.Play();
			StartCoroutine(StopParticles(leafEmitterTimeout));
		}
		for (int i = 0; i < activeObjects.Length; i++)
		{
			if ((bool)activeObjects[i])
			{
				activeObjects[i].SetActive(state == EApeColonyState.APE_COLONY_ALIVE);
			}
		}
		for (int j = 0; j < destroyedObjects.Length; j++)
		{
			if ((bool)destroyedObjects[j])
			{
				destroyedObjects[j].SetActive(state == EApeColonyState.APE_COLONY_DESTROYED);
			}
		}
		if (state == EApeColonyState.APE_COLONY_DESTROYED)
		{
			explosionObject.SetActive(value: true);
		}
		base.gameObject.SetActive(state != EApeColonyState.APE_COLONY_NONE);
	}

	private IEnumerator CoSetState(EApeColonyState state)
	{
		yield return null;
		SetState(state);
	}

	public override void SetScaleFactor(float factor)
	{
		mapObject.SetScaleFactor(factor);
		float z = min + factor * (max - min);
		Vector3 one = Vector3.one;
		one.z = z;
		scaleObject.transform.localScale = one;
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
