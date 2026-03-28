// Extracted from Monolith
public class DiseaseGeometry3D : MonoBehaviour
{
	public Disease.EDiseaseType type;

	public AnimationSpeed[] speeds;

	public DiseaseGeometryLayer[] layers;

	public Color[] colorInactive = new Color[2]
	{
		Color.grey,
		Color.grey
	};

	public Color[] colorMin = new Color[2]
	{
		Color.black,
		Color.black
	};

	public Color[] colorMax = new Color[2]
	{
		Color.white,
		Color.white
	};

	public float speedMin = 1.25f;

	public float speedMax = 2f;

	public float speedOffset = 0.5f;

	private Animation[] animations;

	public Animation[] excludeAnimations;

	public List<SkinnedMeshRenderer> morphTarget;

	public List<GeometryTransformScaler> boneScaler;

	private float morphFactor;

	public bool mbChangeOnUpdate;

	private float infectivityVal;

	private float severityVal;

	private float lethalityVal;

	private float progressVal;

	private void Start()
	{
		animations = base.gameObject.GetComponentsInChildren<Animation>();
		List<Animation> list = new List<Animation>(animations);
		for (int i = 0; i < excludeAnimations.Length; i++)
		{
			list.Remove(excludeAnimations[i]);
		}
		animations = list.ToArray();
		SetSeverity(0f);
		SetInfectivity(0f);
		SetLethality(0f);
		morphTarget = new List<SkinnedMeshRenderer>();
		boneScaler = new List<GeometryTransformScaler>();
		FindScaler(base.transform);
		base.gameObject.SetActive(value: false);
	}

	public void FindScaler(Transform tf)
	{
		int childCount = tf.childCount;
		if (childCount > 0)
		{
			for (int i = 0; i < childCount; i++)
			{
				FindScaler(tf.GetChild(i));
			}
		}
		SkinnedMeshRenderer component = tf.GetComponent<SkinnedMeshRenderer>();
		if (component != null && component.sharedMesh.blendShapeCount > 0)
		{
			morphTarget.Add(component);
		}
		GeometryTransformScaler component2 = tf.GetComponent<GeometryTransformScaler>();
		if (component2 != null)
		{
			boneScaler.Add(component2);
		}
	}

	public void PlayAnimation(string name)
	{
		for (int i = 0; i < animations.Length; i++)
		{
			if (animations[i].gameObject.activeInHierarchy)
			{
				animations[i].CrossFade(name, 0.5f, PlayMode.StopAll);
				animations[i].CrossFadeQueued("Idle", 0.5f, QueueMode.CompleteOthers, PlayMode.StopAll);
			}
		}
	}

	public void SetSeverity(float val)
	{
		severityVal = val;
		for (int i = 0; i < speeds.Length; i++)
		{
			if ((bool)speeds[i])
			{
				speeds[i].ChangeSpeed(val * speedMin + speedOffset, val * speedMax + speedOffset);
			}
		}
	}

	public void SetInfectivity(float val)
	{
		infectivityVal = val;
		int num = Mathf.Clamp(Mathf.FloorToInt(val * (float)(layers.Length + 1)), 0, layers.Length - 1);
		for (int i = 0; i < layers.Length; i++)
		{
			if (num >= i)
			{
				layers[i].Show();
			}
			else
			{
				layers[i].Hide();
			}
		}
	}

	public void SetLethality(float val)
	{
		lethalityVal = val;
		UpdateColour();
	}

	public void SetMeshMorph(float f)
	{
		morphFactor = Mathf.Clamp01(f);
		if (!mbChangeOnUpdate)
		{
			for (int i = 0; i < boneScaler.Count; i++)
			{
				boneScaler[i].SetFactor(morphFactor);
			}
			for (int j = 0; j < morphTarget.Count; j++)
			{
				morphTarget[j].SetBlendShapeWeight(0, morphFactor * 100f);
			}
		}
	}

	public void SetDiseaseCreationProgress(float progress)
	{
		progressVal = progress;
		SetMeshMorph(0.4f);
		UpdateColour();
	}

	private void UpdateColour()
	{
		float t = Mathf.Clamp01(infectivityVal * 0.2f + severityVal * 0.2f + lethalityVal * 2f);
		Color c = Color.Lerp(colorInactive[0], Color.Lerp(colorMin[0], colorMax[0], t), progressVal);
		Color rim = Color.Lerp(colorInactive[1], Color.Lerp(colorMin[1], colorMax[1], t), progressVal);
		for (int i = 0; i < layers.Length; i++)
		{
			layers[i].SetColors(c, rim);
		}
	}

	public void Cleanup()
	{
		progressVal = 0f;
		SetLethality(0f);
		SetSeverity(0f);
		SetInfectivity(0f);
		for (int i = 1; i < layers.Length; i++)
		{
			layers[i].HideNow();
		}
	}
}
