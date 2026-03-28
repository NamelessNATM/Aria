// Extracted from Monolith
	public class PIETutorialSystem : TutorialSystem
	{
		private TutorialPopupOverlay majorPopupOverlay;

		private TutorialPopupOverlay minorRedPopupOverlay;

		private TutorialPopupOverlay minorBluePopupOverlay;

		public TutorialModuleObject[] tutorialModuleObjects;

		private string highlightModuleName;

		[SerializeField]
		private IList<string> completedModuleNames;

		public bool JustPlayedTutorial { get; set; }

		public bool DidWinTutorial { get; set; }

		public bool CompletedGeneTutorial { get; set; }

		public bool CompletedDifficultyTutorial { get; set; }

		private IEnumerator Start()
		{
			base.StandaloneTutorialMode = true;
			base.Initialize();
			TutorialSystem.Instance = this;
			TutorialModuleObject[] array = tutorialModuleObjects;
			foreach (TutorialModuleObject module in array)
			{
				module.gameObject.SetActive(value: false);
			}
			completedModuleNames = new List<string>();
			yield return null;
			yield return null;
			majorPopupOverlay = CUIManager.instance.GetOverlay("Tut_Major_Overlay") as TutorialPopupOverlay;
			minorBluePopupOverlay = CUIManager.instance.GetOverlay("Tut_Minor_Overlay_Blue") as TutorialPopupOverlay;
			minorRedPopupOverlay = CUIManager.instance.GetOverlay("Tut_Minor_Overlay_Red") as TutorialPopupOverlay;
			if (majorPopupOverlay == null || minorBluePopupOverlay == null || minorRedPopupOverlay == null)
			{
				UnityEngine.Debug.LogError("Tutorial popups not found! disabling tutorial system!");
				TutorialSystem.DisableTutorial();
			}
			else
			{
				majorPopupOverlay.RegisterClickCallbacks(OnMajorPopupOkButtonClick);
				minorBluePopupOverlay.RegisterClickCallbacks(OnMinorPopupOkButtonClick);
				minorRedPopupOverlay.RegisterClickCallbacks(OnMinorPopupOkButtonClick);
			}
			base.transform.localPosition = Vector3.back * 1000f;
		}

		private void Update()
		{
			if (Input.GetMouseButtonDown(0) || CSteamControllerManager.instance.GetActionDown(CSteamControllerManager.instance.currentSelectAction))
			{
				highlightModuleName = currentModuleName;
			}
			else if (Input.GetMouseButtonUp(0) || CSteamControllerManager.instance.GetActionUp(CSteamControllerManager.instance.currentSelectAction))
			{
				StartCoroutine(HighlightModule(highlightModuleName));
			}
		}

		private IEnumerator HighlightModule(string moduleName)
		{
			yield return null;
			yield return null;
			if (moduleName != null && moduleName == currentModuleName)
			{
				if (majorPopupOverlay.gameObject.activeInHierarchy)
				{
					majorPopupOverlay.PlayHighlight();
				}
				if (minorRedPopupOverlay.gameObject.activeInHierarchy)
				{
					minorRedPopupOverlay.PlayHighlight();
				}
				if (minorBluePopupOverlay.gameObject.activeInHierarchy)
				{
					minorBluePopupOverlay.PlayHighlight();
				}
			}
			highlightModuleName = null;
		}

		protected override void OnModuleUpdate(AurochDigital.Tutorial.Module module)
		{
			Popup popup = module.Popup[0];
			TutorialPopupOverlay tutorialPopupOverlay;
			if (popup.PopupType == PopupType.Major)
			{
				tutorialPopupOverlay = majorPopupOverlay;
			}
			else if (popup.PopupType == PopupType.MinorBlue)
			{
				tutorialPopupOverlay = minorBluePopupOverlay;
			}
			else
			{
				if (popup.PopupType != PopupType.MinorRed)
				{
					UnityEngine.Debug.LogError("Could not determine popuptype! therefore not updating");
					return;
				}
				tutorialPopupOverlay = minorRedPopupOverlay;
			}
			TutorialModuleObject tutorialModuleObject = tutorialModuleObjects.SingleOrDefault((TutorialModuleObject x) => x.moduleName == module.Name);
			if (tutorialModuleObject != null && tutorialModuleObject.moduleName == module.Name)
			{
				tutorialModuleObject.gameObject.SetActive(value: true);
				tutorialPopupOverlay.transform.parent = tutorialModuleObject.tutorialPopupTransform;
				tutorialPopupOverlay.transform.localPosition = Vector3.zero;
				tutorialPopupOverlay.transform.localScale = Vector3.one;
				if (tutorialModuleObject.tutorialHighlightTransforms != null)
				{
					Transform[] tutorialHighlightTransforms = tutorialModuleObject.tutorialHighlightTransforms;
					foreach (Transform transform in tutorialHighlightTransforms)
					{
						transform.gameObject.SetActive(value: true);
					}
				}
				if (module.Achievement.HasValue)
				{
					UnityEngine.Debug.Log("AWARD ACHIEVEMENT: " + module.Achievement.Value);
					CGameManager.AwardAchievement(module.Achievement.Value);
				}
				string empty = string.Empty;
				if (popup.PopupType == PopupType.Major)
				{
					empty = CLocalisationManager.GetText(popup.Title);
					tutorialPopupOverlay.SetTitle(empty);
				}
				List<string> list = new List<string>();
				CSteamControllerManager instance = CSteamControllerManager.instance;
				if (instance.controllerActive && tutorialPopupOverlay.glyphsGameObject != null && !string.IsNullOrEmpty(popup.SCDescription))
				{
					List<string> list2 = new List<string>();
					if (!string.IsNullOrEmpty(popup.ControllerDigitalAction1))
					{
						list2.Add(popup.ControllerDigitalAction1);
					}
					if (!string.IsNullOrEmpty(popup.ControllerDigitalAction2))
					{
						list2.Add(popup.ControllerDigitalAction2);
					}
					if (!string.IsNullOrEmpty(popup.ControllerDigitalAction3))
					{
						list2.Add(popup.ControllerDigitalAction3);
					}
					if (!string.IsNullOrEmpty(popup.ControllerDigitalAction4))
					{
						list2.Add(popup.ControllerDigitalAction4);
					}
					foreach (string item in list2)
					{
						ESteamControllerDigitalAction eSteamControllerDigitalAction = (ESteamControllerDigitalAction)(int)Enum.Parse(typeof(ESteamControllerDigitalAction), item);
						if (Enum.IsDefined(typeof(ESteamControllerDigitalAction), eSteamControllerDigitalAction) && instance.GetGlyphNames(eSteamControllerDigitalAction, out var names) > 0)
						{
							list.AddRange(names);
						}
					}
					if (!string.IsNullOrEmpty(popup.ControllerAnalogAction))
					{
						ESteamControllerAnalogAction eSteamControllerAnalogAction = (ESteamControllerAnalogAction)(int)Enum.Parse(typeof(ESteamControllerAnalogAction), popup.ControllerAnalogAction);
						if (Enum.IsDefined(typeof(ESteamControllerAnalogAction), eSteamControllerAnalogAction) && instance.GetGlyphNames(eSteamControllerAnalogAction, out var names2) > 0)
						{
							list.AddRange(names2);
						}
					}
					if (list.Count >= 4)
					{
						if (list.Contains("stick_dpad_e") && list.Contains("stick_dpad_n") && list.Contains("stick_dpad_s") && list.Contains("stick_dpad_w"))
						{
							list.Remove("stick_dpad_e");
							list.Remove("stick_dpad_n");
							list.Remove("stick_dpad_s");
							list.Remove("stick_dpad_w");
							list.Add("stick_move");
						}
						else if (list.Contains("pad_l_dpad_e") && list.Contains("pad_l_dpad_n") && list.Contains("pad_l_dpad_s") && list.Contains("pad_l_dpad_w"))
						{
							list.Remove("pad_l_dpad_e");
							list.Remove("pad_l_dpad_n");
							list.Remove("pad_l_dpad_s");
							list.Remove("pad_l_dpad_w");
							list.Add("pad_l");
						}
						else if (list.Contains("pad_r_dpad_e") && list.Contains("pad_r_dpad_n") && list.Contains("pad_r_dpad_s") && list.Contains("pad_r_dpad_w"))
						{
							list.Remove("pad_r_dpad_e");
							list.Remove("pad_r_dpad_n");
							list.Remove("pad_r_dpad_s");
							list.Remove("pad_r_dpad_w");
							list.Add("pad_r");
						}
					}
					if (list.Count > 0)
					{
						tutorialPopupOverlay.glyphsGameObject.SetActive(value: true);
						tutorialPopupOverlay.frameStretch.borderPadding.y = tutorialPopupOverlay.controllerFramePadding;
						tutorialPopupOverlay.glyph1GameObject.SetActive(value: true);
						tutorialPopupOverlay.glyph1Tex.spriteName = list[0];
						tutorialPopupOverlay.glyph1Tex.MakePixelPerfect();
					}
					if (list.Count > 1)
					{
						tutorialPopupOverlay.glyph2GameObject.SetActive(value: true);
						tutorialPopupOverlay.glyph2Tex.spriteName = list[1];
						tutorialPopupOverlay.glyph2Tex.MakePixelPerfect();
					}
					else
					{
						tutorialPopupOverlay.glyph2GameObject.SetActive(value: false);
					}
				}
				string localisedText;
				if (list.Count > 0)
				{
					localisedText = CLocalisationManager.GetLocalisedText(popup.SCDescription, module.LocalisedDictionary);
				}
				else
				{
					if (tutorialPopupOverlay.glyphsGameObject != null)
					{
						tutorialPopupOverlay.glyphsGameObject.SetActive(value: false);
						tutorialPopupOverlay.frameStretch.borderPadding.y = tutorialPopupOverlay.standardFramePadding;
					}
					localisedText = CLocalisationManager.GetLocalisedText(popup.Description, module.LocalisedDictionary);
				}
				tutorialPopupOverlay.SetMessage(localisedText);
				if (popup.Buttons.Count > 0)
				{
					string text = CLocalisationManager.GetText(popup.Buttons[0].Description);
					tutorialPopupOverlay.SetButtonTitle(text);
					tutorialPopupOverlay.SetButtonState(state: true);
				}
				else
				{
					tutorialPopupOverlay.SetButtonTitle(string.Empty);
					tutorialPopupOverlay.SetButtonState(state: false);
				}
				if (popup.DismissTimeout != -1)
				{
					tutorialModuleObject.autoDismiss.Initialize(popup.DismissTimeout, delegate
					{
						CUIManager.instance.HideOverlay(TutorialPopupOverlay.Current, -1f);
						PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
						pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
					});
				}
				base.OnModuleUpdate(module);
				if (!CUIManager.instance.IsActiveOverlay(tutorialPopupOverlay.name))
				{
					CUIManager.instance.ShowOverlay(tutorialPopupOverlay, -1f);
				}
				if (instance.controllerActive)
				{
					StartCoroutine(ResetPopup(tutorialPopupOverlay.gameObject));
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Could not find module :" + module.Name + " therefore not updating");
			}
		}

		private IEnumerator ResetPopup(GameObject popupGameObject)
		{
			popupGameObject.SetActive(value: false);
			yield return null;
			popupGameObject.SetActive(value: true);
		}

		public override void ResetAndRewind()
		{
			CUIManager.instance.HideOverlay(majorPopupOverlay, -1f);
			CUIManager.instance.HideOverlay(minorBluePopupOverlay, -1f);
			CUIManager.instance.HideOverlay(minorRedPopupOverlay, -1f);
			TutorialModuleObject[] array = tutorialModuleObjects;
			foreach (TutorialModuleObject tutorialModuleObject in array)
			{
				tutorialModuleObject.autoDismiss.Initialized = false;
				tutorialModuleObject.gameObject.SetActive(value: false);
			}
			completedModuleNames.Clear();
			TutorialSystem.DisableTutorial();
			base.StandaloneTutorialMode = true;
			Initialize();
			DidWinTutorial = false;
			JustPlayedTutorial = false;
			CompletedDifficultyTutorial = false;
			CompletedGeneTutorial = false;
		}

		public void ResetInGameTutorials()
		{
			foreach (KeyValuePair<string, AurochDigital.Tutorial.Module> module in modules)
			{
				string sectionName = module.Value.SectionName;
				if (sectionName != "Genes" || sectionName != "GameDifficultyScreen")
				{
					module.Value.Complete = 0;
					PlayerPrefs.SetInt(module.Value.Name, module.Value.Complete);
				}
			}
		}

		public void TutorialHighlightSetActive(string moduleName, bool isActive)
		{
			modules.TryGetValue(moduleName, out var currentModule);
			TutorialModuleObject tutorialModuleObject = tutorialModuleObjects.SingleOrDefault((TutorialModuleObject x) => x.moduleName == currentModule.Name);
			if (!(tutorialModuleObject != null))
			{
				return;
			}
			tutorialModuleObject.gameObject.SetActive(isActive);
			if (tutorialModuleObject.tutorialHighlightTransforms != null)
			{
				Transform[] tutorialHighlightTransforms = tutorialModuleObject.tutorialHighlightTransforms;
				foreach (Transform transform in tutorialHighlightTransforms)
				{
					transform.gameObject.SetActive(isActive);
				}
			}
		}

		public TutorialPopupOverlay GetCurrentPopupOverlay()
		{
			modules.TryGetValue(currentModuleName, out var value);
			if (value != null)
			{
				Popup popup = value.Popup[0];
				TutorialPopupOverlay result = null;
				if (popup.PopupType == PopupType.Major)
				{
					result = majorPopupOverlay;
				}
				else if (popup.PopupType == PopupType.MinorBlue)
				{
					result = minorBluePopupOverlay;
				}
				else if (popup.PopupType == PopupType.MinorRed)
				{
					result = minorRedPopupOverlay;
				}
				return result;
			}
			return null;
		}

		private void OnMinorPopupOkButtonClick()
		{
			StartCoroutine(UpdateTutorial());
		}

		private void OnMajorPopupOkButtonClick()
		{
			StartCoroutine(UpdateTutorial());
		}

		public IEnumerator UpdateTutorial()
		{
			yield return new WaitForEndOfFrame();
			if (!(currentModuleName != string.Empty))
			{
				yield break;
			}
			modules.TryGetValue(currentModuleName, out var currentModule);
			currentModule.Complete = 1;
			PlayerPrefs.SetInt(currentModule.Name, currentModule.Complete);
			completedModuleNames.Add(currentModule.Name);
			Refresh();
			TutorialModuleObject tutorialModuleObject = tutorialModuleObjects.SingleOrDefault((TutorialModuleObject x) => x.moduleName == currentModule.Name);
			if (tutorialModuleObject != null && tutorialModuleObject.moduleName == currentModule.Name)
			{
				if (tutorialModuleObject.autoDismiss != null)
				{
					tutorialModuleObject.autoDismiss.Reset();
				}
				bool preventDisable = false;
				if (tutorialModuleObject.tutorialHighlightTransforms != null)
				{
					Transform[] tutorialHighlightTransforms = tutorialModuleObject.tutorialHighlightTransforms;
					foreach (Transform highlight in tutorialHighlightTransforms)
					{
						HighlightCustomDismiss highlightCustomDismiss = highlight.GetComponent<HighlightCustomDismiss>();
						if (highlightCustomDismiss == null)
						{
							highlight.gameObject.SetActive(value: false);
						}
						else
						{
							preventDisable = true;
						}
					}
				}
				if (!preventDisable)
				{
					tutorialModuleObject.gameObject.SetActive(value: false);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Could not find module :" + currentModule.Name + " to disable");
			}
			if (currentModule.LinkType == LinkType.Next)
			{
				foreach (ITutorial tutorialInterface2 in tutorialInterfaces.ToList())
				{
					tutorialInterface2.OnTutorialComplete(currentModule);
				}
				int nextModuleIndex2 = 0;
				for (int index2 = 0; index2 < tutorialModuleObjects.Length; index2++)
				{
					if (currentModuleName.Equals(tutorialModuleObjects[index2].moduleName))
					{
						nextModuleIndex2 = ((index2 + 1 >= tutorialModuleObjects.Length) ? index2 : (index2 + 1));
						break;
					}
				}
				currentModuleName = string.Empty;
				currentModuleSectionName = string.Empty;
				modules.TryGetValue(tutorialModuleObjects[nextModuleIndex2].moduleName, out var nextModule2);
				if (nextModule2 != null)
				{
					TutorialSystem.CheckModule(() => true, nextModule2.Name, (nextModule2.SectionName != currentModuleSectionName) ? true : false);
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find next module to trigger");
				}
			}
			else
			{
				if (currentModule.LinkType != 0)
				{
					yield break;
				}
				CUIManager.instance.HideOverlay(TutorialPopupOverlay.Current, -1f);
				int nextModuleIndex = 0;
				for (int index = 0; index < tutorialModuleObjects.Length; index++)
				{
					if (currentModuleName.Equals(tutorialModuleObjects[index].moduleName))
					{
						nextModuleIndex = ((index + 1 >= tutorialModuleObjects.Length) ? index : (index + 1));
						break;
					}
				}
				currentModuleName = string.Empty;
				modules.TryGetValue(tutorialModuleObjects[nextModuleIndex].moduleName, out var nextModule);
				if (nextModule == null)
				{
					UnityEngine.Debug.LogError("ERROR: Could not retrieve next module to update current module section name");
				}
				if (nextModule.SectionName != currentModuleSectionName)
				{
					currentModuleSectionName = string.Empty;
				}
				foreach (ITutorial tutorialInterface in tutorialInterfaces.ToList())
				{
					tutorialInterface.OnTutorialComplete(currentModule);
				}
			}
		}

		public static void SuspendActiveTutorial()
		{
			PIETutorialSystem tutorialSystem = TutorialSystem.Instance as PIETutorialSystem;
			if (tutorialSystem.TutorialState != 1)
			{
				return;
			}
			tutorialSystem.modules.TryGetValue(tutorialSystem.currentModuleName, out var value);
			foreach (ITutorial item in tutorialSystem.tutorialInterfaces.ToList())
			{
				item.OnTutorialSuspend(value);
			}
			if (tutorialSystem.currentModuleName != string.Empty)
			{
				TutorialModuleObject tutorialModuleObject = tutorialSystem.tutorialModuleObjects.FirstOrDefault((TutorialModuleObject x) => x.moduleName == tutorialSystem.currentModuleName);
				if (tutorialModuleObject != null)
				{
					tutorialModuleObject.gameObject.SetActive(value: false);
				}
			}
		}

		public static void ResumeActiveTutorial()
		{
			PIETutorialSystem tutorialSystem = TutorialSystem.Instance as PIETutorialSystem;
			if (tutorialSystem.TutorialState != 1)
			{
				return;
			}
			tutorialSystem.modules.TryGetValue(tutorialSystem.currentModuleName, out var value);
			foreach (ITutorial item in tutorialSystem.tutorialInterfaces.ToList())
			{
				item.OnTutorialResume(value);
			}
			if (tutorialSystem.currentModuleName != string.Empty)
			{
				TutorialModuleObject tutorialModuleObject = tutorialSystem.tutorialModuleObjects.FirstOrDefault((TutorialModuleObject x) => x.moduleName == tutorialSystem.currentModuleName);
				if (tutorialModuleObject != null)
				{
					tutorialModuleObject.gameObject.SetActive(value: true);
				}
			}
		}
	}
}
