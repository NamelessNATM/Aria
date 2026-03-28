// Extracted from Monolith
public class CMainDiseaseSelectButton : MonoBehaviour
{
	public UILabel diseaseName;

	public UISprite diseaseSprite;

	public UISprite selectedSprite;

	public UISprite lockSprite;

	public UIButton uiButton;

	public UILabel unlockText;

	public GameObject rankingsParent;

	public UISprite[] scoreSprites;

	public Disease.EDiseaseType diseaseType;

	public int score;

	public int stars;

	public bool locked;

	public CControllerCursorAnchor cursorAnchor;

	private bool hasInitialised;

	private void OnEnable()
	{
		if (hasInitialised)
		{
			diseaseName.text = CGameManager.GetDiseaseNameLoc(diseaseType);
			unlockText.text = CLocalisationManager.GetText("FE_Speedrun_Locked_Message").Replace("%s", CGameManager.GetDiseaseNameLoc(diseaseType));
		}
	}

	public void SetDisease(Disease.EDiseaseType type)
	{
		hasInitialised = true;
		diseaseType = type;
		diseaseName.text = CGameManager.GetDiseaseNameLoc(type);
		string text = type.ToString();
		text = text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
		diseaseSprite.spriteName = text;
		unlockText.text = CLocalisationManager.GetText("FE_Speedrun_Locked_Message").Replace("%s", CGameManager.GetDiseaseNameLoc(type));
	}

	public void SetScore(int sc, int st)
	{
		score = sc;
		stars = st;
		for (int i = 0; i < scoreSprites.Length; i++)
		{
			scoreSprites[i].spriteName = "Bio_Hazard_Small_" + ((i >= stars) ? "Empty" : "Full");
		}
	}

	public void SetSelected(bool b)
	{
		NGUITools.SetActive(selectedSprite.gameObject, b);
	}

	public void SetLocked(bool b)
	{
		locked = b;
		NGUITools.SetActive(diseaseSprite.gameObject, !b);
		NGUITools.SetActive(lockSprite.gameObject, b);
		NGUITools.SetActive(unlockText.gameObject, b);
		NGUITools.SetActive(rankingsParent, !b);
	}
}
