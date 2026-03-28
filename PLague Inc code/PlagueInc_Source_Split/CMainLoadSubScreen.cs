// Extracted from Monolith
public class CMainLoadSubScreen : CLoadSaveSubScreen
{
	private bool isLoading;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(deleteGameButton.onClick, base.OnClickDelete);
	}

	public override void SetActive(bool active)
	{
		base.SetActive(active);
		if (active)
		{
			if (buttons.Count > 0)
			{
				SelectSave(buttons[buttons.Count - 1]);
				loadGameButton.isEnabled = true;
				deleteGameButton.isEnabled = true;
			}
			else
			{
				loadGameButton.isEnabled = false;
				deleteGameButton.isEnabled = false;
			}
		}
	}

	public override void OnDoubleClick()
	{
		OnClickConfirm();
	}

	public override void OnClickConfirm()
	{
		if (CGameManager.game != null)
		{
			CConfirmOverlay cConfirmOverlay = mpConfirm;
			CConfirmOverlay.PressDelegate pressB = ConfirmSelection;
			cConfirmOverlay.ShowLocalised("IG_Confirm_Exit_Title", "IG_Confirm_Exit_Text", "No", "Yes", null, pressB);
		}
		else
		{
			ConfirmSelection();
		}
	}

	public override void ConfirmSelection()
	{
		if (!isLoading)
		{
			mpConfirm.ShowLocalised("IG_Loading_Title", "IG_Loading_Text");
			isLoading = true;
			StartCoroutine(DoLoadGame());
		}
	}

	private IEnumerator DoLoadGame()
	{
		yield return null;
		bool isCustomGame = false;
		if (!CGameManager.LoadGame(selectedSave.saveSlot, ref isCustomGame))
		{
			if (!isCustomGame)
			{
				mpConfirm.ShowLocalised("IG_Error_Loading_Title", "IG_Error_Loading_Text", null, "OK");
			}
		}
		else
		{
			CUIManager.instance.HideOverlay(mpConfirm, -1f);
		}
		isLoading = false;
		TutorialSystem.Instance.ResetAndRewind();
	}
}
