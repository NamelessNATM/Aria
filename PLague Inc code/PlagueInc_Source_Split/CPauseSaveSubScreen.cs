// Extracted from Monolith
public class CPauseSaveSubScreen : CLoadSaveSubScreen
{
	public bool isGameSavedDuringThisPlaythrough;

	private bool isSaving;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(deleteGameButton.onClick, base.OnClickDelete);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			CMainLoadGameButton.subScreen = this;
			SelectSave(buttons[0]);
		}
	}

	protected override void SetupButtons()
	{
		List<ISaves.SaveMetaData> savedGames = CGameManager.saves.GetSavedGames();
		int i;
		for (i = -1; i < savedGames.Count; i++)
		{
			CMainLoadGameButton cMainLoadGameButton;
			if (i + 1 < buttons.Count)
			{
				cMainLoadGameButton = buttons[i + 1];
			}
			else
			{
				cMainLoadGameButton = CMainLoadGameButton.Create(buttonPrefab);
				buttons.Add(cMainLoadGameButton);
			}
			cMainLoadGameButton.transform.parent = buttonContainer.transform;
			cMainLoadGameButton.transform.localScale = Vector3.one;
			cMainLoadGameButton.transform.localPosition = Vector3.zero;
			if (i < 0)
			{
				cMainLoadGameButton.SetSave(null);
				cMainLoadGameButton.name = "000000.Save";
			}
			else
			{
				cMainLoadGameButton.SetSave(savedGames[i]);
				cMainLoadGameButton.name = (savedGames.Count - i).ToString("D6") + ".Save";
			}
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
		for (i++; i < buttons.Count; i++)
		{
			CMainLoadGameButton cMainLoadGameButton = buttons[i];
			cMainLoadGameButton.transform.parent = null;
			CMainLoadGameButton.Recycle(cMainLoadGameButton);
			buttons.RemoveAt(i);
			i--;
		}
		buttonContainer.Reposition();
	}

	public override void OnDoubleClick()
	{
		OnClickConfirm();
	}

	public override void OnClickConfirm()
	{
		if (selectedSave != null)
		{
			CConfirmOverlay cConfirmOverlay = mpConfirm;
			CConfirmOverlay.PressDelegate pressB = ConfirmSelection;
			cConfirmOverlay.ShowLocalised("IG_Confirm_Save_Title", "IG_Confirm_Save_Text", "No", "Yes", null, pressB);
		}
		else
		{
			ConfirmSelection();
		}
	}

	public override void ConfirmSelection()
	{
		if (!isSaving)
		{
			mpConfirm.ShowLocalised("IG_Saving_Title", "IG_Saving_Text");
			isSaving = true;
			StartCoroutine(DoSaveGame());
		}
	}

	private IEnumerator DoSaveGame()
	{
		yield return null;
		bool requiresNew = false;
		int slot2 = 0;
		if (selectedButton.save == null)
		{
			requiresNew = true;
			ISaves.SaveMetaData save = CGameManager.game.SaveGame(0);
			selectedButton.SetSave(save);
			slot2 = save.saveSlot;
		}
		else
		{
			slot2 = selectedButton.save.saveSlot;
			selectedButton.SetSave(CGameManager.game.SaveGame(selectedButton.save.saveSlot));
		}
		List<ISaves.SaveMetaData> saveGames = CGameManager.saves.GetSavedGames();
		CMainLoadGameButton button4 = null;
		for (int i = 0; i < saveGames.Count; i++)
		{
			button4 = buttons[i];
			button4.name = (buttons.Count - i).ToString("D6") + ".Save";
			button4.gameObject.SetActive(value: true);
			button4.SetSave(saveGames[i]);
			if (button4.save.saveSlot == slot2)
			{
				SelectSave(button4);
			}
		}
		if (requiresNew)
		{
			GameObject ob = NGUITools.AddChild(buttonContainer.gameObject, buttonPrefab.gameObject);
			button4 = ob.GetComponent<CMainLoadGameButton>();
			button4.name = "000000.Save";
			button4.SetSave(null);
			button4.cursorAnchor.panel = buttonContainer.mPanel;
			buttons.Add(button4);
		}
		else if (buttons.Count > saveGames.Count)
		{
			button4 = buttons[saveGames.Count];
			button4.name = "000000.Save";
			button4.SetSave(null);
		}
		buttonContainer.Reposition();
		isSaving = false;
		isGameSavedDuringThisPlaythrough = true;
		mpConfirm.ShowLocalised("FE_Options_Save", "FE_Saved_Successfully", null, "OK");
	}
}
