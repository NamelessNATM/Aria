// Extracted from Monolith
public class CResultScreen : IGameScreen
{
	public UIButton continueButton;

	public GameObject[] endingSprites;

	public UILabel resultTitle;

	public UILabel resultDescription;

	public GameObject bgVamp;

	public GameObject bgStandard;

	public override void Initialise()
	{
		base.Initialise();
		if (continueButton != null)
		{
			EventDelegate.Set(continueButton.onClick, GoToEndScreen);
		}
	}

	private void Update()
	{
		CSteamControllerManager instance = CSteamControllerManager.instance;
		if (instance.GetActionDown(ESteamControllerDigitalAction.menu_select) || instance.GetActionDown(ESteamControllerDigitalAction.menu_back))
		{
			GoToEndScreen();
		}
	}

	public virtual void SetEnding(Disease d, int endID)
	{
		if (d.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			if ((bool)bgVamp)
			{
				bgVamp.SetActive(value: true);
				bgStandard.SetActive(value: false);
			}
		}
		else if ((bool)bgVamp)
		{
			bgVamp.SetActive(value: false);
			bgStandard.SetActive(value: true);
		}
		UpdateEndingSprite(endID);
		if (World.instance.gameWon && World.instance.winner == d)
		{
			resultTitle.text = CLocalisationManager.GetText("FE_EndGame_Title_Victory");
			if (d.shadowDayDone)
			{
				resultDescription.text = CLocalisationManager.GetText("%@ has corrupted humanity.\\nVampires rule the world now!").Replace("%@", d.name);
			}
			else if (d.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				resultDescription.text = CLocalisationManager.GetText("%@ has corrupted humanity.\\nThe world falls into shadow.").Replace("%@", d.name);
			}
			else if (d.zdayOrDone)
			{
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Necroa_2").Replace("%name", d.name);
			}
			else if (d.daysToGameWin <= 0)
			{
				if (d.diseaseType == Disease.EDiseaseType.NEURAX)
				{
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Neurax_Enslaved").Replace("%name", d.name);
				}
				else if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
				{
					resultDescription.text = CLocalisationManager.GetText("%@ has created The Planet of the Apes").Replace("%@", d.name);
				}
				else
				{
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Default_2").Replace("%name", d.name);
				}
				Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
				if (currentLoadedScenario != null && !string.IsNullOrEmpty(currentLoadedScenario.scenarioInformation.scenEndGameTagline) && currentLoadedScenario.scenarioInformation.scenEndGameTagline != "0")
				{
					resultDescription.text = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenEndGameTagline).Replace("%@", d.name);
				}
			}
			else if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU && d.apeTotalInfected > 100f)
			{
				resultDescription.text = CLocalisationManager.GetText("%@ has destroyed all of humanity.\\nThe planet belongs to the apes now!").Replace("%@", d.name);
			}
			else
			{
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Default_2").Replace("%name", d.name);
			}
		}
		else
		{
			resultTitle.text = CLocalisationManager.GetText("FE_EndGame_Title_Defeat");
			if (d.shadowPlagueActive)
			{
				resultDescription.text = CLocalisationManager.GetText("The Vampires and %@ have been eradicated").Replace("%@", d.name);
			}
			else if (d.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				resultDescription.text = CLocalisationManager.GetText("Humanity defeats the Vampires");
			}
			else if (d.zdayOrDone)
			{
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Defeat_Necroa_5").Replace("%name", d.name);
			}
			else if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU && d.apeTotalInfected > 100f && d.cureCompletePercent < 0.99f)
			{
				resultDescription.text = CLocalisationManager.GetText("%@ has killed all its hosts!\\nApes and humans face an uncertain future").Replace("%@", d.name);
			}
			else if (!d.cureFlag)
			{
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Defeat_Neurax").Replace("%name", d.name);
			}
			else if (d.diseaseType == Disease.EDiseaseType.SIMIAN_FLU && d.apeTotalInfected > 100f)
			{
				resultDescription.text = CLocalisationManager.GetText("%@ has been eradicated.\\nApes and humans face an uncertain future").Replace("%@", d.name);
			}
			else
			{
				resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Defeat").Replace("%name", d.name);
			}
		}
	}

	private void UpdateEndingSprite(int endID)
	{
		if (endID < 0 || endID >= endingSprites.Length)
		{
			endID = -1;
			UnityEngine.Debug.LogError("Incorrect Ending ID");
		}
		for (int i = 0; i < endingSprites.Length; i++)
		{
			endingSprites[i].SetActive(i == endID);
		}
	}

	public void GoToEndScreen()
	{
		if (CGameManager.IsMultiplayerGame)
		{
			CInterfaceManager.instance.Cleanup();
			CUIManager.instance.SetActiveScreen("MP_EndScreen", 0f, 0f);
		}
		else
		{
			CUIManager.instance.SetActiveScreen("EndScreen", 0f, 0f);
		}
	}
}
