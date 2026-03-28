// Extracted from Monolith
public class VampireObject : ScaleObject
{
	public MapObject mapObject;

	public GameObject[] activeObjects;

	public GameObject[] destroyedObjects;

	public GameObject scaleObject;

	public TweenScale tweenScale;

	public GameObject explosionObject;

	public ParticleSystem leafParticles;

	public float leafEmitterTimeout = 2.5f;

	public Renderer healthRenderer;

	public Vampire vampire;

	public AnimationCurve objectScaleCurve;

	public Transform[] zoomTransforms;

	public Transform[] zoomTransformOrigin;

	public Transform[] zoomTransformTarget;

	public Transform offsetPosition;

	private CountryView lastParent;

	private float lastHealthState = -1f;

	private void OnEnable()
	{
		tweenScale.PlayForward();
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void Remove()
	{
		Cleanup();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Initialise(Vampire vampire)
	{
		this.vampire = vampire;
		if (vampire.currentCountry != null)
		{
			lastParent = CInterfaceManager.instance.GetCountryView(vampire.currentCountry.id);
			lastParent.AttachVampire(this);
		}
		float f = Mathf.Clamp01(vampire.vampireHealth / vampire.vampireHealthMax);
		f = Mathf.Pow(f, 1.2f);
		healthRenderer.material.SetFloat("_HealthState", f);
		lastHealthState = f;
		explosionObject.SetActive(value: false);
		StartCoroutine(CoUpdateVampire());
	}

	public void UpdateVampire()
	{
		if (vampire.vampireHealth <= 0f)
		{
			Remove();
			if ((bool)CSoundManager.instance)
			{
				CSoundManager.instance.PlaySFX("vampire_died");
			}
		}
		if (vampire.currentCountry != null)
		{
			if (lastParent == null || lastParent.countryID != vampire.currentCountry.id)
			{
				lastParent = CInterfaceManager.instance.GetCountryView(vampire.currentCountry.id);
				lastParent.AttachVampire(this);
			}
			float num = Mathf.Clamp01(vampire.vampireHealth / vampire.vampireHealthMax);
			if (lastHealthState != num)
			{
				healthRenderer.material.SetFloat("_HealthState", num);
				lastHealthState = num;
			}
		}
		else
		{
			lastParent = null;
		}
		base.gameObject.SetActive(vampire.currentCountry != null);
	}

	private IEnumerator CoUpdateVampire()
	{
		yield return null;
		UpdateVampire();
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
		this.scaleObject.transform.localScale = one;
		float num = 0.65f;
		Vector3 zero = Vector3.zero;
		for (int j = 0; j < CInterfaceManager.instance.mpScaleObjects.Count; j++)
		{
			ScaleObject scaleObject = CInterfaceManager.instance.mpScaleObjects[j];
			if (!(scaleObject is FortObject) && !(scaleObject is CastleObject) && !(scaleObject is VampireObject) && !(scaleObject is ApeLabObject))
			{
				continue;
			}
			if (scaleObject is VampireObject)
			{
				num /= 2f;
			}
			if (!(scaleObject != this))
			{
				continue;
			}
			Vector3 vector = base.transform.position - scaleObject.transform.position;
			vector.z = 0f;
			if (Mathf.Abs(vector.y) < num && Mathf.Abs(vector.x) < num)
			{
				if (vector.x < 0f)
				{
					zero += new Vector3(0f - (num - Mathf.Abs(vector.x)), 0f, 0f);
				}
				else
				{
					zero += new Vector3(num - Mathf.Abs(vector.x), 0f, 0f);
				}
			}
		}
		offsetPosition.transform.localPosition = Vector3.Lerp(zero, Vector3.zero, Mathf.Pow(factor, 1.4f));
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
