// Extracted from Monolith
public class CMainMenuScreen : IGameScreen
{
	public UIButton buttonFacebook;

	public UIButton buttonTwitter;

	public UIButton buttonMerchandise;

	public UIButton buttonMobile;

	public UIButton buttonMerchandise2;

	public UIButton buttonBoardGame;

	private CConfirmOverlay mpConfirm;

	private CConfirmOverlay mpConfirmSingle;

	private CConfirmLocalisationOverlay mpLocalisation;

	private bool firstShow = true;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Set(buttonFacebook.onClick, Facebook);
		EventDelegate.Set(buttonTwitter.onClick, Twitter);
		EventDelegate.Set(buttonMobile.onClick, Mobile);
		EventDelegate.Set(buttonMerchandise.onClick, Merchandise);
		EventDelegate.Set(buttonMerchandise2.onClick, BoardGame);
		EventDelegate.Set(buttonBoardGame.onClick, BoardGame);
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (!b)
		{
			return;
		}
		buttonBoardGame.gameObject.SetActive(CLocalisationManager.ActiveLanguage == "English");
		CInterfaceManager.instance.SetPortRendererState(isActive: false);
		mpConfirm = CUIManager.instance.redConfirmOverlay;
		mpConfirmSingle = CUIManager.instance.redSingleButtonConfirmOverlay;
		mpLocalisation = (CConfirmLocalisationOverlay)CUIManager.instance.GetOverlay("Red_Translation_Overlay");
		if (firstShow)
		{
			firstShow = false;
			ShowDynamicPopup();
			CNetworkSteam cNetworkSteam = CNetworkManager.network as CNetworkSteam;
			if (cNetworkSteam != null)
			{
				cNetworkSteam.CheckForPreStartupLobyInvite();
			}
		}
	}

	private void ShowDynamicPopup()
	{
		if (!string.IsNullOrEmpty(CGameManager.dynamicPopupText))
		{
			JSONNode jSONNode = JSON.Parse(CGameManager.dynamicPopupText);
			if (jSONNode != null)
			{
				bool flag = string.IsNullOrEmpty(PlayerPrefs.GetString("Player_FirstTime", string.Empty));
				string text = PlayerPrefs.GetString("Dynamic_Popups_Shown", string.Empty);
				if (text.Contains(jSONNode["id"]) && !flag)
				{
					return;
				}
				if (!string.IsNullOrEmpty(text))
				{
					text += ",";
				}
				text += jSONNode["id"];
				string[] array = text.Split(',');
				HashSet<string> hashSet = new HashSet<string>();
				bool flag2 = true;
				text = string.Empty;
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (!hashSet.Contains(text2))
					{
						if (!flag2)
						{
							text += ",";
						}
						text += text2;
						hashSet.Add(text2);
						flag2 = false;
					}
				}
				PlayerPrefs.SetString("Dynamic_Popups_Shown", text);
				PlayerPrefs.SetString("Player_FirstTime", "1");
				CConfirmOverlay overlay = CUIManager.instance.redConfirmOverlay;
				string text3 = jSONNode["icon"];
				IEnumerator imageLoader = null;
				if (!string.IsNullOrEmpty(text3))
				{
					overlay = CUIManager.instance.redConfirmImageOverlay;
					CUIManager.instance.redConfirmImageOverlay.SpriteName = null;
					StartCoroutine(imageLoader = LoadDynamicPopupImage(text3, (CConfirmImageOverlay)overlay));
				}
				CUIManager.instance.RawConfirmOverlay(overlay, jSONNode["title"], jSONNode["text"], jSONNode["close"], jSONNode["button"], delegate
				{
					if (imageLoader != null)
					{
						StopCoroutine(imageLoader);
					}
					CUIManager.instance.HideOverlay(overlay, -1f);
				}, delegate
				{
					if (imageLoader != null)
					{
						StopCoroutine(imageLoader);
					}
					DynamicURL();
				});
				return;
			}
		}
		ShowLocalisationPopup();
	}

	private IEnumerator LoadDynamicPopupImage(string url, CConfirmImageOverlay overlay)
	{
		WWW www = new WWW(url);
		yield return www;
		if (www.isDone && string.IsNullOrEmpty(www.error))
		{
			Texture2D tex = www.textureNonReadable;
			if (tex != null)
			{
				overlay.CustomImage = tex;
			}
		}
	}

	private void DynamicURL()
	{
		JSONNode jSONNode = JSON.Parse(CGameManager.dynamicPopupText);
		JSONNode jSONNode2 = jSONNode["link"];
		JSONNode jSONNode3 = jSONNode["applink"];
		if (jSONNode2 != null && !string.IsNullOrEmpty(jSONNode2.Value))
		{
			Application.OpenURL("http://l.ndemiccreations.com/?" + jSONNode2);
			ShowVersionPopup();
		}
		else
		{
			if (!(jSONNode3 != null) || string.IsNullOrEmpty(jSONNode3.Value))
			{
				return;
			}
			UIFlowData.aurochUIHistoryMap.TryGetValue(jSONNode3.Value, out var value);
			CUIManager.instance.ClearHistory();
			IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
			IGameScreen screen2 = CUIManager.instance.GetScreen("GameSetupScreen");
			bool flag = false;
			if (value == null || value.Count <= 1)
			{
				return;
			}
			if (value.Contains("GameSetupScreen"))
			{
				flag = true;
			}
			for (int i = 0; i < value.Count - 1; i++)
			{
				string text = value[i];
				List<IGameSubScreen> list = new List<IGameSubScreen>();
				if (!(text == "GameSetupScreen"))
				{
					list.Add(screen.GetSubScreen(text));
					CUIManager.instance.SaveBreadcrumb(screen, list);
				}
			}
			if (flag)
			{
				CGameManager.gameType = IGame.GameType.Classic;
				CGameManager.CreateGame();
				CUIManager.instance.SetActiveScreen(screen2, 0f, 0f);
				return;
			}
			if (jSONNode3.Value == "speedruns")
			{
				CGameManager.gameType = IGame.GameType.SpeedRun;
			}
			else if (jSONNode3.Value == "scenarios")
			{
				CGameManager.gameType = IGame.GameType.Official;
			}
			CUIManager.instance.SetActiveScreen(screen, 0f, 0f);
			screen.SetActiveSubScreen(null);
			screen.SetActiveSubScreen(screen.GetSubScreen(value[value.Count - 1]));
		}
	}

	private void ShowLocalisationPopup()
	{
		string activeLanguage = CLocalisationManager.ActiveLanguage;
		if (!COptionsManager.instance.IsLocalisationAccepted() && activeLanguage != "English")
		{
			string text = CLocalisationManager.GetText("IG_Community_Translations_Message_Text");
			text = text.Replace("%language", CLocalisationManager.GetLanguageNameLocalised(activeLanguage));
			text = text.Replace("%proofreader", CLocalisationManager.GetTranslator(activeLanguage));
			mpLocalisation.Show(CLocalisationManager.GetText("IG_Community_Translations_Message_Title"), text, CLocalisationManager.GetText("IG_Community_Translations_Message_Site_Button"), CLocalisationManager.GetText("IG_Community_Translations_Message_Close_Button"), CLocalisationManager.GetText("IG_Community_Translations_Message_Tick_Box"), delegate
			{
				Application.OpenURL("http://l.ndemiccreations.com/?http://translation.ndemiccreations.com/");
			}, AcceptLocalisationMessage);
		}
		else
		{
			ShowVersionPopup();
		}
	}

	private void AcceptLocalisationMessage()
	{
		if (!COptionsManager.instance.IsLocalisationAccepted())
		{
			CUIManager.instance.HideOverlay("Red_Translation_Overlay", -1f);
		}
		ShowVersionPopup();
	}

	private void ShowVersionPopup()
	{
		if (!COptionsManager.instance.IsCurrentVersion())
		{
			COptionsManager.instance.SetVersion();
			CUIManager.instance.LocalisedConfirmOverlay(mpConfirmSingle, "FE_New_Version_Title", "FE_New_Version_Text", null, "OK");
		}
	}

	private void BoardGame()
	{
		Analytics.Event("Click BoardGame");
		CUIManager.instance.LocalisedConfirmOverlay(pressB: OpenBoardGameWebsite, overlay: CUIManager.instance.kickstarterConfirmOverlay, title: "FE_Board_Game_Popup_Header", body: "FE_Board_Game_Popup_Text", buttonA: "Close", buttonB: "FE_Getitnow");
	}

	private void OpenBoardGameWebsite()
	{
		NdemicAnalytics.OpenURL("www.plagueinc.com/gettheboardgame");
	}

	private void Mobile()
	{
		Analytics.Event("Click Mobile");
		CUIManager.instance.LocalisedConfirmOverlay(pressB: OpenPlagueWebsite, overlay: CUIManager.instance.mobileConfirmOverlay, title: "FE_Mobile_Phone_Title", body: "FE_Mobile_Phone_Text", buttonA: "FE_Mobile_Phone_Cancel", buttonB: "FE_Mobile_Phone_Open");
	}

	private void OpenPlagueWebsite()
	{
		Analytics.Event("Visit Mobile");
		Application.OpenURL("http://l.ndemiccreations.com/?http://www.plagueinc.com");
	}

	private void Facebook()
	{
		CSocialShare.instance.OpenFacebook();
	}

	private void Twitter()
	{
		CSocialShare.instance.OpenTwitter();
	}

	private void Merchandise()
	{
		Analytics.Event("Click Merchandise");
		IGameScreen screen = CUIManager.instance.GetScreen("MainMenuScreen");
		CUIManager.instance.SaveBreadcrumbCurrent();
		CUIManager.instance.SetSubScreen(screen.GetSubScreen("Menu_Sub_Merchandise"));
	}

	public void OnNetworkConnectionError()
	{
		CConfirmOverlay overlay = CUIManager.instance.redSingleButtonConfirmOverlay;
		CUIManager.instance.LocalisedConfirmOverlay(pressA: delegate
		{
			CUIManager.instance.HideOverlay(overlay, -1f);
		}, overlay: overlay, title: "FE_Multiplayer_PopUp_Network_Connection_Error_Title", body: "FE_Multiplayer_PopUp_Network_Connection_Error_Text", buttonA: "OK");
	}

	public void OnFriendMultiplayerMismatchVersionError()
	{
		CConfirmOverlay overlay = CUIManager.instance.redSingleButtonConfirmOverlay;
		CUIManager.instance.LocalisedConfirmOverlay(pressA: delegate
		{
			CUIManager.instance.HideOverlay(overlay, -1f);
		}, overlay: overlay, title: "FE_Multiplayer_PopUp_Network_Friend_Mismatch_Version_Title", body: "FE_Multiplayer_PopUp_Network_Friend_Mismatch_Version_Text", buttonA: "OK");
	}

	public void OnMultiplayerVersionError()
	{
		CConfirmOverlay overlay = CUIManager.instance.redSingleButtonConfirmOverlay;
		CUIManager.instance.LocalisedConfirmOverlay(pressA: delegate
		{
			CUIManager.instance.HideOverlay(overlay, -1f);
		}, overlay: overlay, title: "FE_Multiplayer_PopUp_Version_Error_Title", body: "FE_Multiplayer_PopUp_Version_Error_Text", buttonA: "OK");
	}
}
