// Extracted from Monolith
public class AutoDismiss : MonoBehaviour
{
	private float cachedTimeInSeconds;

	private Action onDismiss;

	private Coroutine triggerDismiss;

	public bool Initialized { get; set; }

	public void Initialize(int timerInSeconds, Action onDismiss)
	{
		cachedTimeInSeconds = timerInSeconds;
		this.onDismiss = onDismiss;
		Initialized = true;
		if (triggerDismiss != null)
		{
			StopCoroutine(triggerDismiss);
		}
		triggerDismiss = StartCoroutine(TriggerDismiss());
	}

	public void Reset()
	{
		Initialized = false;
		cachedTimeInSeconds = 0f;
		onDismiss = null;
		if (triggerDismiss != null)
		{
			StopCoroutine(triggerDismiss);
		}
	}

	private void OnEnable()
	{
		if (Initialized)
		{
			StopCoroutine(triggerDismiss);
			triggerDismiss = StartCoroutine(TriggerDismiss());
		}
	}

	private void OnDisable()
	{
		if (Initialized)
		{
			StopCoroutine(triggerDismiss);
			return;
		}
		cachedTimeInSeconds = 0f;
		onDismiss = null;
	}

	private IEnumerator TriggerDismiss()
	{
		while (Initialized)
		{
			yield return new WaitForSeconds(1f);
			cachedTimeInSeconds -= 1f;
			if (cachedTimeInSeconds <= 0f)
			{
				onDismiss();
				Initialized = false;
				onDismiss = null;
				cachedTimeInSeconds = 0f;
				break;
			}
		}
	}
}
