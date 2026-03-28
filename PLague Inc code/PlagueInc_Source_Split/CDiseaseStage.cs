// Extracted from Monolith
public class CDiseaseStage : MonoBehaviour
{
	public UISprite sprite;

	public UISprite spriteBack;

	public TweenAlpha tweenFront;

	public TweenAlpha tweenBack;

	public TweenPanel[] glows;

	public float fadeTime = 1f;

	public float numStages = 7f;

	public int currentStage = 1;

	public string prefix = string.Empty;

	private void OnEnable()
	{
		for (int i = 0; i < glows.Length; i++)
		{
			if (currentStage == i + 1)
			{
				glows[i].from = 0f;
				glows[i].to = 1f;
			}
			else
			{
				glows[i].from = 1f;
				glows[i].to = 0f;
			}
			glows[i].time = 0f;
			glows[i].Start();
		}
	}

	public void Reset()
	{
		currentStage = 1;
		spriteBack.spriteName = prefix + currentStage.ToString("00");
	}

	public void Set()
	{
		tweenFront.from = 0f;
		tweenFront.to = 1f;
		tweenFront.duration = 0.01f;
		tweenFront.PlayReverse();
		tweenBack.from = 0f;
		tweenBack.to = 1f;
		tweenBack.duration = 0.01f;
		tweenBack.PlayForward();
	}

	public void SetCurrentStage(int i)
	{
		int num = currentStage - 1;
		glows[num].from = 1f;
		glows[num].to = 0f;
		glows[num].time = 1f;
		glows[num].Start();
		currentStage = i;
		num = currentStage - 1;
		glows[num].from = 0f;
		glows[num].to = 1f;
		glows[num].time = 1f;
		glows[num].Start();
		sprite.spriteName = prefix + currentStage.ToString("00");
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(FadeInNext());
		}
		else
		{
			spriteBack.spriteName = sprite.spriteName;
		}
	}

	private IEnumerator FadeInNext()
	{
		tweenFront.from = 0f;
		tweenFront.to = 1f;
		tweenFront.duration = fadeTime;
		tweenFront.PlayForward();
		tweenBack.from = 0f;
		tweenBack.to = 1f;
		tweenBack.duration = fadeTime;
		tweenBack.PlayReverse();
		yield return new WaitForSeconds(fadeTime);
		spriteBack.spriteName = sprite.spriteName;
		tweenFront.from = 0f;
		tweenFront.to = 1f;
		tweenFront.duration = 0.01f;
		tweenFront.PlayReverse();
		tweenBack.from = 0f;
		tweenBack.to = 1f;
		tweenBack.duration = 0.01f;
		tweenBack.PlayForward();
	}
}
