// Extracted from Monolith
public class CMainCustomSubScreen : CMainSubScreen
{
	private const EUGCQuery defaultAllSort = EUGCQuery.k_EUGCQuery_RankedByVote;

	[Header("Navigation table elements")]
	public UICustomScenarioTableElement customScenarioObjectPrefab;

	public UITable customScenarioTable;

	private UICustomScenarioTableElement selectedScenarioElement;

	public UIButton navigationTablePreviousButton;

	public UIButton navigationTableNextButton;

	public UILabel fromTableCellValueLabel;

	public UILabel toTableCellValueLabel;

	public UILabel totalTableCellsValueLabel;

	public UITable tabTable;

	public UIToggle featuredTabToggle;

	public UIToggle allTabToggle;

	public UIToggle subscribedTabToggle;

	public UIToggle localfilesTabToggle;

	public UIToggle newFilesTabToggle;

	public UIButton useEditorTabButton;

	public UIButton subscribeButton;

	public UILabel subscribePlayButtonLabel;

	public UIButton unsubscribeButton;

	public UIButton moreInformationButton;

	public UIButton reportBugButton;

	public UIButton showMoreFromAuthorButton;

	public UIToggle settingsToggle;

	public GameObject localScenarioHeader;

	public GameObject onlineScenarioHeader;

	public UISlider scenarioDownloadProgressBar;

	public GameObject scenarioDownloadProgressContainer;

	public GameObject[] scenarioDetailViews;

	[Header("Recent, Subscribed, Refresh buttons/toggles")]
	public UIDropdownPopupList categoryDropdown;

	public UIDropdownPopupList languageTagDropdown;

	public UIButton refreshTableButton;

	public Transform dropDownSlot1Transform;

	public Transform dropDownSlot2Transform;

	[Header("Refresh Panel")]
	public GameObject refreshPanelRoot;

	public GameObject refreshingObject;

	public GameObject noResultsFoundObject;

	public GameObject featuredNoResults;

	public UIInput searchInputField;

	public UIButton clearSearchTextButton;

	public UIScrollBar scenarioListScrollBar;

	private List<UICustomScenarioTableElement> scenarioButtons;

	private IDictionary<ulong, int> cachedVotes;

	private UIScenarioDetails selectedScenarioDetails;

	public int numberOfScenarioCellsPerPage = 50;

	private int totalScenarioCells;

	private int fromScenarioTableCellValue;

	private int toScenarioTableCellValue;

	private bool showFeatured;

	private bool showSubscribed;

	private bool showAll;

	private bool showNew;

	private bool showLocal;

	private bool isLoading;

	private string currentSearch = string.Empty;

	private string currentCategory = "All Categories";

	private uint currentPage;

	private int pageSize = 50;

	private int ndemicPageSize = 20;

	private int currentIndex;

	public GameObject settingsListPanel;

	public UIGrid settingsGrid;

	private bool openSettings;

	private ulong selectedTableCellPublishID;

	private ulong previewDownloadID;

	private SteamUGCHandler steamUGCHandler;

	private CSLocalUGCHandler localUGCHandler;

	private ScenarioInformation selectedScenarioInformation;

	private string selectedLanguage;

	private static IList<ulong> featuredIDs;

	private static IList<ulong> ndemicFeaturedIDs;

	private HashSet<long> ndemicFavouriteIds;

	private HashSet<ulong> recentIds;

	private List<CustomScenarioMetadata> ndemicMetadata;

	private int ndemicMetadataTotal;

	private int ndemicMetadataPage;

	private int currentScenarioLength;

	private int selectedIndex;

	private CustomScenarioMetadata ndemicSelectedMetadata => (selectedIndex != -1) ? ndemicMetadata[selectedIndex] : null;

	public override void Initialise()
	{
		base.Initialise();
		cachedVotes = new Dictionary<ulong, int>();
		scenarioButtons = new List<UICustomScenarioTableElement>();
		featuredIDs = new List<ulong>();
		ndemicFeaturedIDs = new List<ulong>();
		ndemicFavouriteIds = new HashSet<long>();
		recentIds = new HashSet<ulong>();
		ndemicMetadata = new List<CustomScenarioMetadata>();
		selectedLanguage = string.Empty;
		ndemicMetadataTotal = 0;
		EventDelegate.Set(unsubscribeButton.onClick, OnUnsubscribeButtonClick);
		EventDelegate.Set(moreInformationButton.onClick, OnMoreInformationButtonClick);
		EventDelegate.Set(reportBugButton.onClick, OnReportScenarioButtonClick);
		EventDelegate.Set(showMoreFromAuthorButton.onClick, OnShowMoreFromAuthorButtonClick);
		EventDelegate.Set(subscribeButton.onClick, OnSubscribePlayButtonClick);
		EventDelegate.Add(settingsToggle.onChange, OnSettingsToggleChange);
		EventDelegate.Set(searchInputField.onSubmit, OnSearchInputFieldValueChange);
		EventDelegate.Set(clearSearchTextButton.onClick, OnClearSearch);
		EventDelegate.Set(useEditorTabButton.onClick, OnUseEditorTabButtonClick);
		string localCacheDirectory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + Path.DirectorySeparatorChar + "Ndemic Creations" + Path.DirectorySeparatorChar + "Plague Inc. Evolved" + Path.DirectorySeparatorChar + "Scenario Cache" + Path.DirectorySeparatorChar;
		steamUGCHandler = new SteamUGCHandler();
		steamUGCHandler.Initialise(localCacheDirectory);
		localUGCHandler = new CSLocalUGCHandler();
		localUGCHandler.CacheLocalScenarioData();
		categoryDropdown.Clear();
		categoryDropdown.AddListElements(string.Empty, CSCategoryTags.categoryTags);
		categoryDropdown.SetByValue("All Categories");
		EventDelegate.Set(categoryDropdown.onSelect, OnCategoryDropdownChange);
		languageTagDropdown.AddElement("All Languages", active: true, "All Languages");
		string[] languages = CLocalisationManager.GetLanguages();
		foreach (string value in languages)
		{
			languageTagDropdown.AddElement(value, active: true, value);
		}
		languageTagDropdown.SetByValue("All Languages");
		EventDelegate.Set(languageTagDropdown.onSelect, OnLanguageDropdownChange);
		scenarioDetailViews[1].GetComponent<UIScenarioDetails>().Initialize();
		CActionManager.instance.AddListener("SC_INPUT_TAB_LEFT", TabLeft, base.gameObject, -1);
		CActionManager.instance.AddListener("SC_INPUT_TAB_RIGHT", TabRight, base.gameObject, -1);
		ndemicFavouriteIds = CustomScenarioCache.GetCachedIDs();
	}

	public override void SetActive(bool state)
	{
		base.SetActive(state);
		if (state)
		{
			StopCoroutine(DownloadFeaturedItems());
			StartCoroutine(DownloadFeaturedItems());
			subscribeButton.gameObject.SetActive(value: false);
			settingsListPanel.SetActive(value: false);
			scenarioDetailViews[0].SetActive(value: true);
			scenarioDetailViews[1].SetActive(value: false);
			showFeatured = true;
			showAll = false;
			showNew = false;
			showSubscribed = false;
			showLocal = false;
			currentPage = 1u;
			SetTabToggleState(showFeatured, showAll, showNew, showSubscribed, showLocal);
			isLoading = true;
			SetRefreshPanelState(isLoading, resultsFound: false);
			selectedScenarioElement = null;
			selectedTableCellPublishID = 0uL;
			selectedScenarioInformation = null;
			languageTagDropdown.SetByValue("All Languages");
			categoryDropdown.SetByValue("All Categories");
			steamUGCHandler.onUGCQueryError = OnUGCQueryError;
			steamUGCHandler.onUGCSteamDetailsQueryCompleted = OnUGCSteamDetailsQueryCompleted;
			Invoke("OnRefreshTableViewButtonClick", 1f);
			searchInputField.label.text = CLocalisationManager.GetText("FE_Search");
			StopCoroutine(RefreshLocalScenarioData());
			StartCoroutine(RefreshLocalScenarioData());
		}
		else
		{
			steamUGCHandler.onUGCSteamDetailsQueryCompleted = null;
			StopCoroutine(RefreshLocalScenarioData());
			StopCoroutine(DownloadFeaturedItems());
		}
	}

	public void OnSettingsToggleChange()
	{
		if (UIToggle.current.value)
		{
			openSettings = true;
			moreInformationButton.gameObject.SetActive(value: false);
			showMoreFromAuthorButton.gameObject.SetActive(showAll);
			unsubscribeButton.gameObject.SetActive(selectedScenarioElement.isSubscribed);
			settingsGrid.repositionNow = true;
			settingsGrid.Reposition();
		}
	}

	public void OnCategoryDropdownChange()
	{
		currentCategory = UIDropdownPopupList.current.value;
		if (showAll || showNew)
		{
			currentPage = 1u;
			UpdateSearchResults();
		}
	}

	public void OnLanguageDropdownChange()
	{
		selectedLanguage = UIDropdownPopupList.current.value;
		if (showAll || showNew)
		{
			currentPage = 1u;
			UpdateSearchResults();
		}
	}

	public void Update()
	{
		if (settingsToggle != null && settingsToggle.value && (Input.GetMouseButtonUp(0) || CSteamControllerManager.instance.GetActionUp(CSteamControllerManager.instance.currentSelectAction)) && !openSettings)
		{
			settingsToggle.value = false;
		}
		if (previewDownloadID != 0 && (bool)scenarioDownloadProgressBar)
		{
			float? num = steamUGCHandler.ItemDownloadProgress(previewDownloadID);
			scenarioDownloadProgressBar.value = ((!num.HasValue) ? 0f : num.Value);
		}
	}

	private void LateUpdate()
	{
		openSettings = false;
	}

	private void OnUGCQueryError(string error)
	{
		isLoading = false;
		if (!showLocal)
		{
			if (CGameManager.game != null)
			{
				UnityEngine.Debug.LogError("UGC QUERY ERROR WHILST GAME IN PROGRESS, SUPPRESSING POPUP: " + error);
				return;
			}
			CConfirmOverlay redConfirmOverlay = CUIManager.instance.redConfirmOverlay;
			redConfirmOverlay.ShowLocalised("UGC_Steam_Error_Title", "UGC_Steam_Error_Text", null, "OK");
			redConfirmOverlay.Body = redConfirmOverlay.Body.Replace("%error", error);
		}
	}

	private void OnUGCSteamDetailsQueryCompleted(ulong[] publishedFileIDs, string[] fileTitles, string[] fileDescriptions, uint[] fileVoteUps, uint[] fileVoteDowns, float[] fileScores, bool[] fileSubscriptionStatuses, uint totalResults)
	{
		isLoading = false;
		if (showLocal)
		{
			return;
		}
		bool resultsFound = publishedFileIDs.Length >= 1;
		SetRefreshPanelState(isLoading, resultsFound);
		for (int i = 0; i < publishedFileIDs.Length || currentScenarioLength < scenarioButtons.Count; i++)
		{
			if (i >= publishedFileIDs.Length)
			{
				UICustomScenarioTableElement uICustomScenarioTableElement = scenarioButtons[currentScenarioLength];
				UICustomScenarioTableElement.PoolObject(uICustomScenarioTableElement);
				EventDelegate.Remove(uICustomScenarioTableElement.button.onClick, OnScenarioElementSelect);
				scenarioButtons.RemoveAt(currentScenarioLength);
				i--;
			}
			else
			{
				if (recentIds.Contains(publishedFileIDs[i]))
				{
					continue;
				}
				recentIds.Add(publishedFileIDs[i]);
				UICustomScenarioTableElement to;
				if (currentScenarioLength >= scenarioButtons.Count)
				{
					to = UICustomScenarioTableElement.CreateObject(customScenarioObjectPrefab);
					to.name = "Friend_" + i;
					to.transform.parent = customScenarioTable.transform;
					to.transform.localPosition = Vector3.zero;
					to.transform.localScale = Vector3.one;
					CControllerCursorAnchor componentInChildren = to.GetComponentInChildren<CControllerCursorAnchor>();
					if (componentInChildren != null)
					{
						componentInChildren.panel = NGUITools.FindInParents<UIPanel>(to.gameObject);
					}
					scenarioButtons.Add(to);
				}
				else
				{
					to = scenarioButtons[currentScenarioLength];
				}
				EventDelegate.Set(to.button.onClick, OnScenarioElementSelect);
				int rating = -1;
				if (!showLocal && fileScores != null && fileVoteUps[i] + fileVoteDowns[i] > 25)
				{
					rating = Mathf.CeilToInt(fileScores[i] * 5f);
				}
				to.PopulateWithData(publishedFileIDs[i], fileTitles[i], rating, fileSubscriptionStatuses[i], isFeatured: false, isLocal: false, string.Empty);
				steamUGCHandler.DownloadPreviewFile(publishedFileIDs[i], 0u, delegate(byte[] downloadedData, ulong forPublishFileID)
				{
					Texture2D texture2D = new Texture2D(1, 1);
					texture2D.LoadImage(downloadedData);
					if (to.publishedFileID == forPublishFileID)
					{
						to.ThumbnailTexture = texture2D;
						if (to.gameObject.activeSelf)
						{
							to.StartCoroutine(to.FadeThumbNail());
						}
					}
				});
				if (fileScores == null && showFeatured)
				{
					steamUGCHandler.GetUGCPublishedItemVoteAndScoreDetails(publishedFileIDs[i], delegate(ulong publishID, int voteUps, int voteDowns, int reports, float score)
					{
						if (to.publishedFileID == publishID && voteUps + voteDowns > 25)
						{
							rating = Mathf.CeilToInt(score * 5f);
							to.SetRating(rating);
						}
					});
				}
			}
			currentScenarioLength++;
		}
		customScenarioTable.repositionNow = true;
		customScenarioTable.Reposition();
		UpdatePaging((int)totalResults + ndemicMetadataTotal, publishedFileIDs.Length + ndemicMetadataPage);
	}

	private void UpdatePaging(int total, int downloaded)
	{
		if (total == 0)
		{
			fromTableCellValueLabel.text = "0";
			toTableCellValueLabel.text = "0";
			totalTableCellsValueLabel.text = "0";
			navigationTableNextButton.gameObject.SetActive(value: false);
			navigationTablePreviousButton.gameObject.SetActive(value: false);
			return;
		}
		int num = total / pageSize;
		navigationTableNextButton.gameObject.SetActive(currentPage - 1 < num);
		navigationTablePreviousButton.gameObject.SetActive(currentPage > 1);
		int num2 = pageSize + ndemicPageSize;
		int num3 = (int)((currentPage - 1) * num2 + 1);
		int num4 = Mathf.CeilToInt((float)(total - ndemicMetadataTotal) * 1f / (float)pageSize);
		int num5 = Mathf.CeilToInt((float)ndemicMetadataTotal * 1f / (float)ndemicPageSize);
		if (currentPage > num5)
		{
			num2 = pageSize;
			num3 = 1 + num5 * ndemicPageSize + (int)((currentPage - 1) * pageSize);
		}
		else if (currentPage > num4)
		{
			num2 = ndemicPageSize;
			num3 = 1 + num4 * pageSize + (int)((currentPage - 1) * ndemicPageSize);
		}
		int num6 = Mathf.Min(num3 + (downloaded - 1), num3 + num2 - 1, total);
		fromTableCellValueLabel.text = num3.ToString();
		toTableCellValueLabel.text = num6.ToString();
		totalTableCellsValueLabel.text = total.ToString();
	}

	public void OnPreviousNavigationButtonClick()
	{
		isLoading = true;
		SetRefreshPanelState(isLoading, resultsFound: false);
		scenarioListScrollBar.value = 0f;
		currentPage--;
		UpdateSearchResults();
	}

	public void OnNextNavigationButtonClick()
	{
		isLoading = true;
		SetRefreshPanelState(isLoading, resultsFound: false);
		scenarioListScrollBar.value = 0f;
		currentPage++;
		UpdateSearchResults();
	}

	public void OnRefreshTableViewButtonClick()
	{
		isLoading = true;
		SetRefreshPanelState(isLoading, resultsFound: false);
		scenarioListScrollBar.value = 0f;
		if (!showLocal)
		{
			StartCoroutine(CoIssueQuery(selectLast: false));
			if (showSubscribed)
			{
				steamUGCHandler.QueryFilteredUGCContent(EUserUGCList.k_EUserUGCList_Subscribed, EUserUGCListSortOrder.k_EUserUGCListSortOrder_SubscriptionDateDesc, string.Empty, null, currentPage);
			}
			else if (showFeatured)
			{
				steamUGCHandler.QuerySelectedUGCContent(featuredIDs);
			}
			else if (showNew)
			{
				EUGCQuery sortAndFilterType = EUGCQuery.k_EUGCQuery_RankedByTrend;
				IList<string> list = new List<string>();
				if (!string.IsNullOrEmpty(selectedLanguage) && !selectedLanguage.Equals("All Languages"))
				{
					list.Add(CLocalisationManager.GetSteamLanguageTag(selectedLanguage));
				}
				if (!currentCategory.Equals("All Categories"))
				{
					list.Add(currentCategory);
				}
				if (list.Count > 0)
				{
					currentPage = 1u;
				}
				steamUGCHandler.QueryAllUGCContent(sortAndFilterType, currentSearch, list, matchAnyTags: false, currentPage, 7u);
			}
			else
			{
				EUGCQuery sortAndFilterType2 = EUGCQuery.k_EUGCQuery_RankedByVote;
				IList<string> list2 = new List<string>();
				if (!string.IsNullOrEmpty(selectedLanguage) && !selectedLanguage.Equals("All Languages"))
				{
					list2.Add(CLocalisationManager.GetSteamLanguageTag(selectedLanguage));
				}
				if (!currentCategory.Equals("All Categories"))
				{
					list2.Add(currentCategory);
				}
				if (list2.Count > 0)
				{
					currentPage = 1u;
				}
				steamUGCHandler.QueryAllUGCContent(sortAndFilterType2, string.Empty, list2, matchAnyTags: false, currentPage, 0u);
			}
		}
		else if (localUGCHandler != null && localUGCHandler.CacheLocalScenarioData())
		{
			currentIndex = 0;
			currentPage = 1u;
			UpdatePaging(localUGCHandler.cachedScenariosInformation.Count, localUGCHandler.cachedScenariosInformation.Count);
			SetScenarioButtons(localUGCHandler.cachedScenariosInformation);
			SetRefreshPanelState(isLoading: false, resultsFound: true);
		}
		else
		{
			SetRefreshPanelState(isLoading: false, resultsFound: false);
		}
	}

	public void OnTabClick()
	{
		for (int i = 0; i < scenarioButtons.Count; i++)
		{
			UICustomScenarioTableElement uICustomScenarioTableElement = scenarioButtons[i];
			UICustomScenarioTableElement.PoolObject(uICustomScenarioTableElement);
			EventDelegate.Remove(uICustomScenarioTableElement.button.onClick, OnScenarioElementSelect);
			scenarioButtons.RemoveAt(i);
		}
		SetTabToggleState(featuredTabToggle.value, allTabToggle.value, newFilesTabToggle.value, subscribedTabToggle.value, localfilesTabToggle.value);
		scenarioDetailViews[0].SetActive(value: true);
		scenarioDetailViews[1].SetActive(value: false);
		selectedScenarioElement = null;
		selectedTableCellPublishID = 0uL;
		selectedScenarioInformation = null;
		currentPage = 1u;
		UpdateSearchResults();
	}

	private void UpdateSearchResults()
	{
		currentScenarioLength = 0;
		recentIds.Clear();
		isLoading = true;
		bool resultsFound = false;
		SetRefreshPanelState(isLoading, resultsFound);
		if (!showLocal)
		{
			StartCoroutine(CoIssueQuery(selectLast: false));
			if (showSubscribed)
			{
				steamUGCHandler.QueryFilteredUGCContent(EUserUGCList.k_EUserUGCList_Subscribed, EUserUGCListSortOrder.k_EUserUGCListSortOrder_SubscriptionDateDesc, string.Empty, null, currentPage);
			}
			else if (showFeatured)
			{
				steamUGCHandler.QuerySelectedUGCContent(featuredIDs);
			}
			else if (showNew)
			{
				EUGCQuery sortAndFilterType = EUGCQuery.k_EUGCQuery_RankedByTrend;
				IList<string> list = new List<string>();
				if (!string.IsNullOrEmpty(selectedLanguage) && !selectedLanguage.Equals("All Languages"))
				{
					list.Add(CLocalisationManager.GetSteamLanguageTag(selectedLanguage));
				}
				if (!currentCategory.Equals("All Categories"))
				{
					list.Add(currentCategory);
				}
				steamUGCHandler.QueryAllUGCContent(sortAndFilterType, currentSearch, list, matchAnyTags: false, currentPage, 7u);
			}
			else
			{
				EUGCQuery sortAndFilterType2 = EUGCQuery.k_EUGCQuery_RankedByVote;
				IList<string> list2 = new List<string>();
				if (!string.IsNullOrEmpty(selectedLanguage) && !selectedLanguage.Equals("All Languages"))
				{
					list2.Add(CLocalisationManager.GetSteamLanguageTag(selectedLanguage));
				}
				if (!currentCategory.Equals("All Categories"))
				{
					list2.Add(currentCategory);
				}
				steamUGCHandler.QueryAllUGCContent(sortAndFilterType2, currentSearch, list2, matchAnyTags: false, currentPage, 0u);
			}
		}
		else if (localUGCHandler != null && localUGCHandler.CacheLocalScenarioData())
		{
			currentIndex = (int)((currentPage - 1) * pageSize);
			List<ScenarioInformation> cachedScenariosInformation = localUGCHandler.cachedScenariosInformation;
			UpdatePaging(cachedScenariosInformation.Count, cachedScenariosInformation.Count);
			int count = cachedScenariosInformation.Count;
			SetScenarioButtons(cachedScenariosInformation.GetRange(currentIndex, Mathf.Clamp(count - currentIndex, 0, pageSize)));
			isLoading = false;
			resultsFound = true;
			SetRefreshPanelState(isLoading, resultsFound);
		}
		else
		{
			isLoading = false;
			resultsFound = false;
			SetRefreshPanelState(isLoading, resultsFound);
		}
	}

	private void SetScenarioButtons(IList<ScenarioInformation> scenarios)
	{
		for (int i = 0; i < scenarios.Count || i < scenarioButtons.Count; i++)
		{
			if (i >= scenarios.Count)
			{
				UICustomScenarioTableElement uICustomScenarioTableElement = scenarioButtons[i];
				UICustomScenarioTableElement.PoolObject(uICustomScenarioTableElement);
				EventDelegate.Remove(uICustomScenarioTableElement.button.onClick, OnScenarioElementSelect);
				scenarioButtons.RemoveAt(i);
				i--;
				continue;
			}
			UICustomScenarioTableElement uICustomScenarioTableElement2;
			if (i >= scenarioButtons.Count)
			{
				uICustomScenarioTableElement2 = UICustomScenarioTableElement.CreateObject(customScenarioObjectPrefab);
				uICustomScenarioTableElement2.name = "CustomScenario_" + i;
				uICustomScenarioTableElement2.transform.parent = customScenarioTable.transform;
				uICustomScenarioTableElement2.transform.localPosition = Vector3.zero;
				uICustomScenarioTableElement2.transform.localScale = Vector3.one;
				scenarioButtons.Add(uICustomScenarioTableElement2);
			}
			else
			{
				uICustomScenarioTableElement2 = scenarioButtons[i];
			}
			EventDelegate.Set(uICustomScenarioTableElement2.button.onClick, OnScenarioElementSelect);
			int rating = -1;
			uICustomScenarioTableElement2.PopulateWithData(Convert.ToUInt64(scenarios[i].id), scenarios[i].scenTitle, rating, isSubscribed: true, isFeatured: false, showLocal, scenarios[i].fileName, scenarios[i]);
			uICustomScenarioTableElement2.StopAllCoroutines();
		}
		customScenarioTable.repositionNow = true;
		customScenarioTable.Reposition();
	}

	private void OnScenarioElementSelect()
	{
		selectedScenarioElement = UIButton.current.GetComponent<UICustomScenarioTableElement>();
		if (selectedScenarioElement.metadata != null)
		{
			if (selectedTableCellPublishID != (ulong)selectedScenarioElement.metadata.Id)
			{
				selectedScenarioInformation = null;
				selectedTableCellPublishID = (ulong)selectedScenarioElement.metadata.Id;
				CustomScenarioMetadata metadata = selectedScenarioElement.metadata;
				selectedScenarioDetails = scenarioDetailViews[1].GetComponent<UIScenarioDetails>();
				selectedScenarioDetails.isSubscribed = ndemicFavouriteIds.Contains(metadata.Id);
				selectedScenarioDetails.publishID = (ulong)metadata.Id;
				Texture2D texture2D = new Texture2D(1, 1);
				texture2D.LoadImage(CustomScenarioCache.GetIcon(metadata.IconUrl));
				scenarioDetailViews[0].SetActive(value: false);
				scenarioDetailViews[1].SetActive(value: true);
				selectedScenarioDetails.SetState(refreshing: false);
				selectedScenarioDetails.SetScenarioDetails(metadata.Title, metadata.Description, string.Empty, metadata.DateUpdated.ToShortDateString(), texture2D, isLocal: false, isNdemic: true, metadata.Tags);
				selectedScenarioDetails.SetAuthorName(metadata.Author);
				SetSubscribePlayButtonState(isSubscribing: false, selectedScenarioDetails.isSubscribed);
			}
		}
		else
		{
			if (selectedTableCellPublishID == selectedScenarioElement.publishedFileID && selectedScenarioInformation == selectedScenarioElement.scenarioInformation)
			{
				return;
			}
			selectedScenarioInformation = selectedScenarioElement.scenarioInformation;
			selectedTableCellPublishID = selectedScenarioElement.publishedFileID;
			scenarioDetailViews[0].SetActive(value: false);
			scenarioDetailViews[1].SetActive(value: true);
			selectedScenarioDetails = scenarioDetailViews[1].GetComponent<UIScenarioDetails>();
			selectedScenarioDetails.publishID = selectedTableCellPublishID;
			if (selectedScenarioElement.IsLocal())
			{
				selectedScenarioDetails.SetState(refreshing: false);
				settingsToggle.gameObject.SetActive(value: false);
				localUGCHandler.GetLocalImageFromFile(selectedScenarioElement.GetFilename(), selectedScenarioElement.scenarioInformation.scenIcon, OnScenarioIconLoadedLocal);
				SetSubscribePlayButtonState();
				return;
			}
			selectedScenarioDetails.SetState();
			selectedScenarioDetails.SetSubscribed(selectedScenarioElement.isSubscribed);
			selectedScenarioDetails.SetAuthorName(string.Empty);
			settingsToggle.gameObject.SetActive(!steamUGCHandler.GetCachedUGCFileIsMine(selectedTableCellPublishID));
			int vote = 0;
			if (cachedVotes.ContainsKey(selectedTableCellPublishID))
			{
				vote = cachedVotes[selectedTableCellPublishID];
			}
			previewDownloadID = selectedTableCellPublishID;
			scenarioDownloadProgressContainer.SetActive(value: true);
			selectedScenarioDetails.SetVote(vote);
			steamUGCHandler.GetUGCUserPublishedItemVoteType(selectedTableCellPublishID, OnFileVoteDetailsDownloaded);
			steamUGCHandler.DownloadPreviewFile(selectedTableCellPublishID, 0u, OnScenarioPreviewDownloadComplete);
			steamUGCHandler.GetCachedUGCFileAuthorName(selectedTableCellPublishID, OnPersonaDetailsDownloaded);
		}
	}

	private void OnPersonaDetailsDownloaded(string authorName, ulong forPublishFileID)
	{
		if (selectedScenarioDetails != null && selectedScenarioDetails.publishID == forPublishFileID)
		{
			selectedScenarioDetails.SetAuthorName(authorName);
		}
	}

	private void OnFileVoteDetailsDownloaded(int vote, ulong forPublishFileID)
	{
		if (selectedScenarioDetails != null && selectedScenarioDetails.publishID == forPublishFileID)
		{
			cachedVotes[forPublishFileID] = vote;
			selectedScenarioDetails.SetVote(vote);
		}
	}

	private void OnScenarioIconLoadedLocal(string imageName, Texture image)
	{
		if (selectedScenarioDetails != null && selectedScenarioInformation != null)
		{
			selectedScenarioDetails.SetScenarioDetails(selectedScenarioInformation.scenTitle, selectedScenarioInformation.scenDescription, selectedScenarioInformation.scenVersion, selectedScenarioInformation.scenCreatedDate, image, isLocal: true, isNdemic: false);
			selectedScenarioDetails.SetAuthorName(selectedScenarioInformation.scenAuthorName);
		}
	}

	private void OnScenarioPreviewDownloadComplete(byte[] downloadedData, ulong forPublishFileID)
	{
		if (selectedScenarioDetails != null && selectedTableCellPublishID == forPublishFileID)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.LoadImage(downloadedData);
			previewDownloadID = 0uL;
			scenarioDownloadProgressContainer.SetActive(value: false);
			selectedScenarioDetails.SetScenarioDetails(steamUGCHandler.GetCachedUGCFileTitle(selectedTableCellPublishID), steamUGCHandler.GetCachedUGCFileDescription(selectedTableCellPublishID), string.Empty, string.Empty, texture2D, isLocal: false, isNdemic: false, steamUGCHandler.GetCachedUGCTags(selectedTableCellPublishID));
			selectedScenarioDetails.SetState(refreshing: false);
			SetSubscribePlayButtonState(isSubscribing: false, selectedScenarioDetails.isSubscribed);
		}
		else
		{
			UnityEngine.Debug.LogError("Invalid scenario details therefore not populating details");
		}
	}

	private IEnumerator ResetScrollbar()
	{
		yield return new WaitForEndOfFrame();
		scenarioListScrollBar.value = 0f;
	}

	private void SetRefreshPanelState(bool isLoading, bool resultsFound)
	{
		if (resultsFound)
		{
			refreshPanelRoot.SetActive(value: false);
			noResultsFoundObject.SetActive(value: false);
			refreshingObject.SetActive(value: false);
			featuredNoResults.SetActive(value: false);
			scenarioListScrollBar.value = 0f;
			StartCoroutine(ResetScrollbar());
			return;
		}
		if (isLoading)
		{
			refreshPanelRoot.SetActive(value: true);
			refreshingObject.SetActive(value: true);
			noResultsFoundObject.SetActive(value: false);
			featuredNoResults.SetActive(value: false);
			return;
		}
		if (showFeatured)
		{
			refreshPanelRoot.SetActive(value: false);
			noResultsFoundObject.SetActive(value: false);
			featuredNoResults.SetActive(value: true);
		}
		else
		{
			refreshPanelRoot.SetActive(value: true);
			featuredNoResults.SetActive(value: false);
			noResultsFoundObject.SetActive(value: true);
		}
		refreshingObject.SetActive(value: false);
	}

	private void TabLeft(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START && !CUIManager.instance.redConfirmOverlay.gameObject.activeInHierarchy)
		{
			if (featuredTabToggle.value)
			{
				featuredTabToggle.value = false;
				localfilesTabToggle.value = true;
			}
			else if (allTabToggle.value)
			{
				allTabToggle.value = false;
				featuredTabToggle.value = true;
			}
			else if (newFilesTabToggle.value)
			{
				newFilesTabToggle.value = false;
				allTabToggle.value = true;
			}
			else if (subscribedTabToggle.value)
			{
				subscribedTabToggle.value = false;
				newFilesTabToggle.value = true;
			}
			else if (localfilesTabToggle.value)
			{
				localfilesTabToggle.value = false;
				subscribedTabToggle.value = true;
			}
			OnTabClick();
		}
	}

	private void TabRight(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START && !CUIManager.instance.redConfirmOverlay.gameObject.activeInHierarchy)
		{
			if (featuredTabToggle.value)
			{
				featuredTabToggle.value = false;
				allTabToggle.value = true;
			}
			else if (allTabToggle.value)
			{
				allTabToggle.value = false;
				newFilesTabToggle.value = true;
			}
			else if (newFilesTabToggle.value)
			{
				newFilesTabToggle.value = false;
				subscribedTabToggle.value = true;
			}
			else if (subscribedTabToggle.value)
			{
				subscribedTabToggle.value = false;
				localfilesTabToggle.value = true;
			}
			else if (localfilesTabToggle.value)
			{
				localfilesTabToggle.value = false;
				OnUseEditorTabButtonClick();
			}
			OnTabClick();
		}
	}

	private void SetTabToggleState(bool featuredTab, bool allTab, bool newTab, bool subscribedTab, bool localFilesTab)
	{
		featuredTabToggle.value = featuredTab;
		allTabToggle.value = allTab;
		subscribedTabToggle.value = subscribedTab;
		localfilesTabToggle.value = localFilesTab;
		newFilesTabToggle.value = newTab;
		showFeatured = featuredTabToggle.value;
		showAll = allTabToggle.value;
		showNew = newFilesTabToggle.value;
		showSubscribed = subscribedTabToggle.value;
		showLocal = localfilesTabToggle.value;
		if (localFilesTab)
		{
			bool flag = true;
			localScenarioHeader.SetActive(flag);
			onlineScenarioHeader.SetActive(!flag);
		}
		else
		{
			bool flag2 = false;
			localScenarioHeader.SetActive(flag2);
			onlineScenarioHeader.SetActive(!flag2);
		}
		if (allTab)
		{
			searchInputField.transform.parent.gameObject.SetActive(value: true);
		}
		else
		{
			searchInputField.transform.parent.gameObject.SetActive(value: false);
			searchInputField.value = string.Empty;
			currentSearch = string.Empty;
		}
		categoryDropdown.gameObject.SetActive(allTab || newTab);
		languageTagDropdown.gameObject.SetActive(allTab || newTab);
		if (languageTagDropdown.gameObject.activeSelf && !categoryDropdown.gameObject.activeSelf)
		{
			languageTagDropdown.gameObject.transform.parent = dropDownSlot1Transform;
		}
		else if (languageTagDropdown.gameObject.activeSelf && categoryDropdown.gameObject.activeSelf)
		{
			categoryDropdown.gameObject.transform.parent = dropDownSlot1Transform;
			languageTagDropdown.gameObject.transform.parent = dropDownSlot2Transform;
		}
		else
		{
			categoryDropdown.gameObject.transform.parent = dropDownSlot1Transform;
			languageTagDropdown.gameObject.transform.parent = dropDownSlot2Transform;
		}
		categoryDropdown.transform.localPosition = Vector3.zero;
		languageTagDropdown.transform.localPosition = Vector3.zero;
		tabTable.Reposition();
		tabTable.repositionNow = true;
	}

	public void OnUnsubscribeButtonClick()
	{
		if (!(selectedScenarioElement != null))
		{
			return;
		}
		if (selectedScenarioElement.metadata != null)
		{
			UnsubscribeNdemic(selectedScenarioElement);
			return;
		}
		steamUGCHandler.UnsubscribeUGC(selectedScenarioElement.publishedFileID, delegate(ulong withPublishedFileID)
		{
			UnityEngine.Debug.Log("Unsubscribed: " + withPublishedFileID);
			SetSubscribePlayButtonState(isSubscribing: false, isSubscribed: false);
			selectedScenarioElement.SetSubscribed(state: false);
		});
	}

	public void OnReportScenarioButtonClick()
	{
		string url = "http://steamcommunity.com/sharedfiles/filedetails/?id=" + selectedScenarioElement.publishedFileID + "&searchtext=";
		CConfirmOverlay cConfirmOverlay = ((!(CGameManager.game != null)) ? CUIManager.instance.redConfirmOverlay : CUIManager.instance.standardConfirmOverlay);
		CConfirmOverlay.PressDelegate pressDelegate = ((!SteamUtils.IsOverlayEnabled()) ? ((CConfirmOverlay.PressDelegate)delegate
		{
			Application.OpenURL(url);
		}) : ((CConfirmOverlay.PressDelegate)delegate
		{
			SteamFriends.ActivateGameOverlayToWebPage(url);
		}));
		CConfirmOverlay.PressDelegate pressB = pressDelegate;
		cConfirmOverlay.ShowLocalised("FE_Open_Custom_Report_Website_Title", "FE_Open_Custom_Report_Website_Text", "No", "Yes", null, pressB);
		settingsListPanel.SetActive(value: false);
	}

	public void OnMoreInformationButtonClick()
	{
		UnityEngine.Debug.Log("More information button click");
	}

	public void OnShowMoreFromAuthorButtonClick()
	{
		UnityEngine.Debug.Log("Show more from author button click");
		isLoading = true;
		bool resultsFound = false;
		SetRefreshPanelState(isLoading, resultsFound);
		steamUGCHandler.QueryFilteredUGCContent(EUserUGCList.k_EUserUGCList_Published, EUserUGCListSortOrder.k_EUserUGCListSortOrder_TitleAsc, string.Empty, null, currentPage, steamUGCHandler.GetCachedUGCFileOwnerSteamID(selectedTableCellPublishID));
	}

	public void OnRateUp()
	{
		if (selectedScenarioElement != null && selectedScenarioElement.metadata == null)
		{
			cachedVotes[selectedScenarioElement.publishedFileID] = 1;
			steamUGCHandler.SetItemVote(selectedScenarioElement.publishedFileID, 1, null);
		}
	}

	public void OnRateDown()
	{
		if (selectedScenarioElement != null && selectedScenarioElement.metadata == null)
		{
			cachedVotes[selectedScenarioElement.publishedFileID] = -1;
			steamUGCHandler.SetItemVote(selectedScenarioElement.publishedFileID, -1, null);
		}
	}

	public void OnSubscribePlayButtonClick()
	{
		if (!(selectedScenarioElement != null))
		{
			return;
		}
		if (selectedScenarioElement.IsLocal())
		{
			Scenario scenario = localUGCHandler.LocalCreateScenario(selectedScenarioElement.GetFilename());
			scenario.scenarioInformation.id = selectedScenarioElement.GetFilename();
			CGameManager.CreateGame(scenario);
			return;
		}
		if (selectedScenarioElement.isSubscribed)
		{
			if (selectedScenarioElement.metadata != null)
			{
				StartCoroutine(CustomScenarioCache.Load(selectedScenarioElement.metadata.Id, delegate(Scenario scen)
				{
					scen.scenarioInformation.id = selectedScenarioElement.publishedFileID.ToString();
					UnityEngine.Debug.Log("scen subscribed = " + scen);
					CUIManager.instance.HideOverlay("Scenario_Loading_Overlay", -1f);
					CGameManager.CreateGame(scen);
				}));
			}
			else
			{
				CGameManager.LoadScenarioRemote(steamUGCHandler, selectedScenarioElement.publishedFileID, delegate(Scenario scen)
				{
					scen.scenarioInformation.id = selectedScenarioElement.publishedFileID.ToString();
					UnityEngine.Debug.Log("scen subscribed = " + scen);
					CUIManager.instance.HideOverlay("Scenario_Loading_Overlay", -1f);
					CGameManager.CreateGame(scen);
				});
			}
			return;
		}
		bool isSubscribing = true;
		bool isSubscribed = true;
		if (selectedScenarioElement.metadata != null)
		{
			StartCoroutine(CoSubscribeNdemic(selectedScenarioElement));
			return;
		}
		UICustomScenarioTableElement subscribingTableElement = selectedScenarioElement;
		steamUGCHandler.SubscribeUGC(selectedScenarioElement.publishedFileID, delegate(ulong withPublishedFileID)
		{
			if (selectedScenarioElement != null && selectedScenarioElement.publishedFileID == withPublishedFileID)
			{
				isSubscribing = false;
				isSubscribed = true;
				SetSubscribePlayButtonState(isSubscribing, isSubscribed);
				subscribingTableElement.SetSubscribed(isSubscribed);
			}
		});
	}

	public void SetSubscribePlayButtonState(bool isSubscribing = false, bool isSubscribed = true)
	{
		if (isSubscribing)
		{
			subscribePlayButtonLabel.text = CLocalisationManager.GetText("FE_Subscribing");
		}
		else if (isSubscribed)
		{
			subscribePlayButtonLabel.text = CLocalisationManager.GetText("FE_Play");
		}
		else
		{
			subscribePlayButtonLabel.text = CLocalisationManager.GetText("FE_Subscribe");
		}
	}

	public void OnSearchInputFieldValueChange()
	{
		currentSearch = searchInputField.value;
		if (currentSearch != CLocalisationManager.GetText("FE_Search") && !string.IsNullOrEmpty(currentSearch))
		{
			currentPage = 1u;
			UpdateSearchResults();
		}
		else
		{
			currentSearch = string.Empty;
			currentPage = 1u;
			UpdateSearchResults();
		}
	}

	public void OnClearSearch()
	{
		searchInputField.value = string.Empty;
		OnSearchInputFieldValueChange();
	}

	public void OnUseEditorTabButtonClick()
	{
		CConfirmOverlay.PressDelegate pressA = delegate
		{
			Analytics.Event("Scenario Creator Launch Cancel");
		};
		CConfirmOverlay.PressDelegate pressB = delegate
		{
			try
			{
				Analytics.Event("Scenario Creator Main Game Launch");
				string empty2 = string.Empty;
				empty2 = "PlagueIncSC.exe";
				Proc proc = ProcessChecker.CheckIfProcessIsRunning(empty2.Substring(0, 11));
				if (proc == null)
				{
					Process process = new Process();
					process.StartInfo.FileName = empty2;
					process.StartInfo.ErrorDialog = false;
					process.StartInfo.Arguments = string.Empty;
					process.Start();
				}
				else
				{
					Process processById = Process.GetProcessById(proc.pid);
					processById.StartInfo.FileName = empty2;
					processById.StartInfo.ErrorDialog = false;
					processById.StartInfo.Arguments = string.Empty;
					processById.CloseMainWindow();
					processById.Start();
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.Log(ex.Message);
			}
		};
		string empty = string.Empty;
		empty = "UI_Scenario_Creator_Info_Text_Windows";
		CUIManager.instance.redConfirmOverlay.ShowLocalised("UI_Scenario_Creator_Info_Title", empty, "MP_Cancel", "UI_Launch", pressA, pressB);
	}

	private IEnumerator DownloadFeaturedItems()
	{
		WWW www = new WWW("http://s-cdn.ndemiccreations.com/plague/steam_featured_scenarios.txt");
		yield return www;
		if (www.isDone && string.IsNullOrEmpty(www.error))
		{
			featuredIDs.Clear();
			List<string> featuredIDStrings = www.text.Split('\n').ToList();
			foreach (string featuredIDString in featuredIDStrings)
			{
				try
				{
					ulong featuredID = ulong.Parse(featuredIDString);
					featuredIDs.Add(featuredID);
				}
				catch (FormatException exception)
				{
					UnityEngine.Debug.Log(string.Concat(exception, " for string: ", featuredIDString));
				}
			}
		}
		WWW wwwNdemic = CustomScenarioClient.MakeQueryRequest(CustomScenarioBrowserMode.Featured, 0, 1);
		yield return wwwNdemic;
		if (!wwwNdemic.isDone || !string.IsNullOrEmpty(wwwNdemic.error))
		{
			yield break;
		}
		ndemicFeaturedIDs.Clear();
		JSONNode Json = JSON.Parse(wwwNdemic.text);
		JSONArray MetadataJson = Json["scenarioMetaDataArray"].AsArray;
		if (!(MetadataJson != null))
		{
			yield break;
		}
		for (int i = 0; i < MetadataJson.Count; i++)
		{
			CustomScenarioMetadata meta = CustomScenarioMetadata.FromJson(MetadataJson[i]);
			ulong id = (ulong)meta.Id;
			if (featuredIDs.Contains(id))
			{
				UnityEngine.Debug.Log("Duplicate Custom Scenario found: " + id);
				continue;
			}
			ndemicFeaturedIDs.Add(id);
			UnityEngine.Debug.Log("Downloaded Ndemic Server featured ID : " + id);
		}
	}

	private IEnumerator RefreshLocalScenarioData()
	{
		while (true)
		{
			if (localUGCHandler != null)
			{
				localUGCHandler.CacheLocalScenarioData();
				useEditorTabButton.transform.parent.gameObject.SetActive(value: true);
				localfilesTabToggle.gameObject.SetActive(value: true);
				tabTable.repositionNow = true;
			}
			yield return new WaitForSeconds(3f);
		}
	}

	private IEnumerator CoIssueQuery(bool selectLast)
	{
		WWW Request = null;
		if (showSubscribed)
		{
			UnityEngine.Debug.Log("SHOW SUBSCRIBED: " + ndemicFavouriteIds.Count);
			Request = ((ndemicFavouriteIds.Count != 0) ? CustomScenarioClient.MakeFixedListRequest((int)currentPage, ndemicPageSize, ndemicFavouriteIds) : null);
		}
		else if (!showLocal)
		{
			CustomScenarioBrowserMode mode = CustomScenarioBrowserMode.All;
			if (showFeatured)
			{
				mode = CustomScenarioBrowserMode.Featured;
			}
			if (showNew)
			{
				mode = CustomScenarioBrowserMode.New;
			}
			string category = null;
			if (!currentCategory.Equals("All Categories"))
			{
				category = currentCategory;
			}
			Request = CustomScenarioClient.MakeQueryRequest(mode, (int)currentPage, ndemicPageSize, currentSearch, category);
		}
		yield return Request;
		ndemicMetadata.Clear();
		ndemicMetadataTotal = 0;
		ndemicMetadataPage = 0;
		if (Request == null)
		{
			OnQueryComplete(selectLast, error: false);
			yield break;
		}
		if (!Request.isDone || !string.IsNullOrEmpty(Request.error))
		{
			OnQueryComplete(selectLast, error: true);
			yield break;
		}
		JSONNode Json = JSON.Parse(Request.text);
		JSONArray MetadataJson = Json["scenarioMetaDataArray"].AsArray;
		if (MetadataJson != null)
		{
			for (int i = 0; i < MetadataJson.Count; i++)
			{
				ndemicMetadata.Add(CustomScenarioMetadata.FromJson(MetadataJson[i]));
			}
		}
		ndemicMetadataTotal = Json["totalResults"].AsInt;
		OnQueryComplete(selectLast, error: false);
	}

	private IEnumerator CoSubscribeNdemic(UICustomScenarioTableElement button)
	{
		UICustomScenarioTableElement button2 = default(UICustomScenarioTableElement);
		yield return CustomScenarioCache.Load(button.metadata.Id, delegate(Scenario scen)
		{
			if (scen != null)
			{
				UnityEngine.Debug.Log("Ndmeic subscribe " + button2.metadata.Id);
				ndemicFavouriteIds.Add(button2.metadata.Id);
				UnityEngine.Debug.Log("NDEMIC IDS: " + ndemicFavouriteIds.Count);
				SetSubscribePlayButtonState();
				button2.SetSubscribed(state: true);
			}
			else
			{
				UnityEngine.Debug.Log("Ndmeic subscribe ERROR");
				SetSubscribePlayButtonState(isSubscribing: false, isSubscribed: false);
			}
		});
	}

	private void UnsubscribeNdemic(UICustomScenarioTableElement button)
	{
		ndemicFavouriteIds.Remove(button.metadata.Id);
		CustomScenarioCache.Delete(button.metadata.Id);
		SetSubscribePlayButtonState(isSubscribing: false, isSubscribed: false);
		button.SetSubscribed(state: false);
	}

	private void OnQueryComplete(bool selectLast, bool error)
	{
		for (int i = 0; i < ndemicMetadata.Count || currentScenarioLength < scenarioButtons.Count; i++)
		{
			if (i >= ndemicMetadata.Count)
			{
				UICustomScenarioTableElement uICustomScenarioTableElement = scenarioButtons[currentScenarioLength];
				UICustomScenarioTableElement.PoolObject(uICustomScenarioTableElement);
				EventDelegate.Remove(uICustomScenarioTableElement.button.onClick, OnScenarioElementSelect);
				scenarioButtons.RemoveAt(currentScenarioLength);
				i--;
				continue;
			}
			if (recentIds.Contains((ulong)ndemicMetadata[i].Id))
			{
				UnityEngine.Debug.LogFormat("Duplicate Found in ndemic! - {0}  {1}", ndemicMetadata[i].Title, ndemicMetadata[i].Id);
				continue;
			}
			recentIds.Add((ulong)ndemicMetadata[i].Id);
			UICustomScenarioTableElement uICustomScenarioTableElement2;
			if (currentScenarioLength >= scenarioButtons.Count)
			{
				uICustomScenarioTableElement2 = UICustomScenarioTableElement.CreateObject(customScenarioObjectPrefab);
				uICustomScenarioTableElement2.name = "Friend_" + i;
				uICustomScenarioTableElement2.transform.parent = customScenarioTable.transform;
				uICustomScenarioTableElement2.transform.localPosition = Vector3.zero;
				uICustomScenarioTableElement2.transform.localScale = Vector3.one;
				scenarioButtons.Add(uICustomScenarioTableElement2);
			}
			else
			{
				uICustomScenarioTableElement2 = scenarioButtons[currentScenarioLength];
			}
			EventDelegate.Set(uICustomScenarioTableElement2.button.onClick, OnScenarioElementSelect);
			CustomScenarioMetadata customScenarioMetadata = ndemicMetadata[i];
			uICustomScenarioTableElement2.PopulateWithData(customScenarioMetadata);
			uICustomScenarioTableElement2.SetSubscribed(ndemicFavouriteIds.Contains(customScenarioMetadata.Id));
			StartCoroutine(DownloadIcon(customScenarioMetadata, uICustomScenarioTableElement2, i));
			currentScenarioLength++;
			ndemicMetadataPage++;
		}
		if (!isLoading)
		{
			customScenarioTable.Reposition();
		}
	}

	private IEnumerator DownloadIcon(CustomScenarioMetadata Metadata, UICustomScenarioTableElement TableElement, int delay)
	{
		Texture2D Texture = null;
		byte[] CachedData = CustomScenarioCache.GetIcon(Metadata.IconUrl);
		if (CachedData == null)
		{
			yield return new WaitForSeconds((float)delay * 0.2f);
			WWW Request = new WWW(Metadata.IconUrl);
			yield return Request;
			if (Request.isDone && string.IsNullOrEmpty(Request.error))
			{
				Texture = Request.textureNonReadable;
				CustomScenarioCache.CacheIcon(Request.bytes, Metadata.IconUrl);
			}
		}
		else
		{
			Texture = new Texture2D(1, 1);
			Texture.LoadImage(CachedData);
		}
		if (Texture != null && TableElement != null && TableElement.metadata != null && TableElement.metadata.Id == Metadata.Id && TableElement.gameObject.activeSelf)
		{
			TableElement.ShowThumbnail(Texture);
			if (TableElement == selectedScenarioElement)
			{
				selectedScenarioDetails.SetScenarioDetails(ndemicSelectedMetadata, Texture);
			}
		}
	}
}
