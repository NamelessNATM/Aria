// Extracted from Monolith
public class CMainSpeedSubScreen : CMainSubScreen
{
	public UIPanel listPanel;

	public UILabel diseaseTypeText;

	public UISprite diseaseTypeSprite;

	public UITable diseaseParent;

	public CMainDiseaseSelectButton diseaseTemplate;

	public UIScrollBar diseaseScroll;

	public UITable scoreParent;

	public UIButton rankPrev;

	public UIButton rankNext;

	public UIButton continueButton;

	public OptionsSelector rankSelector;

	private List<CMainDiseaseSelectButton> buttons = new List<CMainDiseaseSelectButton>();

	private ERank rankType = ERank.Friends;

	private Disease.EDiseaseType diseaseType;

	public Disease.EDiseaseType[] allDiseases;

	public SpeedRankObject[] ranks;

	public UILabel bestScoreText;

	public GameObject bestScoreInfo;

	public GameObject bestScoreLocked;

	public GameObject continueLockedIcon;

	public GameObject continueReadyIcon;

	public CControllerCursorAnchor backButtonCursorAnchor;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(continueButton.onClick, Continue);
		rankSelector.AddCallbackDelegate(ChangeRank);
		bestScoreText.text = string.Empty;
		int num = 0;
		for (int i = 0; i < allDiseases.Length; i++)
		{
			CMainDiseaseSelectButton cMainDiseaseSelectButton = diseaseTemplate;
			GameObject gameObject = NGUITools.AddChild(diseaseParent.gameObject, cMainDiseaseSelectButton.gameObject);
			gameObject.name = num++.ToString("D6") + ".Disease Select button - " + allDiseases[i];
			CMainDiseaseSelectButton component = gameObject.GetComponent<CMainDiseaseSelectButton>();
			component.SetDisease(allDiseases[i]);
			component.cursorAnchor.panel = listPanel;
			component.cursorAnchor.left = backButtonCursorAnchor;
			buttons.Add(component);
			EventDelegate.Add(component.uiButton.onClick, OnDiseaseClick);
		}
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			for (int i = 0; i < ranks.Length; i++)
			{
				ranks[i].SetText(string.Empty, string.Empty, string.Empty);
			}
			for (int j = 0; j < buttons.Count; j++)
			{
				bool locked = !CNetworkManager.network.LocalPlayerInfo.GetUnlockedDiseases().Contains(buttons[j].diseaseType);
				buttons[j].SetLocked(locked);
			}
			CMainDiseaseSelectButton cMainDiseaseSelectButton = ((buttons.Count <= 0) ? null : buttons[0]);
			if (cMainDiseaseSelectButton != null)
			{
				SetCurrentDisease(cMainDiseaseSelectButton);
			}
			diseaseParent.Reposition();
			scoreParent.Reposition();
			CGameManager.scores.LoadPersonalData(IGame.GameType.SpeedRun, allDiseases, SetButtonScores);
		}
	}

	private void OnDiseaseClick()
	{
		CMainDiseaseSelectButton component = UIButton.current.GetComponent<CMainDiseaseSelectButton>();
		if (component != null)
		{
			SetCurrentDisease(component);
		}
	}

	private void SetCurrentDisease(CMainDiseaseSelectButton button)
	{
		diseaseType = button.diseaseType;
		diseaseTypeText.text = CGameManager.GetDiseaseNameLoc(diseaseType);
		string text = diseaseType.ToString();
		text = text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
		diseaseTypeSprite.spriteName = text;
		button.GetComponent<UIToggle>().value = true;
		continueButton.isEnabled = !button.locked;
		SetPersonalScore(button.score, button.locked);
		CGameManager.scores.LoadLeaderboardData(IGame.GameType.SpeedRun.ToString().ToLower() + "_" + diseaseType.ToString().ToUpper(), rankType, SetTopScores);
	}

	private void Continue()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		CGameManager.CreateGame(null, diseaseType);
	}

	protected void ChangeRank(bool isNext)
	{
		rankType = (ERank)(int)Enum.Parse(typeof(ERank), rankSelector.Move(isNext));
		CGameManager.scores.LoadLeaderboardData(IGame.GameType.SpeedRun.ToString().ToLower() + "_" + diseaseType.ToString().ToUpper(), rankType, SetTopScores);
	}

	private void SetTopScores(List<IScores.Score> scores)
	{
		for (int i = 0; i < ranks.Length; i++)
		{
			if (i >= scores.Count)
			{
				ranks[i].SetText(string.Empty, string.Empty, string.Empty);
			}
			else
			{
				ranks[i].SetText((i + 1).ToString(), scores[i].GetName(), scores[i].score.ToString());
			}
		}
	}

	private void SetPersonalScore(int score, bool locked)
	{
		if (!locked)
		{
			if (score > 0)
			{
				bestScoreText.text = score.ToString();
			}
			else
			{
				bestScoreText.text = "---";
			}
		}
		bestScoreLocked.gameObject.SetActive(locked);
		bestScoreInfo.gameObject.SetActive(!locked);
		continueLockedIcon.gameObject.SetActive(locked);
		continueReadyIcon.gameObject.SetActive(!locked);
	}

	protected void SetButtonScores(List<IScores.Score> scores)
	{
		IScores.Score score;
		foreach (IScores.Score score2 in scores)
		{
			score = score2;
			if (score.game != IGame.GameType.SpeedRun)
			{
				continue;
			}
			CMainDiseaseSelectButton cMainDiseaseSelectButton = buttons.Find((CMainDiseaseSelectButton b) => b.diseaseType == score.disease);
			if (cMainDiseaseSelectButton != null)
			{
				cMainDiseaseSelectButton.SetScore(score.score, CGameManager.GetSpeedrunScore(score.disease, score.score));
				if (cMainDiseaseSelectButton.diseaseType == diseaseType)
				{
					SetPersonalScore(score.score, cMainDiseaseSelectButton.locked);
				}
			}
		}
	}
}
