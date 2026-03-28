// Extracted from Monolith
public class CLoadSaveSubScreen : CMainSubScreen
{
	public CMainLoadGameButton buttonPrefab;

	public UITable buttonContainer;

	public UIButton loadGameButton;

	public UIButton deleteGameButton;

	public GameObject saveDescriptionPanel;

	public UITexture picture;

	public UILabel cureProgress;

	public UILabel deathPercent;

	public UILabel infectedPercent;

	public UILabel difficulty;

	public UILabel gameName;

	public UILabel diseaseName;

	public UILabel plagueType;

	public UILabel gameType;

	public CConfirmOverlay mpConfirm;

	protected ISaves.SaveMetaData selectedSave;

	protected CMainLoadGameButton selectedButton;

	protected List<CMainLoadGameButton> buttons = new List<CMainLoadGameButton>();

	public UIScrollBar scrollBar;

	public UIDraggablePanel dragPanel;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(loadGameButton.onClick, OnClickConfirm);
		mpConfirm = CUIManager.instance.redConfirmOverlay;
	}

	public override void Setup()
	{
		base.Setup();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			CMainLoadGameButton.subScreen = this;
			SetupButtons();
			StartCoroutine(SetScroll());
		}
	}

	private IEnumerator SetScroll()
	{
		yield return null;
		scrollBar.value = 0f;
	}

	public virtual void OnClickConfirm()
	{
	}

	public virtual void ConfirmSelection()
	{
	}

	public virtual void OnDoubleClick()
	{
	}

	protected virtual void SetupButtons()
	{
		List<ISaves.SaveMetaData> savedGames = CGameManager.saves.GetSavedGames();
		int i;
		for (i = 0; i < savedGames.Count; i++)
		{
			CMainLoadGameButton cMainLoadGameButton;
			if (i < buttons.Count)
			{
				cMainLoadGameButton = buttons[i];
			}
			else
			{
				cMainLoadGameButton = CMainLoadGameButton.Create(buttonPrefab);
				buttons.Add(cMainLoadGameButton);
			}
			cMainLoadGameButton.transform.parent = buttonContainer.transform;
			cMainLoadGameButton.transform.localScale = Vector3.one;
			cMainLoadGameButton.transform.localPosition = Vector3.zero;
			cMainLoadGameButton.SetSave(savedGames[i]);
			cMainLoadGameButton.name = (savedGames.Count - i).ToString("D6") + ".Save";
			cMainLoadGameButton.cursorAnchor.panel = buttonContainer.mPanel;
			UIButtonMessage uIButtonMessage = cMainLoadGameButton.gameObject.GetComponent<UIButtonMessage>();
			if (!uIButtonMessage)
			{
				uIButtonMessage = cMainLoadGameButton.gameObject.AddComponent<UIButtonMessage>();
			}
			uIButtonMessage.trigger = UIButtonMessage.Trigger.OnDoubleClick;
			uIButtonMessage.target = base.gameObject;
			uIButtonMessage.functionName = "OnDoubleClick";
		}
		while (i < buttons.Count)
		{
			CMainLoadGameButton cMainLoadGameButton = buttons[i];
			cMainLoadGameButton.transform.parent = null;
			CMainLoadGameButton.Recycle(cMainLoadGameButton);
			buttons.RemoveAt(i);
			i--;
			i++;
		}
		buttonContainer.Reposition();
		if ((bool)dragPanel)
		{
			dragPanel.ResetPosition();
		}
	}

	public void OnSelectGameButtonClicked(CMainLoadGameButton button)
	{
		SelectSave(button);
	}

	public void OnClickDelete()
	{
		if (selectedSave != null)
		{
			CConfirmOverlay cConfirmOverlay = mpConfirm;
			CConfirmOverlay.PressDelegate pressB = DoDelete;
			cConfirmOverlay.ShowLocalised("FE_Save_Game_Confirm_Title", "FE_Save_Game_Confirm_Text", "No", "Yes", null, pressB);
		}
	}

	protected void DoDelete()
	{
		CGameManager.saves.DeleteGame(selectedSave.saveSlot);
		for (int i = 0; i < buttons.Count; i++)
		{
			if (buttons[i].save != null && buttons[i].save.saveSlot == selectedSave.saveSlot)
			{
				UnityEngine.Object.Destroy(buttons[i].gameObject);
				buttons.RemoveAt(i);
				i--;
			}
		}
		selectedSave = null;
		NGUITools.SetActive(saveDescriptionPanel, state: false);
		buttonContainer.Reposition();
		deleteGameButton.isEnabled = false;
		loadGameButton.isEnabled = false;
	}

	protected void SelectSave(CMainLoadGameButton button)
	{
		if ((bool)selectedButton)
		{
			selectedButton.toggle.Set(state: false);
		}
		button.toggle.Set(state: true);
		deleteGameButton.isEnabled = true;
		loadGameButton.isEnabled = true;
		selectedButton = button;
		selectedSave = button.save;
		if (selectedSave != null)
		{
			if (selectedSave.valid)
			{
				NGUITools.SetActive(saveDescriptionPanel, state: true);
				gameName.text = CLocalisationManager.GetText("Save") + " " + selectedSave.saveSlot;
				gameType.text = CLocalisationManager.GetText(CGameManager.GameTypeNames[selectedSave.gameType]);
				plagueType.text = CGameManager.GetDiseaseName(selectedSave.diseaseType);
				difficulty.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)selectedSave.difficulty]);
				diseaseName.text = selectedSave.diseaseName;
				cureProgress.text = selectedSave.curePercent + "%";
				deathPercent.text = selectedSave.deadPercent + "%";
				infectedPercent.text = selectedSave.infectedPercent + "%";
				Texture2D texture = CGameManager.saves.GetTexture(selectedSave.saveSlot);
				picture.mainTexture = texture;
			}
			else
			{
				DoDelete();
				mpConfirm.ShowLocalised("FE_Save_Game_Change_Title", "FE_Save_Game_Change_Text", null, "OK");
			}
		}
		else
		{
			NGUITools.SetActive(saveDescriptionPanel, state: false);
		}
	}
}
