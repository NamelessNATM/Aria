// Extracted from Monolith
public class CMainLoadGameButton : MonoBehaviour
{
	private static List<CMainLoadGameButton> mBuffer = new List<CMainLoadGameButton>();

	public UILabel gameName;

	public UILabel diseaseType;

	public UILabel difficulty;

	public UILabel diseaseName;

	public UILabel saveDate;

	public UILabel saveTime;

	public UILabel gameType;

	public UILabel textDash1;

	public UILabel textDash2;

	public UILabel textDash3;

	public static CLoadSaveSubScreen subScreen;

	public ISaves.SaveMetaData save;

	public CControllerCursorAnchor cursorAnchor;

	protected UIButton uiButton;

	internal UIToggle toggle;

	public static void Recycle(CMainLoadGameButton button)
	{
		if (!(button == null))
		{
			button.gameObject.SetActive(value: false);
			mBuffer.Add(button);
		}
	}

	public static CMainLoadGameButton Create(CMainLoadGameButton template)
	{
		CMainLoadGameButton result = null;
		if (mBuffer.Count > 0)
		{
			result = mBuffer[0];
			mBuffer.RemoveAt(0);
		}
		else if (template != null)
		{
			result = UnityEngine.Object.Instantiate(template);
		}
		return result;
	}

	private void Awake()
	{
		uiButton = GetComponent<UIButton>();
		toggle = GetComponent<UIToggle>();
		EventDelegate.Add(uiButton.onClick, OnClick);
	}

	public void SetSave(ISaves.SaveMetaData metaData)
	{
		save = metaData;
		if (save == null)
		{
			gameName.text = CLocalisationManager.GetText("FE_Options_New_Save");
			diseaseType.text = string.Empty;
			difficulty.text = string.Empty;
			diseaseName.text = string.Empty;
			saveDate.text = string.Empty;
			saveTime.text = string.Empty;
			textDash1.text = string.Empty;
			textDash2.text = string.Empty;
			textDash3.text = string.Empty;
		}
		else
		{
			textDash1.text = "-";
			textDash2.text = "-";
			textDash3.text = "-";
			gameName.text = CLocalisationManager.GetText("Save") + " " + save.saveSlot;
			diseaseType.text = CGameManager.GetDiseaseName(save.diseaseType);
			difficulty.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)save.difficulty]);
			diseaseName.text = save.diseaseName;
			saveDate.text = save.date.ToShortDateString();
			saveTime.text = save.date.ToShortTimeString();
		}
	}

	private void OnClick()
	{
		subScreen.OnSelectGameButtonClicked(this);
	}
}
