// Extracted from Monolith
public class CGSDiseaseSelectButton : MonoBehaviour
{
	[Header("Text")]
	public UILabel diseaseName;

	[Header("Text")]
	public UILabel diseaseOverlayName;

	public UILabel diseaseDescription;

	[Header("Sprites")]
	public UISprite diseaseSprite;

	public UISprite selectedSprite;

	public UISprite lockSprite;

	public UISprite completionSprite;

	public UIImageButton uiButton;

	public UIDraggablePanel scrollPanel;

	public Disease.EDiseaseType diseaseType;

	public CControllerCursorAnchor cursorAnchor;

	private bool hasInitialised;

	public GameObject scenarioRatingsContainer;

	public UISprite[] scenarioRatingSprites;

	public GameObject normalRatingContainer;

	private float lastPosition;

	public bool locked;

	private void OnEnable()
	{
		if (hasInitialised)
		{
			diseaseName.text = CLocalisationManager.GetText(CGameManager.GetDiseaseName(diseaseType));
			diseaseOverlayName.text = CLocalisationManager.GetText(CGameManager.GetDiseaseName(diseaseType));
			diseaseDescription.text = CLocalisationManager.GetText(CGameManager.DiseaseDescriptions[diseaseType]);
		}
	}

	public void SetDisease(Disease.EDiseaseType type)
	{
		hasInitialised = true;
		diseaseType = type;
		diseaseName.text = CLocalisationManager.GetText(CGameManager.GetDiseaseName(diseaseType));
		diseaseOverlayName.text = CLocalisationManager.GetText(CGameManager.GetDiseaseName(diseaseType));
		diseaseDescription.text = CLocalisationManager.GetText(CGameManager.DiseaseDescriptions[diseaseType]);
		string text = type.ToString();
		text = text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
		diseaseSprite.spriteName = text;
	}

	public void SetScenarioCompletion(int[] scenStarValue)
	{
		scenarioRatingsContainer.SetActive(value: true);
		normalRatingContainer.SetActive(value: false);
		int num = 0;
		for (int i = 0; i < scenarioRatingSprites.Length && i < scenStarValue.Length; i++)
		{
			num += scenStarValue[i] + 1;
			scenarioRatingSprites[i].spriteName = CGameManager.GetDifficultyIcon(scenStarValue[i]);
		}
	}

	public void SetCompletion(int level)
	{
		scenarioRatingsContainer.SetActive(value: false);
		normalRatingContainer.SetActive(value: true);
		switch (level)
		{
		case 0:
			completionSprite.alpha = 1f;
			completionSprite.spriteName = "Rating_Copper";
			break;
		case 1:
			completionSprite.alpha = 1f;
			completionSprite.spriteName = "Rating_Silver";
			break;
		case 2:
			completionSprite.alpha = 1f;
			completionSprite.spriteName = "Rating_Gold";
			break;
		case 3:
			completionSprite.alpha = 1f;
			completionSprite.spriteName = "Rating_Mega";
			break;
		default:
			completionSprite.alpha = 0f;
			break;
		}
	}

	private void Update()
	{
		UpdateScale();
	}

	public void ClearScale()
	{
		base.transform.localScale = Vector3.one;
		lastPosition = 0f;
	}

	public void UpdateScale(bool force = false)
	{
		if (!scrollPanel)
		{
			return;
		}
		float num = base.transform.position.y - scrollPanel.transform.parent.position.y;
		if (lastPosition != num || force)
		{
			lastPosition = num;
			float num2 = 1f;
			if (Mathf.Abs(lastPosition) >= 0.25f)
			{
				num2 = 1f - 0.1f * Mathf.Clamp01((Mathf.Abs(lastPosition) - 0.25f) / 0.05f);
			}
			base.transform.localScale = new Vector3(num2, num2, num2);
		}
	}

	public void SetSelected(bool b)
	{
		NGUITools.SetActive(selectedSprite.gameObject, b);
		UIButtonColor.SetSelected(uiButton, b);
	}

	public void SetLocked(bool b)
	{
		locked = b;
		NGUITools.SetActive(lockSprite.gameObject, b);
	}

	public void SetButtonText(bool hover)
	{
		string tagName;
		if (hover && locked && CGameManager.gameType != IGame.GameType.Official)
		{
			tagName = CGameManager.DiseaseDescriptionLocked[diseaseType];
		}
		else
		{
			if (hover && locked && CGameManager.gameType == IGame.GameType.Official)
			{
				tagName = "FE_Speedrun_Locked_Message";
				string text = CLocalisationManager.GetText(tagName);
				text = text.Replace("%s", CGameManager.GetDiseaseNameLoc(diseaseType));
				diseaseDescription.text = text;
				return;
			}
			tagName = CGameManager.DiseaseDescriptions[diseaseType];
		}
		diseaseDescription.text = CLocalisationManager.GetText(tagName);
	}
}
