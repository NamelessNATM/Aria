// Extracted from Monolith
public class CDiseaseNeuraxSubScreen : CDiseaseBodySubScreen
{
	public UISprite wormSpriteBack;

	public UISprite glowSpriteBack;

	public UISprite wormSprite;

	public UISprite glowSprite;

	public TweenAlpha tweenFront;

	public TweenAlpha tweenBack;

	public UIPanel panelFront;

	public UIPanel panelBack;

	public float fadeTime = 1f;

	public float numStages = 7f;

	protected int currentStage = 1;

	public int[] costBounds = new int[7] { 350, 270, 180, 90, 40, 10, 0 };

	public string prefix = string.Empty;

	public string suffix = string.Empty;

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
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
	}

	public override void Setup()
	{
		base.Setup();
		currentStage = 1;
		string text = prefix + "01";
		wormSpriteBack.spriteName = text;
		glowSpriteBack.spriteName = text + suffix;
	}

	public override void Refresh()
	{
		base.Refresh();
		string text = prefix + ((currentStage >= 10) ? string.Empty : "0") + currentStage;
		wormSprite.spriteName = text;
		glowSprite.spriteName = text + suffix;
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(FadeInNeurax());
		}
	}

	public override void ForceRefresh()
	{
		Disease disease = CGameManager.localPlayerInfo.disease;
		EvolveTech(disease, null, devolve: false, disease.evoPointsSpent);
	}

	public override void EvolveTech(Disease d, Technology tech, bool devolve, int cost)
	{
		int num = currentStage;
		if (devolve)
		{
			if (currentStage >= 2 && cost < costBounds[currentStage - 1])
			{
				currentStage--;
			}
		}
		else if (currentStage < costBounds.Length && cost >= costBounds[currentStage])
		{
			currentStage++;
		}
		if (num != currentStage)
		{
			Refresh();
		}
	}

	private IEnumerator FadeInNeurax()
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
		wormSpriteBack.spriteName = wormSprite.spriteName;
		glowSpriteBack.spriteName = glowSprite.spriteName;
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
