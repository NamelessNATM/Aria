// Extracted from Monolith
public class MPBuffIcon : MonoBehaviour
{
	public Animator buffAnimator;

	public GameObject objectPositive;

	public GameObject objectNegative;

	public UISprite spriteGlowPositive;

	public UISprite spriteGlowNegative;

	public TooltipObject tooltipObject;

	public TweenAlpha highlightPrefab;

	public float testValue;

	public float minValue = -1f;

	public float maxValue = 1f;

	public bool greaterIsBest = true;

	public string positiveLocalisationText;

	public string negativeLocalisationText;

	public string tooltipReplacement = "%val";

	protected TweenAlpha highlight;

	protected string sfxName = "autoevolve";

	protected int triggerCount;

	protected void Awake()
	{
		if (string.IsNullOrEmpty(negativeLocalisationText))
		{
			negativeLocalisationText = positiveLocalisationText;
		}
		if (objectPositive != null)
		{
			objectPositive.SetActive(value: false);
		}
		if (objectNegative != null)
		{
			objectNegative.SetActive(value: false);
		}
		if (highlightPrefab != null && highlight == null)
		{
			highlight = UnityEngine.Object.Instantiate(highlightPrefab);
			highlight.transform.parent = base.transform;
			highlight.transform.localPosition = Vector3.zero;
			highlight.transform.localScale = Vector3.one;
			highlight.gameObject.SetActive(value: true);
			EventDelegate.Add(highlight.onFinished, OnFinishPulse);
		}
	}

	protected void Pulse()
	{
		triggerCount++;
		if (triggerCount == 1)
		{
			if (!string.IsNullOrEmpty(sfxName))
			{
				CSoundManager.instance.PlaySFX(sfxName);
			}
			StartPulse();
		}
	}

	protected void StartPulse()
	{
		if (!(highlight == null))
		{
			highlight.Reset();
			highlight.PlayForward();
		}
	}

	protected void OnFinishPulse()
	{
		triggerCount--;
		if (triggerCount > 0)
		{
			StartPulse();
		}
	}

	public virtual void SetFromValue(float val, string[] tooltipValues, bool allowPulseOnChange)
	{
		if (val > testValue || (!greaterIsBest && val < testValue))
		{
			bool allowPulseOnChange2 = allowPulseOnChange;
			SetPositive(tooltipValues, val, allowPulse: true, allowPulseOnChange2);
		}
		else if (val < testValue || (!greaterIsBest && val > testValue))
		{
			SetNegative(tooltipValues, val);
		}
		else
		{
			SetNeutral();
		}
	}

	public virtual void SetFromValue(float val, string tooltipValue = null, bool allowPulseOnChange = true)
	{
		if (val > testValue || (!greaterIsBest && val < testValue))
		{
			SetPositive(allowPulseOnChange: allowPulseOnChange, replacementTexts: new string[1] { tooltipValue }, val: val);
		}
		else if (val < testValue || (!greaterIsBest && val > testValue))
		{
			SetNegative(new string[1] { tooltipValue }, val);
		}
		else
		{
			SetNeutral();
		}
	}

	public virtual void ForceValue(float val, string tooltipValue = null)
	{
		if (val > testValue || (!greaterIsBest && val < testValue))
		{
			SetPositive(new string[1] { tooltipValue }, val, allowPulse: false);
		}
		else if (val < testValue || (!greaterIsBest && val > testValue))
		{
			SetNegative(new string[1] { tooltipValue }, val);
		}
		else
		{
			SetNeutral();
		}
	}

	public virtual void SetPositive(string[] replacementTexts, float val, bool allowPulse = true, bool allowPulseOnChange = true)
	{
		if (objectPositive == null)
		{
			SetNeutral();
			return;
		}
		bool activeInHierarchy = base.gameObject.activeInHierarchy;
		base.gameObject.SetActive(value: true);
		objectPositive.SetActive(value: true);
		spriteGlowPositive.alpha = Mathf.Clamp01(Mathf.Abs((val - testValue) / (maxValue - testValue)));
		if (objectNegative != null)
		{
			objectNegative.SetActive(value: false);
		}
		if (allowPulse && (activeInHierarchy != base.gameObject.activeInHierarchy || allowPulseOnChange))
		{
			Pulse();
		}
		if (replacementTexts.Length == 1)
		{
			SetTooltip(positiveLocalisationText, new Dictionary<string, string> { 
			{
				tooltipReplacement,
				replacementTexts[0]
			} });
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < replacementTexts.Length; i++)
		{
			dictionary[tooltipReplacement + (i + 1)] = replacementTexts[i];
		}
		SetTooltip(positiveLocalisationText, dictionary);
	}

	public virtual void SetNegative(string[] replacementTexts, float val, bool allowPulse = false)
	{
		if (objectNegative == null)
		{
			SetNeutral();
			return;
		}
		base.gameObject.SetActive(value: true);
		objectNegative.SetActive(value: true);
		spriteGlowNegative.alpha = Mathf.Clamp01(Mathf.Abs((val - testValue) / (minValue - testValue)));
		if (objectPositive != null)
		{
			objectPositive.SetActive(value: false);
		}
		if (allowPulse)
		{
			Pulse();
		}
		if (replacementTexts.Length == 1)
		{
			SetTooltip(negativeLocalisationText, new Dictionary<string, string> { 
			{
				tooltipReplacement,
				replacementTexts[0]
			} });
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < replacementTexts.Length; i++)
		{
			dictionary[tooltipReplacement + (i + 1)] = replacementTexts[i];
		}
		SetTooltip(negativeLocalisationText, dictionary);
	}

	public void SetNeutral()
	{
		base.gameObject.SetActive(value: false);
	}

	public void RefreshTooltip()
	{
		if (objectPositive != null)
		{
			SetTooltip(positiveLocalisationText, tooltipObject.Variables);
		}
		else if (objectNegative != null)
		{
			SetTooltip(negativeLocalisationText, tooltipObject.Variables);
		}
	}

	public void SetTooltip(string tooltip, Dictionary<string, string> tooltipParams)
	{
		tooltipObject.Variables = tooltipParams;
		tooltipObject.LocalisationTag = tooltip;
		tooltipObject.displaySpeed = UITooltip.DisplaySpeed.Faster;
	}
}
[RequireComponent(typeof(AudioSource))]
