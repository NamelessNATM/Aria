// Extracted from Monolith
public static class CGameManager
{
	public delegate void OnGameSpeedChangeEvent();

	public const int UNSCHEDULED_FLIGHT_MINIMUM = 1000;

	public static IGame game;

	public static ISaves saves;

	public static IScores scores;

	public static DateTime currentGameDate;

	public static IGame.GameType gameType;

	public static IGame.GameType lastGameType;

	public static IPlayerInfo localPlayerInfo;

	public static bool pauseHud;

	public static bool pauseInterface;

	public static bool pausePopup;

	public static bool canPlaySFX;

	public static int multiplayerVersionRequired = 9999999;

	public static int betaMultiplayerVersionRequired = 9999999;

	public static int multiplayerLobbyRatingSearchStartBounds = 1;

	public static int multiplayerLobbyRatingSearchIncrement = 1;

	public static int multiplayerLobbyMinRefresh = 5;

	public static int multiplayerLobbyMaxRefresh = 10;

	public static int multiplayerLobbyDistanceWait1 = 120;

	public static int multiplayerLobbyDistanceWait2 = 240;

	public static int multiplayerIgnoreRankWaitTime = 240;

	public static int multiplayerIgnoreRatingOnVersion = 0;

	public static int multiplayerIgnoreLastPlayerWaitTime = 30;

	public static string dynamicNewsText;

	public static string dynamicPopupText;

	public static int lastSpeed;

	private static bool paused;

	private static float gameStartTime;

	private static Disease.EDiseaseType? gameTimeDiseaseType;

	public static int[] ScenarioRatingBands = new int[3] { 0, 35000, 65000 };

	public static Dictionary<Disease.EDiseaseType, string> EventsPaths = new Dictionary<Disease.EDiseaseType, string>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			"Events/standard_normal"
		},
		{
			Disease.EDiseaseType.NECROA,
			"Events/standard_necroa"
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			"Events/standard_simian"
		},
		{
			Disease.EDiseaseType.TUTORIAL,
			"Events/standard_tutorial"
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			"Events/standard_vampire"
		}
	};

	public static List<Disease.EDiseaseType> DiseaseUnlockOrder = new List<Disease.EDiseaseType>
	{
		Disease.EDiseaseType.BACTERIA,
		Disease.EDiseaseType.VIRUS,
		Disease.EDiseaseType.FUNGUS,
		Disease.EDiseaseType.NEURAX,
		Disease.EDiseaseType.PARASITE,
		Disease.EDiseaseType.PRION,
		Disease.EDiseaseType.NECROA,
		Disease.EDiseaseType.NANO_VIRUS,
		Disease.EDiseaseType.BIO_WEAPON,
		Disease.EDiseaseType.SIMIAN_FLU,
		Disease.EDiseaseType.VAMPIRE
	};

	private static Dictionary<Disease.EDiseaseType, string> DiseaseNames = new Dictionary<Disease.EDiseaseType, string>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			"Bacteria"
		},
		{
			Disease.EDiseaseType.PRION,
			"Prion"
		},
		{
			Disease.EDiseaseType.VIRUS,
			"Virus"
		},
		{
			Disease.EDiseaseType.PARASITE,
			"Parasite"
		},
		{
			Disease.EDiseaseType.FUNGUS,
			"Fungus"
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			"Nano-Virus"
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			"Bio-Weapon"
		},
		{
			Disease.EDiseaseType.NEURAX,
			"Neurax Worm"
		},
		{
			Disease.EDiseaseType.NECROA,
			"Necroa Virus"
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			"Simian Flu"
		},
		{
			Disease.EDiseaseType.TUTORIAL,
			"Tutorial"
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			"Shadow Plague"
		}
	};

	public static Dictionary<Disease.EDiseaseType, string> DiseaseDescriptions = new Dictionary<Disease.EDiseaseType, string>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			"Most common cause of Plague. Unlimited potential"
		},
		{
			Disease.EDiseaseType.PRION,
			"Slow, subtle and extremely complex pathogen hidden inside the brain"
		},
		{
			Disease.EDiseaseType.VIRUS,
			"A rapidly mutating pathogen which is extremely hard to control"
		},
		{
			Disease.EDiseaseType.PARASITE,
			"Parasitic lifestyle prevents DNA alteration from every day infection"
		},
		{
			Disease.EDiseaseType.FUNGUS,
			"Fungal spores struggle to travel long distances without special effort"
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			"Out of control, microscopic machine with a built in kill switch"
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			"Exceptionally lethal pathogen that kills everything it touches"
		},
		{
			Disease.EDiseaseType.NEURAX,
			"Manipulative organism that burrows into the brain"
		},
		{
			Disease.EDiseaseType.NECROA,
			"Unclassified. Early analysis suggests extreme regenerative abilities."
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			"Genetically modified. Increases ape intelligence but untested on humans..."
		},
		{
			Disease.EDiseaseType.TUTORIAL,
			"Tutorial Description"
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			"Sentient, mutagenic pathogen. Triggers a powerful thirst for blood!"
		}
	};

	public static Dictionary<Disease.EDiseaseType, string> DiseaseDescriptionsMP = new Dictionary<Disease.EDiseaseType, string>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			"MP_Bacteria_Description"
		},
		{
			Disease.EDiseaseType.PRION,
			"Slow, subtle and extremely complex pathogen hidden inside the brain"
		},
		{
			Disease.EDiseaseType.VIRUS,
			"MP_Virus_Description"
		},
		{
			Disease.EDiseaseType.PARASITE,
			"MP_Parasite_Description"
		},
		{
			Disease.EDiseaseType.FUNGUS,
			"MP_Fungus_Description"
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			"Out of control, microscopic machine with a built in kill switch"
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			"MP_Bioweapon_Description"
		},
		{
			Disease.EDiseaseType.NEURAX,
			"Manipulative organism that burrows into the brain"
		},
		{
			Disease.EDiseaseType.NECROA,
			"Unclassified. Early analysis suggests extreme regenerative abilities."
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			"Genetically modified. Increases ape intelligence but untested on humans..."
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			"Sentient, mutagenic pathogen. Triggers a powerful thirst for blood!"
		}
	};

	public static Dictionary<Disease.EDiseaseType, string> DiseaseDescriptionLocked = new Dictionary<Disease.EDiseaseType, string>
	{
		{
			Disease.EDiseaseType.PRION,
			"FE_Disease_Creation_Locked_Message_Prion"
		},
		{
			Disease.EDiseaseType.VIRUS,
			"FE_Disease_Creation_Locked_Message_Virus"
		},
		{
			Disease.EDiseaseType.PARASITE,
			"FE_Disease_Creation_Locked_Message_Parasite"
		},
		{
			Disease.EDiseaseType.FUNGUS,
			"FE_Disease_Creation_Locked_Message_Fungus"
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			"FE_Disease_Creation_Locked_Message_Nano_Virus"
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			"FE_Disease_Creation_Locked_Message_Bio_Weapon"
		},
		{
			Disease.EDiseaseType.NEURAX,
			"FE_Disease_Creation_Locked_Message_Neurax"
		},
		{
			Disease.EDiseaseType.NECROA,
			"FE_Disease_Creation_Locked_Message_Necroa"
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			"FE_Disease_Creation_Locked_Message_Simian_Flu"
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			"FE_Disease_Creation_Locked_Message_Vampire"
		}
	};

	public static Dictionary<Disease.EDiseaseType, EAchievement?> DiseaseCompletionAchievements = new Dictionary<Disease.EDiseaseType, EAchievement?>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			EAchievement.A_CompleteBacteria
		},
		{
			Disease.EDiseaseType.VIRUS,
			EAchievement.A_CompleteVirus
		},
		{
			Disease.EDiseaseType.FUNGUS,
			EAchievement.A_CompleteFungus
		},
		{
			Disease.EDiseaseType.NEURAX,
			EAchievement.A_CompleteNeurax
		},
		{
			Disease.EDiseaseType.PARASITE,
			EAchievement.A_CompleteParasite
		},
		{
			Disease.EDiseaseType.PRION,
			EAchievement.A_CompletePrion
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			EAchievement.A_CompleteNanoVirus
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			EAchievement.A_CompleteBioWeapon
		},
		{
			Disease.EDiseaseType.NECROA,
			EAchievement.A_CompleteNecroa
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			null
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			null
		}
	};

	public static Dictionary<Disease.EDiseaseType, EAchievement?> DiseaseCompletionMegaAchievements = new Dictionary<Disease.EDiseaseType, EAchievement?>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			EAchievement.A_BacteriaMaster
		},
		{
			Disease.EDiseaseType.VIRUS,
			EAchievement.A_VirusMaster
		},
		{
			Disease.EDiseaseType.FUNGUS,
			EAchievement.A_FungusMaster
		},
		{
			Disease.EDiseaseType.NEURAX,
			EAchievement.A_NeuraxMaster
		},
		{
			Disease.EDiseaseType.PARASITE,
			EAchievement.A_ParasiteMaster
		},
		{
			Disease.EDiseaseType.PRION,
			EAchievement.A_PrionMaster
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			EAchievement.A_NanovirusMaster
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			EAchievement.A_BioweaponMaster
		},
		{
			Disease.EDiseaseType.NECROA,
			EAchievement.A_NecroaMaster
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			EAchievement.A_simianmaster
		},
		{
			Disease.EDiseaseType.VAMPIRE,
			EAchievement.A_vampiremaster
		}
	};

	public static Dictionary<string, EAchievement> ScenarioCompletionAchievements = new Dictionary<string, EAchievement>
	{
		{
			"black_death",
			EAchievement.A_completeblackdeath
		},
		{
			"pirate_plague",
			EAchievement.A_completepirateplague
		},
		{
			"xenophobia",
			EAchievement.A_completexenophobia
		},
		{
			"volcanic_ash",
			EAchievement.A_completevolcanicash
		},
		{
			"global_warming",
			EAchievement.A_completeglobalwarming
		},
		{
			"ice_age",
			EAchievement.A_completeiceage
		},
		{
			"sovereign_default",
			EAchievement.A_completesovereigndefault
		},
		{
			"mirror_earth",
			EAchievement.A_completemirrorearth
		},
		{
			"swine_flu",
			EAchievement.A_completeswineflu
		},
		{
			"smallpox",
			EAchievement.A_completesmallpox
		},
		{
			"golden_age",
			EAchievement.A_completegoldenage
		},
		{
			"shut_down_everything",
			EAchievement.A_completeshutdowneverything
		},
		{
			"who_cares",
			EAchievement.A_completewhocares
		},
		{
			"created_equal",
			EAchievement.A_completecreatedequal
		},
		{
			"artificial_organs",
			EAchievement.A_ArtificialOrgans
		},
		{
			"frozen_virus",
			EAchievement.A_FrozenVirus
		},
		{
			"nipah_virus",
			EAchievement.A_NipahVirus
		},
		{
			"unknown_origin",
			EAchievement.A_UnknownOrigin
		},
		{
			"teleportation",
			EAchievement.A_completeteleportation
		},
		{
			"christmas_spirit",
			EAchievement.A_completesantaslittlehelper
		},
		{
			"mad_cow_disease",
			EAchievement.A_completemaddcow
		},
		{
			"flight_club",
			EAchievement.A_completeflightclub
		},
		{
			"where_is_everyone",
			EAchievement.A_completewhereiseveryone
		}
	};

	public static Dictionary<string, EAchievement> ScenarioCompletionMegaAchievements = new Dictionary<string, EAchievement>
	{
		{
			"pirate_plague",
			EAchievement.A_supersparrow
		},
		{
			"volcanic_ash",
			EAchievement.A_lavagod
		},
		{
			"shut_down_everything",
			EAchievement.A_mrpresident
		}
	};

	public static Dictionary<Disease.ECheatType, string> CheatDescriptions = new Dictionary<Disease.ECheatType, string>
	{
		{
			Disease.ECheatType.HIDDEN,
			"No Governments cheat: Humans will never take action against you"
		},
		{
			Disease.ECheatType.UNLIMITED,
			"Unlimited DNA cheat: Evolve with the power of a god"
		},
		{
			Disease.ECheatType.IMMUNE,
			"No Cure Cheat: Impossible to find a cure for the Plague"
		}
	};

	public static List<string> Difficulties = new List<string> { "casual", "normal", "brutal", "mega-brutal" };

	public static ICollection<string> DefaultScenarios = new HashSet<string> { "black_death", "christmas_spirit", "mad_cow_disease" };

	public static Dictionary<uint, string> DifficultyNames = new Dictionary<uint, string>
	{
		{ 0u, "FE_Difficulty_Text_Easy_Title" },
		{ 1u, "FE_Difficulty_Text_Medium_Title" },
		{ 2u, "FE_Difficulty_Text_Hard_Title" },
		{ 3u, "FE_Mega_Brutal" }
	};

	public static Dictionary<uint, string> DifficultyDescriptions = new Dictionary<uint, string>
	{
		{ 0u, "FE_Difficulty_Text_Easy_Text" },
		{ 1u, "FE_Difficulty_Text_Medium_Text" },
		{ 2u, "FE_Difficulty_Text_Hard_Text" },
		{ 3u, "FE_Difficulty_Text_Mega_Brutal_Text" }
	};

	public static Dictionary<uint, string> DifficultyIcons = new Dictionary<uint, string>
	{
		{ 0u, "Rating_Copper" },
		{ 1u, "Rating_Silver" },
		{ 2u, "Rating_Gold" },
		{ 3u, "Rating_Mega" }
	};

	public static Dictionary<Gene.EGeneCategory, string> GeneCategoryNames = new Dictionary<Gene.EGeneCategory, string>
	{
		{
			Gene.EGeneCategory.dna,
			"DNA Genes"
		},
		{
			Gene.EGeneCategory.environmental,
			"Environment Genes"
		},
		{
			Gene.EGeneCategory.evolve,
			"Evolution Genes"
		},
		{
			Gene.EGeneCategory.mutation,
			"Mutation Genes"
		},
		{
			Gene.EGeneCategory.travel,
			"Travel Genes"
		},
		{
			Gene.EGeneCategory.zombie,
			"Necroa Virus Genes"
		},
		{
			Gene.EGeneCategory.simian1,
			"Artificial Genes"
		},
		{
			Gene.EGeneCategory.simian2,
			"Ape Genes"
		},
		{
			Gene.EGeneCategory.blood,
			"Blood Genes"
		},
		{
			Gene.EGeneCategory.flight,
			"Flight Genes"
		},
		{
			Gene.EGeneCategory.shadow,
			"Shadow Genes"
		}
	};

	public static Dictionary<Disease.EDiseaseType, int[]> SpeedrunScoreThresholds = new Dictionary<Disease.EDiseaseType, int[]>
	{
		{
			Disease.EDiseaseType.BACTERIA,
			new int[5] { 865, 665, 515, 415, 365 }
		},
		{
			Disease.EDiseaseType.BIO_WEAPON,
			new int[5] { 700, 500, 350, 250, 200 }
		},
		{
			Disease.EDiseaseType.FUNGUS,
			new int[5] { 700, 500, 350, 250, 200 }
		},
		{
			Disease.EDiseaseType.NANO_VIRUS,
			new int[5] { 750, 550, 400, 300, 250 }
		},
		{
			Disease.EDiseaseType.NECROA,
			new int[5] { 800, 600, 450, 350, 300 }
		},
		{
			Disease.EDiseaseType.SIMIAN_FLU,
			new int[5] { 800, 600, 450, 350, 300 }
		},
		{
			Disease.EDiseaseType.NEURAX,
			new int[5] { 700, 500, 350, 250, 200 }
		},
		{
			Disease.EDiseaseType.PARASITE,
			new int[5] { 850, 650, 500, 400, 350 }
		},
		{
			Disease.EDiseaseType.PRION,
			new int[5] { 850, 650, 500, 400, 350 }
		},
		{
			Disease.EDiseaseType.VIRUS,
			new int[5] { 760, 560, 410, 310, 260 }
		}
	};

	public static List<int> DefconThresholds = new List<int> { 5, 10, 18, 30, 40, 60 };

	public static Dictionary<IGame.GameType, string> GameTypeNames = new Dictionary<IGame.GameType, string>
	{
		{
			IGame.GameType.Classic,
			"FE_Game_Mode_Classic"
		},
		{
			IGame.GameType.Custom,
			"FE_Game_Mode_Custom_Scenarios"
		},
		{
			IGame.GameType.Invalid,
			"FE_Game_Mode_Classic"
		},
		{
			IGame.GameType.Official,
			"FE_Game_Mode_Official_Scenarios"
		},
		{
			IGame.GameType.SpeedRun,
			"Speed Run"
		},
		{
			IGame.GameType.Tutorial,
			"FE_Game_Mode_Tutorial"
		},
		{
			IGame.GameType.VersusMP,
			"MP_Versus"
		},
		{
			IGame.GameType.CoopMP,
			"MP_Coop"
		}
	};

	public static List<ScenarioInformation> OfficialScenarios { get; private set; }

	public static bool IsMultiplayerGame => gameType == IGame.GameType.VersusMP || gameType == IGame.GameType.CoopMP;

	public static bool IsVersusMPGame => gameType == IGame.GameType.VersusMP;

	public static bool IsCoopMPGame => gameType == IGame.GameType.CoopMP;

	public static bool IsAIGame => (gameType == IGame.GameType.VersusMP && ((MultiplayerGame)game).IsAIGame) || (gameType == IGame.GameType.CoopMP && ((CooperativeGame)game).IsAIGame);

	public static event OnGameSpeedChangeEvent onGameSpeedChange;

	public static string GetGameModeName(IGame.GameType gameType)
	{
		return gameType switch
		{
			IGame.GameType.CoopMP => "MP_Mode_Screen_Co_Op_Game_Mode_Title", 
			IGame.GameType.VersusMP => "MP_Mode_Screen_Vs_Game_Mode_Title", 
			IGame.GameType.Classic => "FE_Single_Player", 
			_ => "FE_Single_Player", 
		};
	}

	public static List<int> GetCoopDifficulties()
	{
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(1);
		list.Add(2);
		return list;
	}

	public static string GetDiseaseName(Disease.EDiseaseType diseaseType)
	{
		if (DiseaseNames.ContainsKey(diseaseType))
		{
			return DiseaseNames[diseaseType];
		}
		return DiseaseNames[Disease.EDiseaseType.BACTERIA];
	}

	public static string GetDiseaseDescriptionMP(Disease.EDiseaseType diseaseType)
	{
		if (DiseaseDescriptionsMP.ContainsKey(diseaseType))
		{
			return DiseaseDescriptionsMP[diseaseType];
		}
		return DiseaseDescriptionsMP[Disease.EDiseaseType.BACTERIA];
	}

	public static string GetDiseaseSprite(Disease.EDiseaseType diseaseType)
	{
		string text = diseaseType.ToString();
		return text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
	}

	public static string GetGeneBackgroundSprite(string geneId, bool isLocked, int playerId = 0)
	{
		return geneId switch
		{
			"_empty" => (playerId != 1) ? "MP_Gene_Base_Unselected" : "MP_Gene_Base_Unselected_P2", 
			"_indev" => "Gene_Small_Base_In_Dev", 
			_ => isLocked ? "Gene_Small_Base_Locked" : ((playerId != 1) ? "Gene_Small_Base_Selected" : "Gene_Small_Human_Selected"), 
		};
	}

	public static void Initialise()
	{
		game = null;
		saves = UnityEngine.Object.FindObjectOfType(typeof(ISaves)) as ISaves;
		scores = UnityEngine.Object.FindObjectOfType(typeof(IScores)) as IScores;
		if ((bool)scores)
		{
			scores.Initialise();
		}
		else
		{
			UnityEngine.Debug.LogError("Could not locate IScores component");
		}
		currentGameDate = DateTime.MinValue;
		gameType = IGame.GameType.Invalid;
		localPlayerInfo = null;
		pauseHud = false;
		pauseInterface = false;
		pausePopup = false;
		paused = false;
		canPlaySFX = true;
		dynamicNewsText = string.Empty;
		dynamicPopupText = string.Empty;
		lastSpeed = 1;
		gameStartTime = 0f;
		gameTimeDiseaseType = Disease.EDiseaseType.BACTERIA;
		OfficialScenarios = new List<ScenarioInformation>();
		LoadOfficialScenarios();
		CInterfaceManager.instance.Initialise();
	}

	public static void GameUpdate()
	{
		if (game != null)
		{
			game.GameUpdate();
		}
	}

	public static void GameSpeedChanged(int speed, bool hasChanged = true, int mySpeed = 0, int oppSpeed = 0)
	{
		if (speed > 3 && game != null && !game.IsReplayActive)
		{
			game.EndGame(IGame.EndGameReason.DESYNC);
			return;
		}
		if (CGameManager.onGameSpeedChange != null && hasChanged)
		{
			CGameManager.onGameSpeedChange();
		}
		CInterfaceManager.instance.SetSpeedState(speed, mySpeed, oppSpeed);
	}

	public static void CreateGame(Scenario scenario = null, Disease.EDiseaseType overrideDiseaseType = Disease.EDiseaseType.BACTERIA)
	{
		localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		GameObject gameObject = GameObject.Find("StandardGame");
		if (gameObject == null)
		{
			gameObject = new GameObject();
			gameObject.name = "StandardGame";
			game = gameObject.AddComponent<StandardGame>();
		}
		else
		{
			game = gameObject.GetComponent<StandardGame>();
		}
		if (game != null)
		{
			game.diseaseColourSets = Main.instance.diseaseColourSets;
			game.neuraxDiseaseColourSets = Main.instance.neuraxDiseaseColourSets;
			game.zombieDiseaseColourSets = Main.instance.zombieDiseaseColourSets;
			game.simianDiseaseColourSets = Main.instance.simianDiseaseColourSets;
			game.vampireDiseaseColourSets = Main.instance.vampireDiseaseColourSets;
			game.Initialise();
			game.CreateGame(scenario, overrideDiseaseType);
			GameSpeedChanged(1);
			CInterfaceManager.instance.SetupOfflineGame();
		}
		else
		{
			UnityEngine.Debug.LogError("IGame not valid for standard game");
		}
		if (gameType == IGame.GameType.Tutorial)
		{
			COptionsManager.instance.InterfaceType = EInterfaceType.Full;
		}
	}

	public static IGame InitialiseGame(IGame.GameType newGameType)
	{
		localPlayerInfo = CNetworkManager.network.LocalPlayerInfo;
		lastGameType = (gameType = newGameType);
		GameObject gameObject = GameObject.Find(string.Concat(gameType, "Game"));
		if (gameObject == null)
		{
			gameObject = new GameObject();
			gameObject.name = string.Concat(gameType, "Game");
			if (gameType == IGame.GameType.VersusMP)
			{
				game = gameObject.AddComponent<MultiplayerGame>();
			}
			else if (gameType == IGame.GameType.CoopMP)
			{
				game = gameObject.AddComponent<CooperativeGame>();
			}
		}
		else if (gameType == IGame.GameType.VersusMP)
		{
			game = gameObject.GetComponent<MultiplayerGame>();
		}
		else if (gameType == IGame.GameType.CoopMP)
		{
			game = gameObject.GetComponent<CooperativeGame>();
		}
		if (game != null)
		{
			game.diseaseColourSets = Main.instance.diseaseColourSets;
			game.neuraxDiseaseColourSets = Main.instance.neuraxDiseaseColourSets;
			game.zombieDiseaseColourSets = Main.instance.zombieDiseaseColourSets;
			game.simianDiseaseColourSets = Main.instance.simianDiseaseColourSets;
			game.vampireDiseaseColourSets = Main.instance.vampireDiseaseColourSets;
			game.Initialise();
		}
		else
		{
			UnityEngine.Debug.LogError("IGame not valid for multiplayer game");
		}
		return game;
	}

	public static bool LoadGame(int slotID, ref bool customGame)
	{
		canPlaySFX = false;
		ClearGame();
		ISaves.SaveMetaData metaData = saves.GetMetaData(slotID);
		if (metaData == null)
		{
			UnityEngine.Debug.LogError("Meta data null for slot: " + slotID);
			return false;
		}
		gameType = metaData.gameType;
		Scenario scenario = null;
		if (!string.IsNullOrEmpty(metaData.scenario))
		{
			if (metaData.gameType == IGame.GameType.Custom)
			{
				string scenario2 = metaData.scenario;
				if (scenario2.StartsWith("NDEMIC:"))
				{
					scenario2 = scenario2.Substring(7);
					long ndemicID = long.Parse(scenario2);
					CUIManager.instance.StartCoroutine(CustomScenarioCache.Load(ndemicID, delegate(Scenario scen)
					{
						scen.scenarioInformation.id = string.Empty + ndemicID;
						scen.eventData = scen.ReadText("events");
						if (scen.iconsLoading > 0)
						{
							Scenario.IconsLoadedEvent callback3 = null;
							callback3 = delegate
							{
								scen.onIconsLoaded -= callback3;
								FinishLoadGame(scen, slotID);
							};
							scen.onIconsLoaded += callback3;
						}
						FinishLoadGame(scen, slotID);
					}));
					return true;
				}
				if (CSLocalUGCHandler.LocalExists(scenario2))
				{
					CSLocalUGCHandler cSLocalUGCHandler = new CSLocalUGCHandler();
					scenario = cSLocalUGCHandler.LocalCreateScenario(scenario2);
					scenario.scenarioInformation.id = scenario2;
					scenario.eventData = scenario.ReadText("events");
					if (scenario.iconsLoading > 0)
					{
						Scenario.IconsLoadedEvent callback = null;
						callback = delegate
						{
							scenario.onIconsLoaded -= callback;
							FinishLoadGame(scenario, slotID);
						};
						scenario.onIconsLoaded += callback;
					}
					else
					{
						FinishLoadGame(scenario, slotID);
					}
					return true;
				}
				ulong publishID = metaData.publishID;
				if (publishID != 0L)
				{
					SteamUGCHandler steamUGCHandler = new SteamUGCHandler();
					string localCacheDirectory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + Path.DirectorySeparatorChar + "Ndemic Creations" + Path.DirectorySeparatorChar + "Plague Inc. Evolved" + Path.DirectorySeparatorChar + "Scenario Cache" + Path.DirectorySeparatorChar;
					steamUGCHandler.Initialise(localCacheDirectory);
					steamUGCHandler.onUGCQueryError = delegate(string error)
					{
						if (game != null)
						{
							UnityEngine.Debug.LogError("UGC QUERY ERROR WHILST GAME IN PROGRESS, SUPPRESSING POPUP: " + error);
						}
						else
						{
							CConfirmOverlay redConfirmOverlay = CUIManager.instance.redConfirmOverlay;
							redConfirmOverlay.ShowLocalised("UGC_Steam_Error_Title", "UGC_Steam_Error_Text", null, "OK");
							redConfirmOverlay.Body = redConfirmOverlay.Body.Replace("%error", error);
						}
					};
					steamUGCHandler.onUGCSteamDetailsQueryCompleted = delegate
					{
						LoadScenarioRemote(steamUGCHandler, publishID, delegate(Scenario loadedScenario)
						{
							loadedScenario.scenarioInformation.id = publishID.ToString();
							loadedScenario.eventData = loadedScenario.ReadText("events");
							if (loadedScenario.iconsLoading > 0)
							{
								Scenario.IconsLoadedEvent callback2 = null;
								callback2 = delegate
								{
									loadedScenario.onIconsLoaded -= callback2;
									FinishLoadGame(loadedScenario, slotID);
								};
								loadedScenario.onIconsLoaded += callback2;
							}
							else
							{
								FinishLoadGame(loadedScenario, slotID);
							}
							CUIManager.instance.HideOverlay("Scenario_Loading_Overlay", -1f);
						}, showDownloadProgress: false);
					};
					steamUGCHandler.QuerySelectedUGCContent(new List<ulong> { publishID });
					customGame = true;
					return false;
				}
				return false;
			}
			if (metaData.gameType == IGame.GameType.Official)
			{
				ScenarioInformation officialScenario = GetOfficialScenario(metaData.scenario);
				if (officialScenario == null)
				{
					UnityEngine.Debug.LogError("Could not find official scenario '" + metaData.scenario + "'");
					return false;
				}
				scenario = Scenario.LoadScenario(officialScenario.filePath, isResources: true, isNdemic: false, string.Empty);
				scenario.scenarioInformation = officialScenario;
				scenario.isOfficial = true;
			}
		}
		FinishLoadGame(scenario, slotID);
		return true;
	}

	private static void CancelLoading(CGameOverlay overlay, SteamUGCHandler handler)
	{
		handler.CancelDownloads();
		CUIManager.instance.HideOverlay(overlay, -1f);
	}

	private static void UpdateProgressBar(CConfirmOverlay overlay, SteamUGCHandler handler, ulong fileID)
	{
		if ((bool)overlay.progressBar)
		{
			float? num = handler.ItemDownloadProgress(fileID);
			overlay.progressBar.value = ((!num.HasValue) ? 0f : num.Value);
		}
	}

	private static void CompleteDownload(SteamUGCHandler steamUGCHandler, ulong fileID, Action<Scenario> callback, bool showDownloadProgress, string folderPath, ulong forPublishFileID, bool isLegacy)
	{
		UnityEngine.Debug.Log("INFO: Download Finished: " + folderPath + " publishID: " + forPublishFileID + " isLegacy: " + isLegacy);
		if (fileID != forPublishFileID)
		{
			return;
		}
		ExportData export = ExportData.GetFromPath(folderPath, isLegacy);
		if (export != null)
		{
			CUIManager instance = CUIManager.instance;
			instance.HideOverlay("Red_Confirm_Overlay", -1f);
			if (callback == null)
			{
				return;
			}
			if (export.iconsLoading > 0)
			{
				ExportData.IconsLoadedEvent iconCallback = null;
				iconCallback = delegate
				{
					export.onIconsLoaded -= iconCallback;
					callback(export.GetScenario());
				};
				export.onIconsLoaded += iconCallback;
			}
			else
			{
				callback(export.GetScenario());
			}
		}
		else
		{
			CUIManager instance2 = CUIManager.instance;
			if (showDownloadProgress)
			{
				instance2.HideOverlay("Scenario_Loading_Overlay", -1f);
			}
			CConfirmOverlay cConfirmOverlay = instance2.GetOverlay("MessageModal_Overlay") as CConfirmOverlay;
			if (cConfirmOverlay != null)
			{
				cConfirmOverlay.ShowLocalised("FE_Unpublished_Warning_Title", "FE_Unpublished_Warning_Text");
				instance2.HideOverlay("Red_Confirm_Overlay", -1f);
			}
			else
			{
				UnityEngine.Debug.LogError("Unable to show message modal");
			}
		}
	}

	public static void LoadScenarioRemote(SteamUGCHandler steamUGCHandler, ulong fileID, Action<Scenario> callback, bool showDownloadProgress = true)
	{
		if (steamUGCHandler == null)
		{
			UnityEngine.Debug.LogError("LOAD: Unable to load as steam handler is null");
		}
		if (showDownloadProgress)
		{
			CConfirmOverlay loadingOverlay = CUIManager.instance.GetOverlay("Scenario_Loading_Overlay") as CConfirmOverlay;
			CConfirmOverlay cConfirmOverlay = loadingOverlay;
			CConfirmOverlay.PressDelegate pressA = delegate
			{
				CancelLoading(loadingOverlay, steamUGCHandler);
			};
			cConfirmOverlay.ShowLocalised("FE_PleaseWait", "FE_Scenario_Information", "MP_Cancel", null, pressA, null, delegate
			{
				UpdateProgressBar(loadingOverlay, steamUGCHandler, fileID);
			});
		}
		SteamUGCHandler.OnUGCItemDownloadComplete onDownloadCompleteCallback = delegate(string folderPath, ulong forPublishFileID, bool isLegacy)
		{
			CompleteDownload(steamUGCHandler, fileID, callback, showDownloadProgress, folderPath, forPublishFileID, isLegacy);
		};
		if (!steamUGCHandler.DownloadFile(fileID, 0u, onDownloadCompleteCallback))
		{
			CUIManager.instance.HideOverlay("Scenario_Loading_Overlay", -1f);
			CConfirmOverlay cConfirmOverlay2 = CUIManager.instance.GetOverlay("Red_Confirm_Overlay_Single") as CConfirmOverlay;
			if (cConfirmOverlay2 != null)
			{
				cConfirmOverlay2.ShowLocalised("UGC_Unavailable_Title", "UGC_ScenarioData_Unavailable", "OK");
			}
		}
	}

	private static void FinishLoadGame(Scenario scenario, int slotID)
	{
		CreateGame(scenario);
		game.RecoverGameState(saves.LoadGame(slotID), saves.LoadReplayData(slotID));
		game.LoadScenarioStrings();
		saves.LoadInfectionTextures(slotID);
		game.ResumeGame();
		GC.Collect();
		RecordGameTimeStart(localPlayerInfo.disease.diseaseType);
	}

	public static void RecordGameTimeStart(Disease.EDiseaseType diseaseType)
	{
		gameStartTime = Time.realtimeSinceStartup;
		gameTimeDiseaseType = diseaseType;
	}

	public static void RecordGameTimeEnd()
	{
		Disease.EDiseaseType? eDiseaseType = gameTimeDiseaseType;
		if (eDiseaseType.HasValue)
		{
			Analytics.Event("Play Time " + gameTimeDiseaseType, Mathf.FloorToInt(Time.realtimeSinceStartup - gameStartTime).ToString());
			gameTimeDiseaseType = null;
		}
	}

	public static void ClearGame()
	{
		UnityEngine.Debug.Log("Clear Game Called");
		CInterfaceManager.instance.Cleanup();
		RecordGameTimeEnd();
		if (game != null)
		{
			game.SetSpeed(0);
		}
		DynamicMusic.instance.playerDisease = null;
		if (World.instance != null)
		{
			World.instance.Clear();
		}
		MPPlayerData.Clear();
		GameObject gameObject = GameObject.Find(string.Concat(IGame.GameType.VersusMP, "Game"));
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		gameObject = GameObject.Find(string.Concat(IGame.GameType.CoopMP, "Game"));
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		INetwork network = CNetworkManager.network;
		network.Terminate();
		network.Initialize();
		if (localPlayerInfo != null)
		{
			localPlayerInfo.disease = null;
		}
		game = null;
		gameType = IGame.GameType.Invalid;
		lastSpeed = 1;
		paused = false;
		GC.Collect();
	}

	public static void SetPaused(bool state, bool forced = false)
	{
		if (game == null)
		{
			return;
		}
		if (state && (!paused || forced))
		{
			if (forced || pauseInterface || pauseHud || (pausePopup && COptionsManager.instance.mbAutoPause))
			{
				paused = true;
				game.SetSpeed(0);
			}
		}
		else if (!state && (paused || forced) && (forced || (!pauseInterface && !pauseHud && (!pausePopup || !COptionsManager.instance.mbAutoPause))))
		{
			paused = false;
			game.SetSpeed(lastSpeed);
		}
	}

	public static bool AwardAchievement(EAchievement? achievement)
	{
		if (gameType == IGame.GameType.Custom)
		{
			return false;
		}
		if (!achievement.HasValue)
		{
			return false;
		}
		if (!CNetworkManager.network.LocalPlayerInfo.GetAchievement(achievement.Value))
		{
			CNetworkManager.network.LocalPlayerInfo.SetAchievement(achievement.Value);
			CInterfaceManager.instance.ShowAchievement(achievement.Value);
			return true;
		}
		return false;
	}

	public static Disease.EDiseaseType GetDiseaseType(string plagueName)
	{
		//Discarded unreachable code: IL_001e
		try
		{
			object obj = Enum.Parse(typeof(Disease.EDiseaseType), plagueName, ignoreCase: true);
			return (Disease.EDiseaseType)(int)obj;
		}
		catch (ArgumentException ex)
		{
			UnityEngine.Debug.Log(ex.Message);
		}
		return plagueName switch
		{
			"zombie" => Disease.EDiseaseType.NECROA, 
			"escaped_bio_weapon" => Disease.EDiseaseType.BIO_WEAPON, 
			"rogue_nanobot" => Disease.EDiseaseType.NANO_VIRUS, 
			_ => Disease.EDiseaseType.BACTERIA, 
		};
	}

	public static string GetDiseaseNameLoc(Disease.EDiseaseType diseaseType)
	{
		return CLocalisationManager.GetText(GetDiseaseName(diseaseType));
	}

	public static string GetDiseaseDescriptionMPLoc(Disease.EDiseaseType diseaseType)
	{
		UnityEngine.Debug.Log(string.Concat("----GetDiseaseDescriptionMP(", diseaseType, "):", GetDiseaseDescriptionMP(diseaseType)));
		return CLocalisationManager.GetText(GetDiseaseDescriptionMP(diseaseType));
	}

	public static Disease.EDiseaseType? GetDiseaseNext(Disease.EDiseaseType type)
	{
		int num = DiseaseUnlockOrder.IndexOf(type);
		if (num >= DiseaseUnlockOrder.Count - 1 || num < 0)
		{
			return null;
		}
		return DiseaseUnlockOrder[num + 1];
	}

	public static string GetScenarioDiseaseDescriptionLocked(Disease.EDiseaseType type)
	{
		return CLocalisationManager.GetText("FE_Speedrun_Locked_Message").Replace("%s", GetDiseaseNameLoc(type));
	}

	public static Disease.EDiseaseType? GetDiseasePrev(Disease.EDiseaseType type)
	{
		int num = DiseaseUnlockOrder.IndexOf(type);
		if (num <= 0)
		{
			return null;
		}
		return DiseaseUnlockOrder[num - 1];
	}

	public static bool AwardDiseaseCompletionAchievement(Disease.EDiseaseType type, bool mega = false)
	{
		if (!DiseaseCompletionAchievements.ContainsKey(type))
		{
			return false;
		}
		if (mega)
		{
			AwardAchievement(DiseaseCompletionAchievements[type]);
			return AwardAchievement(DiseaseCompletionMegaAchievements[type]);
		}
		return AwardAchievement(DiseaseCompletionAchievements[type]);
	}

	public static bool AwardScenarioCompletionAchievement(string scenarioID, bool mega = false)
	{
		bool flag = ScenarioCompletionAchievements.ContainsKey(scenarioID);
		if (mega)
		{
			bool flag2 = ScenarioCompletionMegaAchievements.ContainsKey(scenarioID);
			if (flag)
			{
				AwardAchievement(ScenarioCompletionAchievements[scenarioID]);
			}
			if (flag2)
			{
				return AwardAchievement(ScenarioCompletionMegaAchievements[scenarioID]);
			}
		}
		else if (flag)
		{
			return AwardAchievement(ScenarioCompletionAchievements[scenarioID]);
		}
		return false;
	}

	public static string GetWorldDefconText()
	{
		Disease disease = localPlayerInfo.disease;
		if (disease.diseaseNoticed)
		{
			float num = 1f * (float)disease.totalDead / (float)World.instance.totalPopulation;
			float num2 = 1f * (float)disease.totalInfected / (float)World.instance.totalPopulation;
			if (num > 0.2f)
			{
				return CLocalisationManager.GetText("Humanity close to extinction");
			}
			if (num > 0.01f)
			{
				return CLocalisationManager.GetText("Plague threatens the world");
			}
			if (num2 > 0.5f)
			{
				return CLocalisationManager.GetText("%@ is global").Replace("%@", disease.name);
			}
			if (num2 > 0.2f)
			{
				return CLocalisationManager.GetText("%@ is spreading fast").Replace("%@", disease.name);
			}
			return CLocalisationManager.GetText("%@ has been spotted").Replace("%@", disease.name);
		}
		return CLocalisationManager.GetText("%@ has not been noticed").Replace("%@", disease.name);
	}

	public static string GetDefconText(bool zdayDone, float zombiePercent, float publicOrder, bool isDestroyed)
	{
		if (isDestroyed)
		{
			return CLocalisationManager.GetText("No longer exists");
		}
		if (publicOrder <= 0f)
		{
			return CLocalisationManager.GetText("Total anarchy");
		}
		if (publicOrder < 0.3f)
		{
			return CLocalisationManager.GetText("Close to anarchy");
		}
		if (publicOrder < 0.6f)
		{
			return CLocalisationManager.GetText("Widespread disorder");
		}
		if (publicOrder < 0.9f || (zdayDone && zombiePercent > 0f))
		{
			return CLocalisationManager.GetText("General disruption");
		}
		return CLocalisationManager.GetText("Business as usual");
	}

	public static string GetDifficultyIcon(int diff)
	{
		if (DifficultyIcons.ContainsKey((uint)diff))
		{
			return DifficultyIcons[(uint)diff];
		}
		return "Rating_Empty";
	}

	public static string GetDiseaseTechBackground(Disease.EDiseaseType diseaseType, bool isResearched)
	{
		return diseaseType switch
		{
			Disease.EDiseaseType.NECROA => (!isResearched) ? "Hex_Unevolved_Necroa" : "Hex_Evolved_Necroa", 
			Disease.EDiseaseType.NEURAX => (!isResearched) ? "Hex_Unevolved_Nurax" : "Hex_Evolved_Nurax", 
			_ => (!isResearched) ? "Hex_Unevolved" : "Hex_Evolved", 
		};
	}

	public static string GetTechBackground(Technology.EHexType techType, bool isResearched)
	{
		return techType switch
		{
			Technology.EHexType.NECROA => (!isResearched) ? "Hex_Unevolved_Necroa" : "Hex_Evolved_Necroa", 
			Technology.EHexType.NEURAX => (!isResearched) ? "Hex_Unevolved_Nurax" : "Hex_Evolved_Nurax", 
			Technology.EHexType.GREEN => (!isResearched) ? "Hex_Unevolved_Pota_Apes" : "Hex_Evolved_Pota_Apes", 
			Technology.EHexType.YELLOW => (!isResearched) ? "Hex_Unevolved_Pota_Humans" : "Hex_Evolved_Pota_Humans", 
			Technology.EHexType.VAMP => (!isResearched) ? "Hex_Unevolved_Vampire" : "Hex_Evolved_Vampire", 
			Technology.EHexType.VAMP_WHITE => (!isResearched) ? "Hex_Unevolved_Vampire_White" : "Hex_Evolved_Vampire_White", 
			_ => (!isResearched) ? "Hex_Unevolved" : "Hex_Evolved", 
		};
	}

	public static int GetSpeedrunScore(Disease.EDiseaseType disease, int score)
	{
		int[] array = new int[5] { 865, 665, 515, 415, 365 };
		if (SpeedrunScoreThresholds.ContainsKey(disease))
		{
			array = SpeedrunScoreThresholds[disease];
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (score > array[i])
			{
				return i;
			}
		}
		return array.Length;
	}

	public static int GetDefconState(float priority)
	{
		for (int i = 0; i < DefconThresholds.Count; i++)
		{
			if (priority < (float)DefconThresholds[i])
			{
				return i;
			}
		}
		return 6;
	}

	public static ScenarioInformation GetOfficialScenario(string scenarioInformationID)
	{
		return OfficialScenarios.Find((ScenarioInformation a) => a.id == scenarioInformationID);
	}

	private static void LoadOfficialScenarios()
	{
		OfficialScenarios.Clear();
		string[] directories = EncodedResources.instance.GetDirectories("Data/OfficialScenarios");
		string[] array = directories;
		foreach (string text in array)
		{
			string text2 = text + "/scenario.txt";
			TextAsset textAsset = EncodedResources.Load("Data/OfficialScenarios/" + text2);
			if (!textAsset)
			{
				UnityEngine.Debug.Log("scenario.txt not found");
				continue;
			}
			ScenarioInformation scenarioInformation = DataImporter.ImportScenarioInformation(textAsset.text);
			if (scenarioInformation != null)
			{
				scenarioInformation.filePath = text;
				scenarioInformation.id = scenarioInformation.scenIdentifier;
				OfficialScenarios.Add(scenarioInformation);
			}
			else
			{
				UnityEngine.Debug.Log("Invalid scenario: " + text);
			}
		}
	}

	public static void UnlockAllScenariosForPlayer()
	{
		IPlayerInfo playerInfo = CNetworkManager.network.LocalPlayerInfo;
		foreach (ScenarioInformation officialScenario in OfficialScenarios)
		{
			if (!playerInfo.GetScenarioUnlocked(officialScenario.id))
			{
				playerInfo.SetScenarioUnlocked(officialScenario.id);
			}
		}
	}

	public static void CheckUnlocks()
	{
		bool flag = false;
		IPlayerInfo playerInfo = CNetworkManager.network.LocalPlayerInfo;
		List<Disease.EDiseaseType> list = new List<Disease.EDiseaseType>(Enum.GetValues(typeof(Disease.EDiseaseType)) as Disease.EDiseaseType[]);
		list.Remove(Disease.EDiseaseType.SIMIAN_FLU);
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		for (int i = 0; i < list.Count; i++)
		{
			Disease.EDiseaseType eDiseaseType = list[i];
			if (eDiseaseType == Disease.EDiseaseType.TUTORIAL)
			{
				continue;
			}
			int diseaseCompletion = playerInfo.GetDiseaseCompletion(eDiseaseType);
			if (diseaseCompletion >= 3 && AwardDiseaseCompletionAchievement(eDiseaseType, mega: true))
			{
				flag = true;
			}
			if (diseaseCompletion >= 1)
			{
				if (AwardDiseaseCompletionAchievement(eDiseaseType))
				{
					flag = true;
				}
				Disease.EDiseaseType? diseaseNext = GetDiseaseNext(eDiseaseType);
				if (diseaseNext.HasValue && !playerInfo.GetDiseaseUnlocked(diseaseNext.Value))
				{
					flag = true;
					playerInfo.SetDiseaseUnlocked(diseaseNext.Value);
				}
			}
			if (diseaseCompletion >= 0 && !playerInfo.GetDiseaseUnlocked(eDiseaseType))
			{
				flag = true;
				playerInfo.SetDiseaseUnlocked(eDiseaseType);
			}
			if (diseaseCompletion < 1)
			{
				flag2 = false;
			}
			if (diseaseCompletion < 2)
			{
				flag3 = false;
			}
			if (diseaseCompletion < 3)
			{
				flag4 = false;
			}
		}
		if (flag2)
		{
			AwardAchievement(EAchievement.A_UnlockCheats);
			playerInfo.SetIntStat("UNLOCK_BRUTAL_CHEATS", 1);
		}
		if (flag3)
		{
			playerInfo.SetIntStat("UNLOCK_MEGA_CHEATS", 1);
		}
		if (flag4)
		{
			AwardAchievement(EAchievement.A_Disease_Master);
		}
		bool flag5 = true;
		foreach (ScenarioInformation officialScenario in OfficialScenarios)
		{
			int diseaseCompletion = 0;
			for (int j = 0; j < 4; j++)
			{
				diseaseCompletion = Mathf.Max(diseaseCompletion, playerInfo.GetScenarioRating(officialScenario, j));
			}
			if (diseaseCompletion >= 3)
			{
				bool mega = playerInfo.CompletedEveryDiseaseInScenarioWith3Biohazards(officialScenario);
				AwardScenarioCompletionAchievement(officialScenario.id, mega);
			}
			else
			{
				flag5 = false;
			}
		}
		if (flag5)
		{
			AwardAchievement(EAchievement.A_Scenario_Master);
		}
		if (flag)
		{
			CheckUnlockedAll();
			CNetworkManager.network.SaveLocalPlayerData();
		}
	}

	public static void CheckUnlockedAll()
	{
		EAchievement[] array = Enum.GetValues(typeof(EAchievement)) as EAchievement[];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != EAchievement.A_Fully_Evolved && array[i] != EAchievement.A_WormFoodTest && array[i] != EAchievement.A_CompleteNecroa && array[i] != EAchievement.A_CompleteNipahVirus && array[i] != EAchievement.A_CompleteFrozenVirus && array[i] != EAchievement.A_CompleteArtificialOrgans && array[i] != EAchievement.A_CompleteUnknownOrigin && !CNetworkManager.network.LocalPlayerInfo.GetAchievement(array[i]))
			{
				return;
			}
		}
		AwardAchievement(EAchievement.A_Fully_Evolved);
	}

	public static int GetActiveAbilityCost(EAbilityType type, Disease disease)
	{
		ActiveAbility ability = game.Abilities[type];
		return (int)disease.GetActiveAbilityCost(ability, type);
	}

	public static string GetLeaderboardName(IGame.GameType game, Disease.EDiseaseType disease, string scenarioID)
	{
		switch (game)
		{
		case IGame.GameType.Official:
			return game.ToString().ToLower() + "_" + scenarioID.ToUpper();
		case IGame.GameType.Classic:
		case IGame.GameType.SpeedRun:
		case IGame.GameType.Tutorial:
			return game.ToString().ToLower() + "_" + disease.ToString().ToUpper();
		default:
			UnityEngine.Debug.LogError("Tried to get leaderboard name for game type: " + game);
			return null;
		}
	}

	public static string GetCurrentLeaderboardName()
	{
		switch (gameType)
		{
		case IGame.GameType.Official:
			if (game.CurrentLoadedScenario == null)
			{
				return null;
			}
			return gameType.ToString().ToLower() + "_" + game.CurrentLoadedScenario.scenarioInformation.id.ToUpper();
		case IGame.GameType.Classic:
		case IGame.GameType.SpeedRun:
		case IGame.GameType.Tutorial:
			if (localPlayerInfo == null || localPlayerInfo.disease == null)
			{
				return null;
			}
			return gameType.ToString().ToLower() + "_" + localPlayerInfo.disease.diseaseType.ToString().ToUpper();
		default:
			return null;
		}
	}

	public static byte[] GetDiseaseEventData(Disease.EDiseaseType disease)
	{
		string empty = string.Empty;
		empty = ((!EventsPaths.ContainsKey(disease)) ? EventsPaths[Disease.EDiseaseType.BACTERIA] : EventsPaths[disease]);
		if (gameType == IGame.GameType.VersusMP)
		{
			empty += "_mp";
		}
		else if (gameType == IGame.GameType.CoopMP)
		{
			empty += "_mp";
		}
		return LoadGameData(empty);
	}

	public static byte[] LoadGameData(string path)
	{
		if (gameType == IGame.GameType.VersusMP)
		{
			path = "Multiplayer/" + path;
		}
		else if (gameType == IGame.GameType.CoopMP)
		{
			path = "Cooperative/" + path;
		}
		TextAsset textAsset = EncodedResources.Load("Data/" + path);
		if (!textAsset)
		{
			UnityEngine.Debug.LogError("Could not load: Resources/Data/" + path + " as text asset");
			return null;
		}
		return textAsset.bytes;
	}

	public static string LoadGameText(string path)
	{
		if (gameType == IGame.GameType.VersusMP)
		{
			path = "Multiplayer/" + path;
		}
		else if (gameType == IGame.GameType.CoopMP)
		{
			path = "Cooperative/" + path;
		}
		TextAsset textAsset = EncodedResources.Load("Data/" + path);
		if (!textAsset)
		{
			UnityEngine.Debug.LogError("Could not load: Resources/Data/" + path + " as text asset");
			return null;
		}
		return textAsset.text.Replace("\r\n", "\n");
	}

	public static GameEvent.EEventDiseaseType GetDiseaseEventType(Disease.EDiseaseType diseaseType)
	{
		return diseaseType switch
		{
			Disease.EDiseaseType.NECROA => GameEvent.EEventDiseaseType.NECROA, 
			Disease.EDiseaseType.SIMIAN_FLU => GameEvent.EEventDiseaseType.SIMIAN, 
			_ => GameEvent.EEventDiseaseType.STANDARD, 
		};
	}

	public static Disease ImportDisease(string diseaseText, bool loading, Scenario scenario)
	{
		Disease disease = DataImporter.ImportDisease(gameType, diseaseText, loading, scenario);
		ImportCustomIcons(disease, scenario);
		return disease;
	}

	public static void ImportDiseaseTech(Disease disease, string diseaseText, bool loading, Scenario scenario)
	{
		DataImporter.ImportDiseaseTech(disease, diseaseText, loading, scenario);
		ImportCustomIcons(disease, scenario);
	}

	private static void ImportCustomIcons(Disease disease, Scenario scenario)
	{
		if (scenario == null || scenario.customIcons == null)
		{
			return;
		}
		for (int i = 0; i < disease.technologies.Count; i++)
		{
			Technology technology = disease.technologies[i];
			if (scenario.customIcons.ContainsKey(technology.graphicOverlay))
			{
				technology.customOverlay = scenario.customIcons[technology.graphicOverlay];
			}
			if (scenario.customIcons.ContainsKey(technology.baseGraphic))
			{
				technology.customGraphic = scenario.customIcons[technology.baseGraphic];
			}
		}
		foreach (KeyValuePair<EAbilityType, ActiveAbility> ability in game.Abilities)
		{
			if (scenario.customIcons.ContainsKey(ability.Value.aaGraphicPc))
			{
				ability.Value.customGraphic = scenario.customIcons[ability.Value.aaGraphicPc];
			}
			else
			{
				ability.Value.customGraphic = null;
			}
		}
	}

	public static string GetDisplayDate()
	{
		return currentGameDate.Day + "-" + currentGameDate.Month + "-" + currentGameDate.Year;
	}
}
