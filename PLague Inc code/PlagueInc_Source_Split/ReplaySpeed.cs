// Extracted from Monolith
	private enum ReplaySpeed
	{
		PAUSED = 0,
		PLAY = 4,
		FAST = 8,
		SUPER_FAST = 15
	}

	private Disease disease;

	private CConfirmOverlay confirm;

	private bool replayStarted;

	private float countryChange;

	private int lastReplayTurn = -1;

	private float restartTime;

	public float countryChangeSpeed = 1f;

	public string nonSimianShareLink = "http://www.ndemiccreations.com/en/25-plague-inc-evolved";

	public string simianShareLink = "http://l.ndemiccreations.com/pota_social_share";

	[Header("UI Elements")]
	public UILabel replayTurnLabel;

	public UILabel time;

	public UILabel difficulty;

	public UILabel cureProgress;

	public UILabel geneticComplexity;

	public UILabel plagueType;

	public UILabel gameType;

	public UILabel totalScore;

	public UILabel scoreLabel;

	public UILabel mainTitle;

	public UILabel resultTitle;

	public UILabel resultDescription;

	public UIButton retry;

	public UIButton exit;

	public UISprite background;

	public UILabel shareMessageLabel;

	public GameObject difficultyParent;

	public GameObject zombieParent;

	public GameObject simianBottomPanel;

	public GameObject nonSimianBottomPanel;

	public UILabel healthyText;

	public UILabel infectedText;

	public UILabel deadText;

	public UILabel zombieText;

	public UILabel apeHealthyText;

	public UILabel apeInfectedText;

	public UILabel apeDeadText;

	public UIImageButton shareFacebook;

	public UIImageButton shareEmail;

	public UIImageButton shareTwitter;

	public UIImageButton restartReplay;

	public UIToggle pauseReplayTgl;

	public UIToggle playReplayTgl;

	public UIToggle fastReplayTgl;

	public UIToggle superFastReplayTgl;

	public UISprite[] scoreBiohazardMarks;

	private int[] scoreThresholds = new int[5] { 40, 2500, 5000, 30000, 100000 };

	public GameObject[] scenarioScoreBiohazardMarks;

	public GameObject scenarioBiohazardContainer;

	public GameObject biohazardContainer;

	public GameObject replayButtonContainer;

	public GameObject noReplayAvailableContainer;

	public GameObject graphParent;

	public GameObject graphButtons;

	public GameObject mapParent;

	private CConfirmOverlay rateModal;

	private bool gameWasWon;

	private string socialTxt = string.Empty;

	private Action<CActionManager.ActionType> inputSpeed1Action;

	private Action<CActionManager.ActionType> inputSpeed2Action;

	private Action<CActionManager.ActionType> inputSpeed3Action;

	public CUIManager.Unlock Unlocked { get; set; }

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(retry.onClick, OnClickRetry);
		EventDelegate.Set(exit.onClick, OnClickExit);
		EventDelegate.Set(shareFacebook.onClick, OnClickShareFacebook);
		EventDelegate.Set(shareTwitter.onClick, OnClickShareTwitter);
		EventDelegate.Set(shareEmail.onClick, OnClickShareEmail);
		EventDelegate.Set(restartReplay.onClick, OnClickRestartReplay);
		inputSpeed1Action = delegate
		{
			SetReplaySpeed(ReplaySpeed.PLAY);
		};
		inputSpeed2Action = delegate
		{
			SetReplaySpeed(ReplaySpeed.FAST);
		};
		inputSpeed3Action = delegate
		{
			SetReplaySpeed(ReplaySpeed.SUPER_FAST);
		};
		CActionManager.instance.AddListener("INPUT_SPEED1", inputSpeed1Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED2", inputSpeed2Action, base.gameObject);
		CActionManager.instance.AddListener("INPUT_SPEED3", inputSpeed3Action, base.gameObject);
		confirm = CUIManager.instance.redConfirmOverlay;
		rateModal = CUIManager.instance.rateModal;
	}

	public void RateScenario(bool positive, ScenarioInformation scenario)
	{
		SteamUGCHandler steamUGCHandler = new SteamUGCHandler();
		steamUGCHandler.SetItemVote(ulong.Parse(scenario.id), positive ? 1 : (-1), delegate
		{
			UnityEngine.Debug.Log("Custom Scenario Vote successful");
		});
	}

	public override void SetActive(bool active)
	{
		if (active)
		{
			gameWasWon = World.instance.gameWon;
			Camera_Zoom.instance.SetCameraToDefault();
			disease = CNetworkManager.network.LocalPlayerInfo.disease;
			if (World.instance is MPWorld && disease != World.instance.winner)
			{
				gameWasWon = false;
			}
			replayTurnLabel.text = string.Empty;
			if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				nonSimianBottomPanel.SetActive(value: false);
				simianBottomPanel.SetActive(value: true);
				Transform transform = simianBottomPanel.transform.FindChild("Humans");
				healthyText = transform.FindChild("Healthy").FindChild("Text_Healthy_Num").GetComponent<UILabel>();
				infectedText = transform.FindChild("Infected").FindChild("Text_Infected_Num").GetComponent<UILabel>();
				deadText = transform.FindChild("Dead").FindChild("Text_Dead_Num").GetComponent<UILabel>();
				apeHealthyText.text = "0";
				apeInfectedText.text = "0";
				apeDeadText.text = "0";
			}
			else
			{
				nonSimianBottomPanel.SetActive(value: true);
				simianBottomPanel.SetActive(value: false);
				Transform transform2 = nonSimianBottomPanel.transform.FindChild("Humans");
				healthyText = transform2.FindChild("Healthy").FindChild("Text_Healthy_Num").GetComponent<UILabel>();
				infectedText = transform2.FindChild("Infected").FindChild("Text_Infected_Num").GetComponent<UILabel>();
				deadText = transform2.FindChild("Dead").FindChild("Text_Dead_Num").GetComponent<UILabel>();
			}
			if (healthyText == null || infectedText == null || deadText == null)
			{
				UnityEngine.Debug.LogError("Unable to update UI object references for healthy, infected, dead, prefab links might be broken or game object names are modified");
			}
			zombieParent.SetActive(disease.diseaseType == Disease.EDiseaseType.NECROA);
			healthyText.text = "0";
			infectedText.text = "0";
			deadText.text = "0";
			zombieText.text = "0";
			replayTurnLabel.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", "0");
			if (gameWasWon)
			{
				background.spriteName = "Red_Bg_01";
				mainTitle.text = CLocalisationManager.GetText("FE_EndGame_MainTitle_Victory");
				if (disease.zdayOrDone)
				{
					socialTxt = CLocalisationManager.GetText("Social_End_Game_Win_Necroa");
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Necroa_2").Replace("%name", disease.name);
				}
				else if (disease.daysToGameWin <= 0)
				{
					if (disease.diseaseType == Disease.EDiseaseType.NEURAX)
					{
						socialTxt = CLocalisationManager.GetText("Social_End_Game_Win_Enslaved");
						mainTitle.text = CLocalisationManager.GetText("FE_EndGame_MainTitle_Victory_Enslaved");
						resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Neurax_Enslaved").Replace("%name", disease.name);
					}
					else if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
					{
						socialTxt = CLocalisationManager.GetText("Social_End_Game_Win_Simian_Flu");
					}
					else
					{
						socialTxt = CLocalisationManager.GetText("Social_End_Game_Win");
						resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Default_2").Replace("%name", disease.name);
					}
					Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
					if (currentLoadedScenario != null && !string.IsNullOrEmpty(currentLoadedScenario.scenarioInformation.scenEndGameTagline) && currentLoadedScenario.scenarioInformation.scenEndGameTagline != "0")
					{
						resultDescription.text = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenEndGameTagline).Replace("%@", disease.name);
					}
					if (currentLoadedScenario != null && !string.IsNullOrEmpty(currentLoadedScenario.scenarioInformation.scenEndGameScreenTitlePc) && currentLoadedScenario.scenarioInformation.scenEndGameScreenTitlePc != "0")
					{
						mainTitle.text = CLocalisationManager.GetText(currentLoadedScenario.scenarioInformation.scenEndGameScreenTitlePc).Replace("%@", disease.name);
					}
				}
				else
				{
					if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
					{
						socialTxt = CLocalisationManager.GetText("Social_End_Game_Win_Simian_Flu");
					}
					else
					{
						socialTxt = CLocalisationManager.GetText("Social_End_Game_Win");
					}
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Victory_Default_2").Replace("%name", disease.name);
				}
				resultTitle.text = CLocalisationManager.GetText("FE_EndGame_Title_Victory");
			}
			else
			{
				background.spriteName = "Blue_Bg_01";
				mainTitle.text = CLocalisationManager.GetText("FE_EndGame_MainTitle_Defeat");
				resultTitle.text = CLocalisationManager.GetText("FE_EndGame_Title_Defeat");
				if (disease.zdayOrDone)
				{
					socialTxt = CLocalisationManager.GetText("Social_End_Game_Lose_Necroa");
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Defeat_Necroa_5").Replace("%name", disease.name);
				}
				else if (!disease.cureFlag)
				{
					socialTxt = CLocalisationManager.GetText("Social_End_Game_Lose");
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Defeat_Neurax").Replace("%name", disease.name);
				}
				else
				{
					socialTxt = CLocalisationManager.GetText("Social_End_Game_Lose_Cure");
					resultDescription.text = CLocalisationManager.GetText("FE_EndGame_Defeat").Replace("%name", disease.name);
				}
				if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
				{
					socialTxt = CLocalisationManager.GetText("Social_End_Game_Loose_Simian_Flu");
				}
			}
			if (CGameManager.gameType == IGame.GameType.Official || CGameManager.gameType == IGame.GameType.Custom)
			{
				Scenario currentLoadedScenario2 = CGameManager.game.CurrentLoadedScenario;
				if (currentLoadedScenario2 == null)
				{
					UnityEngine.Debug.LogError("ERROR: MISSING SCENARIO!");
					shareMessageLabel.text = socialTxt.Replace("%name", disease.name).Replace("%plague", CGameManager.GetDiseaseName(disease.diseaseType)).Replace("%days", disease.turnNumber.ToString());
				}
				else
				{
					if (World.instance.gameWon)
					{
						socialTxt = CLocalisationManager.GetText("My %@, called %@ just won the %@ scenario in Plague Inc.");
					}
					else
					{
						socialTxt = CLocalisationManager.GetText("My %@, called %@ just lost the %@ scenario in Plague Inc.");
					}
					socialTxt = CUtils.ReplaceTokens(socialTxt, "%@", new string[3]
					{
						CGameManager.GetDiseaseNameLoc(disease.diseaseType),
						disease.name,
						CLocalisationManager.GetText(currentLoadedScenario2.scenarioInformation.scenTitle)
					});
					shareMessageLabel.text = socialTxt;
				}
			}
			else
			{
				shareMessageLabel.text = socialTxt.Replace("%name", disease.name).Replace("%plague", CGameManager.GetDiseaseName(disease.diseaseType)).Replace("%days", disease.turnNumber.ToString());
			}
			if (disease != null)
			{
				time.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", disease.turnNumber.ToString());
				difficulty.text = CLocalisationManager.GetText(CGameManager.DifficultyNames[(uint)disease.difficulty]);
				cureProgress.text = CLocalisationManager.GetText("FE_EndGame_CureProgress").Replace("%amount", Mathf.FloorToInt(Mathf.Clamp(disease.cureCompletePercent * 100f, 0f, 100f)).ToString());
				int num = Mathf.FloorToInt(disease.globalSeverity * (float)(disease.evoPoints * 2 + disease.evoPointsSpent));
				if (num > 18000)
				{
					geneticComplexity.text = CLocalisationManager.GetText("Complex");
				}
				else if (num > 6000)
				{
					geneticComplexity.text = CLocalisationManager.GetText("Standard");
				}
				else
				{
					geneticComplexity.text = CLocalisationManager.GetText("Simple");
				}
				plagueType.text = CGameManager.GetDiseaseNameLoc(disease.diseaseType);
				int num2 = 0;
				if (CGameManager.gameType == IGame.GameType.SpeedRun)
				{
					biohazardContainer.SetActive(value: true);
					scenarioBiohazardContainer.SetActive(value: false);
					num2 = disease.turnNumber;
					scoreLabel.text = CLocalisationManager.GetText("Time") + CLocalisationManager.GetText("(Days)");
					difficultyParent.SetActive(value: false);
					int speedrunScore = CGameManager.GetSpeedrunScore(disease.diseaseType, num2);
					for (int i = 0; i < scoreBiohazardMarks.Length; i++)
					{
						scoreBiohazardMarks[i].gameObject.SetActive(value: true);
						scoreBiohazardMarks[i].alpha = ((i >= speedrunScore || !World.instance.gameWon) ? 0.25f : 1f);
					}
				}
				else if (CGameManager.game.CurrentLoadedScenario != null)
				{
					biohazardContainer.SetActive(value: false);
					scenarioBiohazardContainer.SetActive(value: true);
					int[] scenarioRatingBands = CGameManager.ScenarioRatingBands;
					num2 = disease.GetScore(World.instance.gameWon, scenario: true);
					scoreLabel.text = CLocalisationManager.GetText("IG_Total_Score");
					difficultyParent.SetActive(value: true);
					for (int j = 0; j < scenarioScoreBiohazardMarks.Length && j < scenarioRatingBands.Length; j++)
					{
						if (World.instance.gameWon)
						{
							if (j == 0 || num2 >= scenarioRatingBands[j])
							{
								NGUITools.SetActive(scenarioScoreBiohazardMarks[j], state: true);
							}
							else
							{
								NGUITools.SetActive(scenarioScoreBiohazardMarks[j], state: false);
							}
						}
						else
						{
							NGUITools.SetActive(scenarioScoreBiohazardMarks[j], state: false);
						}
					}
				}
				else
				{
					biohazardContainer.SetActive(value: true);
					scenarioBiohazardContainer.SetActive(value: false);
					num2 = disease.GetScore(World.instance.gameWon, scenario: false);
					scoreLabel.text = CLocalisationManager.GetText("IG_Total_Score");
					difficultyParent.SetActive(value: true);
					for (int k = 0; k < scoreBiohazardMarks.Length && k < scoreThresholds.Length; k++)
					{
						scoreBiohazardMarks[k].gameObject.SetActive(value: true);
						if (World.instance.gameWon)
						{
							if (k == 0 || num2 >= scoreThresholds[k])
							{
								scoreBiohazardMarks[k].alpha = 1f;
							}
							else
							{
								scoreBiohazardMarks[k].alpha = 0.25f;
							}
						}
						else if (k == 0 && num2 >= scoreThresholds[k])
						{
							scoreBiohazardMarks[k].alpha = 1f;
						}
						else
						{
							scoreBiohazardMarks[k].alpha = 0.25f;
						}
					}
				}
				totalScore.text = num2.ToString();
				gameType.text = CLocalisationManager.GetText(CGameManager.GameTypeNames[CGameManager.gameType]);
			}
			SetGraphExclusive("Population");
			graphParent.SetActive(value: false);
			graphButtons.SetActive(value: false);
			mapParent.SetActive(value: true);
			populationToggle.SetOpen(b: true);
			diseaseToggle.SetOpen(b: true);
			cureToggle.SetOpen(b: true);
			WorldMapController.instance.SetSelectedCountry();
			if (CGameManager.game.HasReplayData)
			{
				replayButtonContainer.SetActive(value: true);
				noReplayAvailableContainer.SetActive(value: false);
				Invoke("StartReplay", 0.1f);
			}
			else if (mapParent.activeSelf)
			{
				replayButtonContainer.SetActive(value: false);
				noReplayAvailableContainer.SetActive(value: true);
				RefreshData();
				ToggleGraph();
			}
			if (CGameManager.IsMultiplayerGame)
			{
				retry.gameObject.SetActive(value: false);
			}
			else
			{
				retry.gameObject.SetActive(value: true);
			}
			if (CGameManager.gameType == IGame.GameType.Tutorial)
			{
				TutorialSystem.RegisterInterface(this);
				if (gameWasWon)
				{
					TutorialSystem.MarkModuleComplete("31A");
					TutorialSystem.MarkModuleComplete("31B");
					TutorialSystem.MarkModuleComplete("31C");
					TutorialSystem.MarkModuleComplete("33A");
					TutorialSystem.MarkModuleComplete("33B");
					TutorialSystem.CheckModule(() => true, "29A", updateSection: true);
				}
				else
				{
					TutorialSystem.MarkModuleComplete("29A");
					TutorialSystem.MarkModuleComplete("29B");
					TutorialSystem.MarkModuleComplete("29C");
					TutorialSystem.MarkModuleComplete("32A");
					TutorialSystem.MarkModuleComplete("32B");
					TutorialSystem.CheckModule(() => true, "31A", updateSection: true);
				}
			}
			if (CGameManager.gameType == IGame.GameType.Classic && CGameManager.game.Difficulty == 1 && !COptionsManager.instance.mbPityMode && !gameWasWon)
			{
				int pityModeStatus = COptionsManager.instance.GetPityModeStatus(disease.diseaseType);
				int pityModeStatus2 = COptionsManager.instance.GetPityModeStatus(disease.diseaseType);
				if (pityModeStatus2 >= 0)
				{
					if (pityModeStatus2 >= 2)
					{
						CUIManager.instance.redConfirmOverlay.ShowLocalised("FE_Options_Pity_Mode", "FE_Options_Gameplay_Tooltip_Pity_Mode", "Yes", "No", TurnOnPityMode);
						pityModeStatus2 = -1;
					}
					else
					{
						pityModeStatus2++;
					}
					COptionsManager.instance.SetPityModeStatus(disease.diseaseType, pityModeStatus2);
				}
			}
		}
		base.SetActive(active);
	}

	private void TurnOnPityMode()
	{
		COptionsManager.instance.PityMode = EState.On;
	}

	private void Update()
	{
		countryChange -= Time.deltaTime;
		if (countryChange < 0f)
		{
			countryChange += countryChangeSpeed;
			if ((bool)CInterfaceManager.instance)
			{
				CInterfaceManager.instance.UpdateCountryState();
			}
			if (disease != null)
			{
				healthyText.text = disease.totalUninfected.ToString();
				infectedText.text = disease.totalInfected.ToString();
				deadText.text = disease.totalDead.ToString();
				if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
				{
					apeHealthyText.text = disease.apeTotalHealthy.ToString();
					apeInfectedText.text = disease.apeTotalInfected.ToString();
					apeDeadText.text = disease.apeTotalDead.ToString();
				}
				else
				{
					zombieText.text = disease.totalZombie.ToString();
				}
			}
		}
		if (World.instance != null && replayStarted && lastReplayTurn != World.instance.DiseaseTurn)
		{
			lastReplayTurn = World.instance.DiseaseTurn;
			replayTurnLabel.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", lastReplayTurn.ToString());
		}
	}

	public void ToggleGraph()
	{
		if (mapParent.activeSelf)
		{
			RefreshData();
			graphParent.SetActive(value: true);
			graphButtons.SetActive(value: true);
			mapParent.SetActive(value: false);
		}
		else if (!CGameManager.game.HasReplayData)
		{
			CConfirmOverlay cConfirmOverlay = confirm;
			CConfirmOverlay.PressDelegate pressA = delegate
			{
				confirm.Hide();
			};
			cConfirmOverlay.ShowLocalised("IG_Cloud_Save_Replay_Title", "IG_Cloud_Save_Replay_Text", "OK", null, pressA);
		}
		else
		{
			graphParent.SetActive(value: false);
			graphButtons.SetActive(value: false);
			mapParent.SetActive(value: true);
		}
	}

	private void StartReplay()
	{
		CGameManager.game.ReplayGame();
		SetReplaySpeed(ReplaySpeed.PLAY);
		disease = CNetworkManager.network.LocalPlayerInfo.disease;
		replayStarted = true;
		restartTime = Time.realtimeSinceStartup;
	}

	private void SetReplaySpeed(ReplaySpeed speed)
	{
		pauseReplayTgl.value = speed == ReplaySpeed.PAUSED;
		playReplayTgl.value = speed == ReplaySpeed.PLAY;
		fastReplayTgl.value = speed == ReplaySpeed.FAST;
		superFastReplayTgl.value = speed == ReplaySpeed.SUPER_FAST;
		CGameManager.game.SetSpeed((int)speed);
	}

	public void OnClickPauseReplay()
	{
		Analytics.Event("ReplaySpeed", "Pause");
		CGameManager.game.SetSpeed(0);
	}

	public void OnClickPlayReplay()
	{
		Analytics.Event("ReplaySpeed", "Normal");
		CGameManager.game.SetSpeed(4);
	}

	public void OnClickFastReplay()
	{
		Analytics.Event("ReplaySpeed", "Fast");
		CGameManager.game.SetSpeed(8);
	}

	public void OnClickSuperFastReplay()
	{
		Analytics.Event("ReplaySpeed", "SuperFast");
		CGameManager.game.SetSpeed(15);
	}

	public void OnClickRestartReplay()
	{
		if (CGameManager.game.HasReplayData && Time.realtimeSinceStartup - restartTime > 1f && replayStarted && lastReplayTurn > 0)
		{
			replayStarted = false;
			restartTime = Time.realtimeSinceStartup;
			CInterfaceManager.instance.Cleanup();
			replayTurnLabel.text = CLocalisationManager.GetText("FE_EndGame_Days").Replace("%days", "0");
			Invoke("StartReplay", 0.1f);
		}
	}

	public void OnClickShareFacebook()
	{
		if (!TutorialSystem.IsModuleActive(string.Empty))
		{
			Analytics.Event("EndScreen Share Facebook" + ((disease == null) ? string.Empty : (" " + disease.diseaseType)));
			if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				CSocialShare.instance.ShareMessageFacebook(shareMessageLabel.text, simianShareLink);
			}
			else
			{
				CSocialShare.instance.ShareMessageFacebook(shareMessageLabel.text, nonSimianShareLink);
			}
		}
	}

	public void OnClickShareEmail()
	{
		if (!TutorialSystem.IsModuleActive(string.Empty))
		{
			Analytics.Event("EndScreen Share Email" + ((disease == null) ? string.Empty : (" " + disease.diseaseType)));
			if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				CSocialShare.instance.ShareMessageEmail(shareMessageLabel.text, simianShareLink);
			}
			else
			{
				CSocialShare.instance.ShareMessageEmail(shareMessageLabel.text, nonSimianShareLink);
			}
		}
	}

	public void OnClickShareTwitter()
	{
		if (!TutorialSystem.IsModuleActive(string.Empty))
		{
			Analytics.Event("EndScreen Share Twitter" + ((disease == null) ? string.Empty : (" " + disease.diseaseType)));
			if (disease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				CSocialShare.instance.ShareMessageTwitter(shareMessageLabel.text, simianShareLink);
			}
			else
			{
				CSocialShare.instance.ShareMessageTwitter(shareMessageLabel.text, nonSimianShareLink);
			}
		}
	}

	public void OnClickRetry()
	{
		IGame.GameType gameType = CGameManager.gameType;
		Disease.EDiseaseType diseaseType = CGameManager.localPlayerInfo.disease.diseaseType;
		Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
		CGameManager.ClearGame();
		TutorialSystem.Instance.ResetAndRewind();
		CGameManager.gameType = gameType;
		if (CGameManager.gameType == IGame.GameType.SpeedRun)
		{
			CGameManager.CreateGame(currentLoadedScenario, diseaseType);
		}
		else
		{
			CGameManager.CreateGame(currentLoadedScenario);
		}
		CGSScreen cGSScreen = CUIManager.instance.GetScreen("GameSetupScreen") as CGSScreen;
		cGSScreen.OnClickNext();
		cGSScreen.OnClickNext();
		cGSScreen.OnClickNext();
	}

	public void OnClickExit()
	{
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.JustPlayedTutorial = true;
			pIETutorialSystem.DidWinTutorial = (gameWasWon ? true : false);
			pIETutorialSystem.ResetInGameTutorials();
		}
		Scenario scenario_ = CGameManager.game.CurrentLoadedScenario;
		if (scenario_ != null && !scenario_.isOfficial && !scenario_.scenarioInformation.isMine && gameWasWon)
		{
			rateModal.ShowLocalised(variables: new Dictionary<string, string> { 
			{
				"scenarioname",
				scenario_.scenarioInformation.scenTitle
			} }, title: "FE_Scenario_Rate_Title", body: "FE_Scenario_Rate_Content", buttonA: "No", buttonB: "Yes", pressA: delegate
			{
				RateScenario(positive: false, scenario_.scenarioInformation);
			}, pressB: delegate
			{
				RateScenario(positive: true, scenario_.scenarioInformation);
			});
		}
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		string value = null;
		if (CGameManager.game.CurrentLoadedScenario != null)
		{
			if (CGameManager.gameType == IGame.GameType.Official)
			{
				value = "Menu_Sub_Official";
			}
			else if (CGameManager.gameType == IGame.GameType.Custom)
			{
				value = "Menu_Sub_Custom";
			}
		}
		bool flag = false;
		if (CGameManager.gameType == IGame.GameType.SpeedRun)
		{
			flag = true;
		}
		bool isMultiplayerGame = CGameManager.IsMultiplayerGame;
		CGameManager.ClearGame();
		DynamicMusic.instance.FadeOut();
		CUIManager.instance.SetupScreens();
		if (!string.IsNullOrEmpty(value))
		{
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list = new List<IGameSubScreen>();
			list.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list);
			list.Clear();
			list.Add(screen.GetSubScreen("Main_Sub_NewGame"));
			CUIManager.instance.SaveBreadcrumb(screen, list);
			list.Add(screen.GetSubScreen(value));
			CUIManager instance = CUIManager.instance;
			List<IGameSubScreen> list2 = list;
			instance.SetActiveScreen(screen, 0f, 0f, list2);
		}
		else if (flag)
		{
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list3 = new List<IGameSubScreen>();
			list3.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list3);
			list3.Clear();
			list3.Add(screen.GetSubScreen("Main_Sub_NewGame"));
			CUIManager.instance.SaveBreadcrumb(screen, list3);
			list3.Add(screen.GetSubScreen("Menu_Sub_Speedrun"));
			CUIManager instance2 = CUIManager.instance;
			List<IGameSubScreen> list2 = list3;
			instance2.SetActiveScreen(screen, 0f, 0f, list2);
		}
		else if (isMultiplayerGame)
		{
			CUIManager.instance.ClearHistory();
			List<IGameSubScreen> list4 = new List<IGameSubScreen>();
			list4.Add(screen.GetSubScreen("Main_Sub_Main"));
			CUIManager.instance.SaveBreadcrumb(screen, list4);
			list4.Clear();
			screen.HideSubScreen("Start");
			list4.Add(screen.GetSubScreen("Main_Sub_Multi"));
			CUIManager instance3 = CUIManager.instance;
			List<IGameSubScreen> list2 = list4;
			instance3.SetActiveScreen(screen, 0f, 0f, list2);
			CNetworkManager.network.Terminate();
			CNetworkManager.network.Initialize();
		}
		else
		{
			CUIManager.instance.SetActiveScreen(screen, 0f, 0f);
		}
		if (Unlocked.disease.HasValue || Unlocked.gene != null)
		{
			CUIManager.instance.ShowUnlockPopup(Unlocked);
		}
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		switch (withModule.Name)
		{
		case "31A":
		case "29A":
			retry.gameObject.SetActive(value: false);
			exit.gameObject.SetActive(value: false);
			break;
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		switch (completedModule.Name)
		{
		case "31C":
		case "29C":
			exit.gameObject.SetActive(value: true);
			break;
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
		retry.gameObject.SetActive(value: true);
		exit.gameObject.SetActive(value: true);
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
