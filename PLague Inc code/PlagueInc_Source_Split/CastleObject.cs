// Extracted from Monolith
public class CastleObject : ScaleObject
{
	public MapObject mapObject;

	public GameObject[] activeObjects;

	public GameObject[] destroyedObjects;

	public GameObject scaleObject;

	public TweenScale tweenScale;

	public GameObject explosionObject;

	public ParticleSystem leafParticles;

	public float leafEmitterTimeout = 2.5f;

	public Animator animator;

	public AnimationCurve objectScaleCurve;

	public Transform[] zoomTransforms;

	public Transform[] zoomTransformOrigin;

	public Transform[] zoomTransformTarget;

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

	public void Initialise(ECastleState state, CountryView parent)
	{
		parent.AttachCastle(this);
		explosionObject.SetActive(value: false);
		StartCoroutine(CoSetState(state));
	}

	public void SetState(ECastleState state)
	{
		if (state == ECastleState.CASTLE_ALIVE && base.gameObject.activeSelf)
		{
			leafParticles.Play();
			StartCoroutine(StopParticles(leafEmitterTimeout));
		}
		for (int i = 0; i < activeObjects.Length; i++)
		{
			if ((bool)activeObjects[i])
			{
				activeObjects[i].SetActive(state == ECastleState.CASTLE_ALIVE);
			}
		}
		for (int j = 0; j < destroyedObjects.Length; j++)
		{
			if ((bool)destroyedObjects[j])
			{
				destroyedObjects[j].SetActive(state == ECastleState.CASTLE_DESTROYED);
			}
		}
		if (state == ECastleState.CASTLE_DESTROYED)
		{
			explosionObject.SetActive(value: true);
		}
		base.gameObject.SetActive(state != ECastleState.CASTLE_NONE);
	}

	private IEnumerator CoSetState(ECastleState state)
	{
		yield return null;
		SetState(state);
	}

	public override void SetScaleFactor(float factor)
	{
		mapObject.SetScaleFactor(factor);
		float t = objectScaleCurve.Evaluate(1f - factor);
		for (int i = 0; i < zoomTransforms.Length; i++)
		{
			zoomTransforms[i].localPosition = Vector3.Lerp(zoomTransformOrigin[i].localPosition, zoomTransformTarget[i].localPosition, t);
			zoomTransforms[i].localRotation = Quaternion.Lerp(zoomTransformOrigin[i].localRotation, zoomTransformTarget[i].localRotation, t);
			zoomTransforms[i].localScale = Vector3.Lerp(zoomTransformOrigin[i].localScale, zoomTransformTarget[i].localScale, t);
		}
		float z = min + factor * (max - min);
		Vector3 one = Vector3.one;
		one.z = z;
		scaleObject.transform.localScale = one;
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}

	public void SetPortalActive(bool active)
	{
		animator.SetBool("Shadow_Portal", active);
	}
}
