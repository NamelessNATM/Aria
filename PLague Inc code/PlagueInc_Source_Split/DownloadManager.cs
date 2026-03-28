// Extracted from Monolith
		private class DownloadManager : MonoBehaviour
		{
			private static DownloadManager _instance;

			private static DownloadManager instance
			{
				get
				{
					if (_instance == null)
					{
						GameObject gameObject = new GameObject("Download Manager");
						_instance = gameObject.AddComponent<DownloadManager>();
					}
					return _instance;
				}
			}

			public static void GetBytes(string url, Action<byte[]> callBack)
			{
				if (string.IsNullOrEmpty(url))
				{
					UnityEngine.Debug.LogError("url is null");
				}
				else
				{
					instance.StartCoroutine(instance.GetBytesCo(url, callBack));
				}
			}

			public IEnumerator GetBytesCo(string url, Action<byte[]> callBack)
			{
				WWW www = new WWW(url);
				yield return www;
				callBack?.Invoke(www.bytes);
			}
		}

		public delegate void OnUGCSteamDetailsQueryCompleted(ulong[] publishedFileIDs, string[] titles, string[] descriptions, uint[] voteUps, uint[] voteDowns, float[] scores, bool[] subscriptionStatuses, uint totalResults);

		public delegate void OnUGCMetaDataQueryCompleted(ulong[] publishedFileIDs, string[] metaData, uint totalResults);

		public delegate void OnUGCPreviewFileDownloadComplete(byte[] downloadedData, ulong forPublishFileID);

		public delegate void OnUGCItemDownloadComplete(string folderPath, ulong forPublishFileID, bool isLegacy);

		public delegate void OnUGCItemUpdatedResult(ulong forPublishFileID, bool success);

		public delegate void OnPersonaDetailsDownloaded(string authorName, ulong forPublishFileID);

		public delegate void OnUGCItemVoteTypeDownloaded(int vote, ulong forPublishFileID);

		public delegate void OnUGCItemVoteAndScoreDetailsDownloaded(ulong publishID, int voteUps, int voteDowns, int reports, float score);

		public delegate void OnItemVoteComplete(ulong forPublishFileID);

		public delegate void OnUGCSubscribeComplete(ulong forPublishFileID);

		public delegate void OnUGCUnsubscribeComplete(ulong forPublishFileID);

		public delegate void OnUGCWorkshopLegalAgreement(bool userNeedsToAcceptWorkshopLegalAgreement);

		public delegate void OnUGCQueryError(string queryError);

		public OnUGCItemVoteTypeDownloaded onUGCItemVoteTypeDownloaded;

		public OnItemVoteComplete onItemVoteComplete;

		public OnUGCSubscribeComplete onUGCSubscribeComplete;

		public OnUGCUnsubscribeComplete onUGCUnsubscribeComplete;

		public OnUGCSteamDetailsQueryCompleted onUGCSteamDetailsQueryCompleted;

		public OnUGCMetaDataQueryCompleted onUGCMetaDataQueryCompleted;

		public OnUGCWorkshopLegalAgreement onUGCWorshopLegalAgreement;

		public OnUGCItemUpdatedResult onUGCDeleteItem;

		public OnUGCQueryError onUGCQueryError;

		private FileParams currentFileParams;

		private UGCFileUpdateDescriptor currentFileUpdateDescriptor;

		private Callback<PersonaStateChange_t> personaStateChangeCallback;

		private CallResult<SteamUGCQueryCompleted_t> ugcQueryCompletedCallResult;

		private CallResult<RemoteStorageSubscribePublishedFileResult_t> ugcSubscribeCompletedCallResult;

		private CallResult<RemoteStorageUnsubscribePublishedFileResult_t> ugcUnsubscribeCompletedCallResult;

		private CallResult<CreateItemResult_t> ugcItemCreatedCallResult;

		private CallResult<SubmitItemUpdateResult_t> ugcItemUpdatedCallResult;

		private CallResult<GetUserItemVoteResult_t> ugcUserVoteDownloadCallResult;

		private CallResult<SetUserItemVoteResult_t> ugcItemVoteUpdateCallResult;

		private Callback<RemoteStoragePublishedFileDeleted_t> ugcItemDeletedCallback;

		private CallResult<RemoteStorageDeletePublishedFileResult_t> ugcItemDeletedCallResult;

		private IList<SteamUGCDetails_t> ugcSteamDetails;

		private IList<UGCMetaData> ugcMetaDatas;

		private IList<UGCPreviewItem> ugcPreviewItems;

		private IList<UGCItemDownloadDescriptor> ugcItemDownloadDescriptors;

		private IList<UGCPersonaDownloadDescriptor> ugcPersonaDownloadDescriptors;

		private DateTime epoch;

		private string localCacheDirectory;

		public string[] CachedUGCFileDescriptions
		{
			get
			{
				if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
				{
					return ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_rgchDescription).ToArray();
				}
				return null;
			}
		}

		public string[] CachedUGCFileTitles
		{
			get
			{
				if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
				{
					return ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_rgchTitle).ToArray();
				}
				return null;
			}
		}

		public void Initialise(string localCacheDirectory)
		{
			ugcSteamDetails = new List<SteamUGCDetails_t>();
			ugcMetaDatas = new List<UGCMetaData>();
			ugcPreviewItems = new List<UGCPreviewItem>();
			ugcItemDownloadDescriptors = new List<UGCItemDownloadDescriptor>();
			ugcPersonaDownloadDescriptors = new List<UGCPersonaDownloadDescriptor>();
			epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			this.localCacheDirectory = localCacheDirectory;
		}

		public bool IsItemLegacy(ulong publishID)
		{
			return (SteamUGC.GetItemState(new PublishedFileId_t(publishID)) & 2) != 0;
		}

		public bool IsItemDownloading(ulong publishID)
		{
			return (SteamUGC.GetItemState(new PublishedFileId_t(publishID)) & 0x10) != 0;
		}

		public bool IsItemDownloadPending(ulong publishID)
		{
			return (SteamUGC.GetItemState(new PublishedFileId_t(publishID)) & 0x20) != 0;
		}

		public bool IsItemSubscribed(ulong publishID)
		{
			return (SteamUGC.GetItemState(new PublishedFileId_t(publishID)) & 1) != 0;
		}

		public bool IsItemInstalled(ulong publishID)
		{
			return (SteamUGC.GetItemState(new PublishedFileId_t(publishID)) & 4) != 0;
		}

		public bool DoesItemNeedUpdate(ulong publishID)
		{
			return (SteamUGC.GetItemState(new PublishedFileId_t(publishID)) & 8) != 0;
		}

		public EItemState GetItemState(ulong publishID)
		{
			return (EItemState)SteamUGC.GetItemState(new PublishedFileId_t(publishID));
		}

		public string GetSteamDirectoryPath(ulong publishFileId)
		{
			uint cchFolderSize = 2048u;
			if (SteamUGC.GetItemInstallInfo(new PublishedFileId_t(publishFileId), out var _, out var pchFolder, cchFolderSize, out var _))
			{
				return pchFolder;
			}
			return string.Empty;
		}

		public void QuerySelectedUGCContent(ulong forUGCPublishID)
		{
			QuerySelectedUGCContent(new List<ulong> { forUGCPublishID });
		}

		public void QuerySelectedUGCContent(IList<ulong> forUGCPublishIDs)
		{
			UGCQueryHandle_t handle = SteamUGC.CreateQueryUGCDetailsRequest(forUGCPublishIDs.Select((ulong x) => new PublishedFileId_t(x)).ToArray(), (uint)forUGCPublishIDs.Count);
			SteamUGC.SetReturnMetadata(handle, bReturnMetadata: true);
			SteamUGC.SetReturnLongDescription(handle, bReturnLongDescription: true);
			if (ugcQueryCompletedCallResult != null && ugcQueryCompletedCallResult.IsActive())
			{
				ugcQueryCompletedCallResult.Cancel();
				UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
			}
			ugcQueryCompletedCallResult = CallResult<SteamUGCQueryCompleted_t>.Create(SteamUGCQueryCompleted);
			SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(handle);
			ugcQueryCompletedCallResult.Set(hAPICall);
		}

		public void QueryFilteredUGCContent(EUserUGCList listType, EUserUGCListSortOrder sortOrder, string searchText = "", IList<string> tagTexts = null, uint pageNumber = 1, [Optional] AccountID_t accountID)
		{
			if (accountID == default(AccountID_t))
			{
				accountID = SteamUser.GetSteamID().GetAccountID();
			}
			AppId_t appID = SteamUtils.GetAppID();
			UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUserUGCRequest(accountID, listType, EUGCMatchingUGCType.k_EUGCMatchingUGCType_UsableInGame, sortOrder, appID, appID, pageNumber);
			if (!string.IsNullOrEmpty(searchText))
			{
				SteamUGC.SetSearchText(uGCQueryHandle_t, searchText);
			}
			SteamUGC.SetReturnMetadata(uGCQueryHandle_t, bReturnMetadata: true);
			SteamUGC.SetReturnLongDescription(uGCQueryHandle_t, bReturnLongDescription: true);
			if (tagTexts != null && tagTexts.Count > 0)
			{
				foreach (string tagText in tagTexts)
				{
					SteamUGC.AddRequiredTag(uGCQueryHandle_t, tagText);
				}
			}
			UnityEngine.Debug.Log(string.Concat("Querying for filtered UGC Content : AccountID :", accountID.m_AccountID, " ListType :", listType, " SortOrder :", sortOrder, " SearchText :", searchText, " Page Number :", pageNumber));
			DoQueryInternal(uGCQueryHandle_t);
		}

		public void QueryAllUGCContent(EUGCQuery sortAndFilterType, string searchText = "", IList<string> tagTexts = null, bool matchAnyTags = true, uint pageNumber = 1, uint rankedByTrendDays = 0)
		{
			AppId_t appID = SteamUtils.GetAppID();
			UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryAllUGCRequest(sortAndFilterType, EUGCMatchingUGCType.k_EUGCMatchingUGCType_UsableInGame, appID, appID, pageNumber);
			if (rankedByTrendDays != 0)
			{
				SteamUGC.SetRankedByTrendDays(uGCQueryHandle_t, rankedByTrendDays);
			}
			if (!string.IsNullOrEmpty(searchText))
			{
				SteamUGC.SetSearchText(uGCQueryHandle_t, searchText);
			}
			SteamUGC.SetMatchAnyTag(uGCQueryHandle_t, matchAnyTags);
			SteamUGC.SetReturnMetadata(uGCQueryHandle_t, bReturnMetadata: true);
			SteamUGC.SetReturnLongDescription(uGCQueryHandle_t, bReturnLongDescription: true);
			if (tagTexts != null && tagTexts.Count > 0)
			{
				foreach (string tagText in tagTexts)
				{
					SteamUGC.AddRequiredTag(uGCQueryHandle_t, tagText);
				}
			}
			UnityEngine.Debug.Log(string.Concat("Querying for All UGC Content : QueryType :", sortAndFilterType, " SearchText :", searchText, " Page Number :", pageNumber));
			DoQueryInternal(uGCQueryHandle_t);
		}

		public void QueryItemMetaData(ulong forPublishID, OnUGCMetaDataQueryCompleted onMetaDataCallBack = null)
		{
			QueryItemMetaData(new List<ulong> { forPublishID }, onMetaDataCallBack);
		}

		public void QueryItemMetaData(IList<ulong> forPublishIDs, OnUGCMetaDataQueryCompleted onMetaDataCallBack = null)
		{
			PublishedFileId_t[] array = new PublishedFileId_t[forPublishIDs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				ref PublishedFileId_t reference = ref array[i];
				reference = new PublishedFileId_t(forPublishIDs[i]);
			}
			UGCQueryHandle_t uGCQueryHandle_t = SteamUGC.CreateQueryUGCDetailsRequest(array, (uint)array.Length);
			SteamUGC.SetReturnMetadata(uGCQueryHandle_t, bReturnMetadata: true);
			if (onMetaDataCallBack != null)
			{
				onUGCMetaDataQueryCompleted = onMetaDataCallBack;
			}
			DoQueryInternal(uGCQueryHandle_t);
		}

		private void DoQueryInternal(UGCQueryHandle_t queryHandle)
		{
			if (ugcQueryCompletedCallResult != null && ugcQueryCompletedCallResult.IsActive())
			{
				ugcQueryCompletedCallResult.Cancel();
				UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
			}
			ugcQueryCompletedCallResult = CallResult<SteamUGCQueryCompleted_t>.Create(SteamUGCQueryCompleted);
			SteamAPICall_t hAPICall = SteamUGC.SendQueryUGCRequest(queryHandle);
			ugcQueryCompletedCallResult.Set(hAPICall);
		}

		public bool DownloadPreviewFile(ulong forPublishID, uint priority, OnUGCPreviewFileDownloadComplete onDownloadCompleteCallback)
		{
			//Discarded unreachable code: IL_00d1, IL_00e8
			if (ugcPreviewItems != null && ugcPreviewItems.Count < 1)
			{
				UnityEngine.Debug.Log("Unable to download preview image as no cached previe items detected");
				return false;
			}
			try
			{
				UGCPreviewItem ugcPreviewItem = ugcPreviewItems.Single((UGCPreviewItem x) => x.publishFileID == forPublishID);
				byte[] localCachedFile = GetLocalCachedFile(forPublishID, ugcPreviewItem.lastModified, isPreview: true);
				if (localCachedFile != null)
				{
					onDownloadCompleteCallback(localCachedFile, forPublishID);
					return true;
				}
				if (ugcPreviewItem != null && onDownloadCompleteCallback != null)
				{
					DownloadManager.GetBytes(ugcPreviewItem.previewURL, delegate(byte[] data)
					{
						if (data.Length > 0)
						{
							CacheLocalFile(ugcPreviewItem.publishFileID, data, ugcPreviewItem.lastModified, isPreview: true);
							onDownloadCompleteCallback(data, ugcPreviewItem.publishFileID);
						}
					});
				}
				return true;
			}
			catch
			{
				UnityEngine.Debug.Log("Could not find ugcSteamDetail to obtain download handle");
				return false;
			}
		}

		public bool DownloadFile(ulong forPublishID, uint priority, OnUGCItemDownloadComplete onDownloadCompleteCallback)
		{
			//Discarded unreachable code: IL_01bb, IL_01d3
			if (ugcSteamDetails != null && ugcSteamDetails.Count < 1)
			{
				UnityEngine.Debug.Log("Unable to download file as no cached steam details detected");
				return false;
			}
			try
			{
				SteamUGCDetails_t steamUGCDetails_t = ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID);
				UGCHandle_t hFile = steamUGCDetails_t.m_hFile;
				UGCItemDownloadDescriptor uGCItemDownloadDescriptor = ugcItemDownloadDescriptors.SingleOrDefault((UGCItemDownloadDescriptor x) => x.publishFileID == forPublishID);
				if (uGCItemDownloadDescriptor != null)
				{
					if (uGCItemDownloadDescriptor.ugcItemDownloadCompletedCallback != null)
					{
						uGCItemDownloadDescriptor.ugcItemDownloadCompletedCallback.Unregister();
						UnityEngine.Debug.Log("Steam query already in process for " + uGCItemDownloadDescriptor.publishFileID + ", cancelling before new download query");
					}
					ugcItemDownloadDescriptors.Remove(uGCItemDownloadDescriptor);
				}
				if (SteamUGC.DownloadItem(new PublishedFileId_t(forPublishID), bHighPriority: false))
				{
					Callback<DownloadItemResult_t> ugcItemDownloadCompletedCallback = Callback<DownloadItemResult_t>.Create(SteamUGCDownloadCompleted);
					UGCItemDownloadDescriptor uGCItemDownloadDescriptor2 = new UGCItemDownloadDescriptor();
					uGCItemDownloadDescriptor2.ugcHandle = hFile;
					uGCItemDownloadDescriptor2.publishFileID = forPublishID;
					uGCItemDownloadDescriptor2.onDownloadCompleteCallback = onDownloadCompleteCallback;
					uGCItemDownloadDescriptor2.lastModified = steamUGCDetails_t.m_rtimeUpdated;
					uGCItemDownloadDescriptor2.ugcItemDownloadCompletedCallback = ugcItemDownloadCompletedCallback;
					ugcItemDownloadDescriptors.Add(uGCItemDownloadDescriptor2);
					UnityEngine.Debug.Log("Downloading UGC item for publish ID:" + forPublishID + " with priority:" + priority);
					return true;
				}
				uint cchFolderSize = 2048u;
				if (SteamUGC.GetItemInstallInfo(new PublishedFileId_t(forPublishID), out var _, out var pchFolder, cchFolderSize, out var _))
				{
					onDownloadCompleteCallback(pchFolder, forPublishID, IsItemLegacy(forPublishID));
					return true;
				}
				return false;
			}
			catch
			{
				UnityEngine.Debug.Log("Could not find ugcSteamDetail to obtain download handle");
				return false;
			}
		}

		public void CreateItem(FileParams itemCreationParams, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			AppId_t appID = SteamUtils.GetAppID();
			SteamAPICall_t hAPICall = SteamUGC.CreateItem(appID, EWorkshopFileType.k_EWorkshopFileTypeFirst);
			if (ugcItemCreatedCallResult != null && ugcItemCreatedCallResult.IsActive())
			{
				ugcItemCreatedCallResult.Cancel();
				UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
			}
			currentFileParams = new FileParams();
			if (itemCreationParams != null)
			{
				currentFileParams.folderPath = itemCreationParams.folderPath;
				currentFileParams.previewPath = itemCreationParams.previewPath;
				currentFileParams.title = itemCreationParams.title;
				currentFileParams.description = itemCreationParams.description;
				currentFileParams.visibility = itemCreationParams.visibility;
				currentFileParams.tags = itemCreationParams.tags;
				currentFileParams.metaData = itemCreationParams.metaData;
			}
			currentFileParams.onUploadCompleteCallback = onUploadCompleteCallback;
			ugcItemCreatedCallResult = CallResult<CreateItemResult_t>.Create(SteamUGCItemCreated);
			ugcItemCreatedCallResult.Set(hAPICall);
		}

		private void SteamUGCItemCreated(CreateItemResult_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				UpdateItem(result.m_nPublishedFileId.m_PublishedFileId, currentFileParams, "Initial upload", currentFileParams.onUploadCompleteCallback);
			}
			currentFileParams = null;
		}

		public void UpdateItem(ulong forPublishID, FileParams itemUpdateParams, string updateNotes, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			AppId_t appID = SteamUtils.GetAppID();
			UGCUpdateHandle_t uGCUpdateHandle_t = SteamUGC.StartItemUpdate(appID, new PublishedFileId_t(forPublishID));
			if (ugcItemUpdatedCallResult != null && ugcItemUpdatedCallResult.IsActive())
			{
				ugcItemUpdatedCallResult.Cancel();
				UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
			}
			if (!string.IsNullOrEmpty(itemUpdateParams.folderPath) && !itemUpdateParams.folderPath.EndsWith("/"))
			{
				itemUpdateParams.folderPath += "/";
			}
			if ((string.IsNullOrEmpty(itemUpdateParams.folderPath) || SteamUGC.SetItemContent(uGCUpdateHandle_t, itemUpdateParams.folderPath)) && (string.IsNullOrEmpty(itemUpdateParams.previewPath) || SteamUGC.SetItemPreview(uGCUpdateHandle_t, itemUpdateParams.previewPath)) && (string.IsNullOrEmpty(itemUpdateParams.title) || SteamUGC.SetItemTitle(uGCUpdateHandle_t, itemUpdateParams.title)) && (string.IsNullOrEmpty(itemUpdateParams.description) || SteamUGC.SetItemDescription(uGCUpdateHandle_t, itemUpdateParams.description)) && (itemUpdateParams.visibility == PublishedFileVisibility.None || SteamUGC.SetItemVisibility(uGCUpdateHandle_t, (ERemoteStoragePublishedFileVisibility)itemUpdateParams.visibility)) && (itemUpdateParams.tags == null || SteamUGC.SetItemTags(uGCUpdateHandle_t, itemUpdateParams.tags)) && (string.IsNullOrEmpty(itemUpdateParams.metaData) || SteamUGC.SetItemMetadata(uGCUpdateHandle_t, itemUpdateParams.metaData)))
			{
				currentFileUpdateDescriptor = new UGCFileUpdateDescriptor();
				currentFileUpdateDescriptor.ugcHandle = uGCUpdateHandle_t;
				currentFileUpdateDescriptor.publishFileID = forPublishID;
				currentFileUpdateDescriptor.onUploadCompleteCallback = onUploadCompleteCallback;
				if (!string.IsNullOrEmpty(itemUpdateParams.folderPath))
				{
					UnityEngine.Debug.Log("folderPath: " + itemUpdateParams.folderPath);
				}
				if (!string.IsNullOrEmpty(itemUpdateParams.previewPath))
				{
					UnityEngine.Debug.Log("previewPath: " + itemUpdateParams.previewPath);
				}
				if (!string.IsNullOrEmpty(updateNotes))
				{
					UnityEngine.Debug.Log("updateNotes: " + updateNotes);
				}
				ugcItemUpdatedCallResult = CallResult<SubmitItemUpdateResult_t>.Create(SteamUGCItemUpdated);
				SteamAPICall_t hAPICall = SteamUGC.SubmitItemUpdate(uGCUpdateHandle_t, updateNotes);
				ugcItemUpdatedCallResult.Set(hAPICall);
			}
		}

		public void UpdateItemContents(ulong forPublishID, string folderPath, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			string updateNotes = "Updated file";
			FileParams fileParams = new FileParams();
			fileParams.folderPath = folderPath;
			UpdateItem(forPublishID, fileParams, updateNotes, onUploadCompleteCallback);
		}

		public void UpdateItemPreview(ulong forPublishID, string previewPath, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			string updateNotes = "Updated preview icon";
			FileParams fileParams = new FileParams();
			fileParams.previewPath = previewPath;
			UpdateItem(forPublishID, fileParams, updateNotes, onUploadCompleteCallback);
		}

		public void UpdateItemTitle(ulong forPublishID, string title, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			string updateNotes = "Updated title";
			FileParams fileParams = new FileParams();
			fileParams.title = title;
			UpdateItem(forPublishID, fileParams, updateNotes, onUploadCompleteCallback);
		}

		public void UpdateItemDescription(ulong forPublishID, string description, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			string updateNotes = "Updated description";
			FileParams fileParams = new FileParams();
			fileParams.description = description;
			UpdateItem(forPublishID, fileParams, updateNotes, onUploadCompleteCallback);
		}

		public void UpdateItemVisibility(ulong forPublishID, PublishedFileVisibility visibility, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			string updateNotes = "Visibility set to " + visibility;
			FileParams fileParams = new FileParams();
			fileParams.visibility = visibility;
			UpdateItem(forPublishID, fileParams, updateNotes, onUploadCompleteCallback);
		}

		public void UpdateItemMetaData(ulong forPublishID, string metaData, OnUGCItemUpdatedResult onUploadCompleteCallback)
		{
			string updateNotes = "Updated meta data";
			FileParams fileParams = new FileParams();
			fileParams.metaData = metaData;
			UpdateItem(forPublishID, fileParams, updateNotes, onUploadCompleteCallback);
		}

		public void DeleteItem(ulong forPublishID, OnUGCItemUpdatedResult onDeleteItemCallback)
		{
			UnsubscribeUGC(forPublishID, delegate
			{
				UpdateItemVisibility(forPublishID, PublishedFileVisibility.Private, delegate
				{
					onUGCDeleteItem = onDeleteItemCallback;
					ugcItemDeletedCallback = Callback<RemoteStoragePublishedFileDeleted_t>.Create(OnDeleteItemCallback);
					ugcItemDeletedCallResult = CallResult<RemoteStorageDeletePublishedFileResult_t>.Create(OnDeleteItemResult);
					ugcItemDeletedCallResult.Set(SteamRemoteStorage.DeletePublishedFile(new PublishedFileId_t(forPublishID)));
				});
			});
		}

		public void CancelDownloads()
		{
			foreach (UGCItemDownloadDescriptor ugcItemDownloadDescriptor in ugcItemDownloadDescriptors)
			{
				if (ugcItemDownloadDescriptor.ugcItemDownloadCompletedCallback != null)
				{
					ugcItemDownloadDescriptor.ugcItemDownloadCompletedCallback.Unregister();
				}
			}
			ugcItemDownloadDescriptors.Clear();
		}

		public float? ItemDownloadProgress(ulong withPublishID)
		{
			EItemState itemState = (EItemState)SteamUGC.GetItemState(new PublishedFileId_t(withPublishID));
			ulong punBytesDownloaded = 0uL;
			ulong punBytesTotal = 0uL;
			if (SteamUGC.GetItemDownloadInfo(new PublishedFileId_t(withPublishID), out punBytesDownloaded, out punBytesTotal) && punBytesTotal != 0)
			{
				UnityEngine.Debug.Log(string.Concat(itemState, "  download: ", punBytesDownloaded, " total:", punBytesTotal));
				return (float)punBytesDownloaded / (float)punBytesTotal;
			}
			return null;
		}

		public float? ItemUpdateProgress()
		{
			ulong punBytesProcessed = 0uL;
			ulong punBytesTotal = 0uL;
			if (currentFileUpdateDescriptor != null)
			{
				EItemUpdateStatus itemUpdateProgress = SteamUGC.GetItemUpdateProgress(currentFileUpdateDescriptor.ugcHandle, out punBytesProcessed, out punBytesTotal);
				return (punBytesTotal == 0) ? 0f : ((float)punBytesProcessed / (float)punBytesTotal);
			}
			return null;
		}

		public void SubscribeUGC(ulong forPublishID, OnUGCSubscribeComplete onSubscribeCompleteCallback)
		{
			onUGCSubscribeComplete = onSubscribeCompleteCallback;
			if (ugcSubscribeCompletedCallResult != null && ugcSubscribeCompletedCallResult.IsActive())
			{
				ugcSubscribeCompletedCallResult.Cancel();
				UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
			}
			ugcSubscribeCompletedCallResult = CallResult<RemoteStorageSubscribePublishedFileResult_t>.Create(SteamUGCSubscribeCompleted);
			SteamAPICall_t hAPICall = SteamUGC.SubscribeItem(new PublishedFileId_t(forPublishID));
			ugcSubscribeCompletedCallResult.Set(hAPICall);
		}

		public void UnsubscribeUGC(ulong forPublishID, OnUGCUnsubscribeComplete onUnsubscribeCompleteCallback)
		{
			onUGCUnsubscribeComplete = onUnsubscribeCompleteCallback;
			if (ugcUnsubscribeCompletedCallResult != null && ugcUnsubscribeCompletedCallResult.IsActive())
			{
				ugcUnsubscribeCompletedCallResult.Cancel();
				UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
			}
			ugcUnsubscribeCompletedCallResult = CallResult<RemoteStorageUnsubscribePublishedFileResult_t>.Create(SteamUGCUnsubscribeCompleted);
			SteamAPICall_t hAPICall = SteamUGC.UnsubscribeItem(new PublishedFileId_t(forPublishID));
			ugcUnsubscribeCompletedCallResult.Set(hAPICall);
		}

		public void SetItemVote(ulong forPublishID, int vote, OnItemVoteComplete onFileVoteCompleteCallback)
		{
			if (vote != 0)
			{
				onItemVoteComplete = onFileVoteCompleteCallback;
				ugcItemVoteUpdateCallResult = CallResult<SetUserItemVoteResult_t>.Create(SteamUGCFileVoteCompleted);
				SteamAPICall_t hAPICall = SteamUGC.SetUserItemVote(new PublishedFileId_t(forPublishID), vote > 0);
				ugcItemVoteUpdateCallResult.Set(hAPICall);
			}
		}

		public string GetCachedUGCMetaData(ulong forPublishID)
		{
			UGCMetaData uGCMetaData = ugcMetaDatas.FirstOrDefault((UGCMetaData x) => x.publishFileID == forPublishID);
			if (uGCMetaData != null)
			{
				return uGCMetaData.metaData;
			}
			return string.Empty;
		}

		public string GetCachedUGCFileDescription(ulong forPublishID)
		{
			//Discarded unreachable code: IL_004e, IL_005f
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_rgchDescription;
				}
				catch
				{
					return string.Empty;
				}
			}
			return string.Empty;
		}

		public IList<string> GetCachedUGCTags(ulong forPublishID)
		{
			//Discarded unreachable code: IL_0065, IL_0072
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return new List<string>(ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_rgchTags.Split(','));
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		public string GetCachedUGCFileTitle(ulong forPublishID)
		{
			//Discarded unreachable code: IL_004e, IL_005f
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_rgchTitle;
				}
				catch
				{
					return string.Empty;
				}
			}
			return string.Empty;
		}

		public AccountID_t GetCachedUGCFileOwnerSteamID(ulong forPublishID)
		{
			//Discarded unreachable code: IL_005c, IL_0072
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return new CSteamID(ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_ulSteamIDOwner).GetAccountID();
				}
				catch
				{
					return default(AccountID_t);
				}
			}
			return default(AccountID_t);
		}

		public ERemoteStoragePublishedFileVisibility GetCachedUGCFileVisibility(ulong forPublishID)
		{
			//Discarded unreachable code: IL_004e, IL_005b
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_eVisibility;
				}
				catch
				{
					return ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate;
				}
			}
			return ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate;
		}

		public string GetCachedUGCFileCreatedDate(ulong forPublishID)
		{
			//Discarded unreachable code: IL_0059, IL_006a
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return UnixTimeToDateTime(ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_rtimeCreated.ToString());
				}
				catch
				{
					return string.Empty;
				}
			}
			return string.Empty;
		}

		public string GetCachedUGCFileUpdatedDate(ulong forPublishID)
		{
			//Discarded unreachable code: IL_0059, IL_006a
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return UnixTimeToDateTime(ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_rtimeUpdated.ToString());
				}
				catch
				{
					return string.Empty;
				}
			}
			return string.Empty;
		}

		private string UnixTimeToDateTime(string text)
		{
			double value = double.Parse(text, CultureInfo.InvariantCulture);
			return epoch.AddSeconds(value).ToString();
		}

		public bool GetCachedUGCFileIsMine(ulong forPublishID)
		{
			//Discarded unreachable code: IL_005d, IL_006a
			if (ugcSteamDetails != null && ugcSteamDetails.Count > 0)
			{
				try
				{
					return ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_ulSteamIDOwner == SteamUser.GetSteamID().m_SteamID;
				}
				catch
				{
					return false;
				}
			}
			return false;
		}

		public void GetUGCUserPublishedItemVoteType(ulong forPublishID, OnUGCItemVoteTypeDownloaded onItemVoteDetailsDownloadedCallback)
		{
			//Discarded unreachable code: IL_0072
			try
			{
				onUGCItemVoteTypeDownloaded = onItemVoteDetailsDownloadedCallback;
				if (ugcUserVoteDownloadCallResult != null && ugcUserVoteDownloadCallResult.IsActive())
				{
					ugcUserVoteDownloadCallResult.Cancel();
					UnityEngine.Debug.Log("Steam query already in process cancelling before new query");
				}
				ugcUserVoteDownloadCallResult = CallResult<GetUserItemVoteResult_t>.Create(SteamUGCGetUserVoteTypeDownloaded);
				SteamAPICall_t userItemVote = SteamUGC.GetUserItemVote(new PublishedFileId_t(forPublishID));
				ugcUserVoteDownloadCallResult.Set(userItemVote);
			}
			catch
			{
			}
		}

		public void GetUGCPublishedItemVoteAndScoreDetails(ulong forPublishID, OnUGCItemVoteAndScoreDetailsDownloaded onUGCFileVoteAndScoreDetailsDownloadedCallback)
		{
			//Discarded unreachable code: IL_0058
			try
			{
				OnUGCSteamDetailsQueryCompleted cacheOnUGCSteamDetailsQueryCompleted = onUGCSteamDetailsQueryCompleted;
				onUGCSteamDetailsQueryCompleted = delegate(ulong[] publishFileIds, string[] titles, string[] descriptions, uint[] voteUps, uint[] voteDowns, float[] scores, bool[] subscriptionStatuses, uint totalResults)
				{
					if (onUGCFileVoteAndScoreDetailsDownloadedCallback != null)
					{
						onUGCFileVoteAndScoreDetailsDownloadedCallback(publishFileIds[0], (int)voteUps[0], (int)voteDowns[0], 0, scores[0]);
					}
					onUGCSteamDetailsQueryCompleted = cacheOnUGCSteamDetailsQueryCompleted;
				};
				QuerySelectedUGCContent(forPublishID);
			}
			catch
			{
			}
		}

		public void GetCachedUGCFileAuthorName(ulong forPublishID, OnPersonaDetailsDownloaded onPersonaDetailsDownloadedCallback)
		{
			//Discarded unreachable code: IL_00f7
			if (ugcSteamDetails == null || ugcSteamDetails.Count <= 0)
			{
				return;
			}
			try
			{
				CSteamID cSteamID = new CSteamID(ugcSteamDetails.Single((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId == forPublishID).m_ulSteamIDOwner);
				if (personaStateChangeCallback != null)
				{
					personaStateChangeCallback.Unregister();
				}
				personaStateChangeCallback = Callback<PersonaStateChange_t>.Create(SteamPersonaDownloadCompleted);
				personaStateChangeCallback.Register(SteamPersonaDownloadCompleted);
				UGCPersonaDownloadDescriptor uGCPersonaDownloadDescriptor = new UGCPersonaDownloadDescriptor();
				uGCPersonaDownloadDescriptor.onPersonaDetailsDownloaded = onPersonaDetailsDownloadedCallback;
				uGCPersonaDownloadDescriptor.steamUserID = cSteamID;
				uGCPersonaDownloadDescriptor.publishFileID = forPublishID;
				ugcPersonaDownloadDescriptors.Add(uGCPersonaDownloadDescriptor);
				if (!SteamFriends.RequestUserInformation(cSteamID, bRequireNameOnly: true))
				{
					PersonaStateChange_t result = default(PersonaStateChange_t);
					result.m_ulSteamID = cSteamID.m_SteamID;
					SteamPersonaDownloadCompleted(result);
				}
			}
			catch
			{
			}
		}

		private void SteamUGCQueryCompleted(SteamUGCQueryCompleted_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				uint num = result.m_unTotalMatchingResults;
				ugcSteamDetails.Clear();
				ugcMetaDatas.Clear();
				ugcPreviewItems.Clear();
				for (uint num2 = 0u; num2 < result.m_unNumResultsReturned; num2++)
				{
					if (!SteamUGC.GetQueryUGCResult(result.m_handle, num2, out var pDetails))
					{
						continue;
					}
					if (pDetails.m_eResult == EResult.k_EResultOK && !pDetails.m_bBanned)
					{
						ugcSteamDetails.Add(pDetails);
						string pchMetadata = string.Empty;
						if (SteamUGC.GetQueryUGCMetadata(result.m_handle, num2, out pchMetadata, 5000u))
						{
							ugcMetaDatas.Add(new UGCMetaData(pDetails.m_nPublishedFileId.m_PublishedFileId, pchMetadata));
						}
						string pchURL = string.Empty;
						if (SteamUGC.GetQueryUGCPreviewURL(result.m_handle, num2, out pchURL, 1024u))
						{
							ugcPreviewItems.Add(new UGCPreviewItem(pDetails.m_nPublishedFileId.m_PublishedFileId, pchURL, pDetails.m_rtimeUpdated));
						}
					}
					else
					{
						num--;
					}
				}
				UnityEngine.Debug.Log("Querying complete. Metadata downloaded for " + result.m_unNumResultsReturned + " out of " + result.m_unTotalMatchingResults);
				ulong[] array = ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_nPublishedFileId.m_PublishedFileId).ToArray();
				string[] titles = ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_rgchTitle).ToArray();
				string[] descriptions = ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_rgchDescription).ToArray();
				uint[] voteUps = ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_unVotesUp).ToArray();
				uint[] voteDowns = ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_unVotesDown).ToArray();
				float[] scores = ugcSteamDetails.Select((SteamUGCDetails_t x) => x.m_flScore).ToArray();
				string[] metaData = ugcMetaDatas.Select((UGCMetaData x) => x.metaData).ToArray();
				uint numSubscribedItems = SteamUGC.GetNumSubscribedItems();
				PublishedFileId_t[] array2 = new PublishedFileId_t[numSubscribedItems];
				SteamUGC.GetSubscribedItems(array2, numSubscribedItems);
				bool[] array3 = new bool[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					if (array2.Contains((PublishedFileId_t)array[i]))
					{
						array3[i] = true;
					}
				}
				if (onUGCSteamDetailsQueryCompleted != null)
				{
					onUGCSteamDetailsQueryCompleted(array, titles, descriptions, voteUps, voteDowns, scores, array3, num);
				}
				if (onUGCMetaDataQueryCompleted != null)
				{
					onUGCMetaDataQueryCompleted(array, metaData, num);
				}
				onUGCMetaDataQueryCompleted = null;
				SteamUGC.ReleaseQueryUGCRequest(result.m_handle);
			}
			else if (onUGCQueryError != null)
			{
				onUGCQueryError(result.m_eResult.ToString());
			}
		}

		private void SteamUGCDownloadCompleted(DownloadItemResult_t result)
		{
			//Discarded unreachable code: IL_0198
			UnityEngine.Debug.Log(result.m_eResult.ToString());
			if (result.m_eResult == EResult.k_EResultOK)
			{
				try
				{
					UGCItemDownloadDescriptor uGCItemDownloadDescriptor = ugcItemDownloadDescriptors.FirstOrDefault((UGCItemDownloadDescriptor x) => x.publishFileID == result.m_nPublishedFileId.m_PublishedFileId);
					if (uGCItemDownloadDescriptor == null)
					{
						UnityEngine.Debug.Log("empty download descriptor for UGC file ID: " + result.m_nPublishedFileId);
						throw new ArgumentNullException();
					}
					uint cchFolderSize = 2048u;
					if (SteamUGC.GetItemInstallInfo(result.m_nPublishedFileId, out var _, out var pchFolder, cchFolderSize, out var _))
					{
						if (uGCItemDownloadDescriptor.onDownloadCompleteCallback != null)
						{
							UnityEngine.Debug.Log(string.Concat(GetItemState(result.m_nPublishedFileId.m_PublishedFileId), " ", pchFolder));
							uGCItemDownloadDescriptor.onDownloadCompleteCallback(pchFolder, result.m_nPublishedFileId.m_PublishedFileId, IsItemLegacy(result.m_nPublishedFileId.m_PublishedFileId));
						}
						else
						{
							UnityEngine.Debug.Log("Null callback when downloading file ID: " + result.m_nPublishedFileId);
						}
					}
					else
					{
						UnityEngine.Debug.Log("Could not get item install info for UGC file ID: " + result.m_nPublishedFileId);
					}
					uGCItemDownloadDescriptor.ugcItemDownloadCompletedCallback.Unregister();
					ugcItemDownloadDescriptors.Remove(uGCItemDownloadDescriptor);
					return;
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.Log("Could not process downloaded ugc file" + ex.Message);
					return;
				}
			}
			if (onUGCQueryError != null)
			{
				UnityEngine.Debug.LogError(string.Concat("UGC query error for UGC id: ", result.m_nPublishedFileId, " result: ", result.m_eResult));
				onUGCQueryError(result.m_eResult.ToString());
			}
			else
			{
				UnityEngine.Debug.LogError(string.Concat("Could not process downloaded ugc file ID: ", result.m_nPublishedFileId, " result: ", result.m_eResult));
			}
		}

		private void SteamUGCItemUpdated(SubmitItemUpdateResult_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				if (onUGCWorshopLegalAgreement != null)
				{
					onUGCWorshopLegalAgreement(result.m_bUserNeedsToAcceptWorkshopLegalAgreement);
				}
				if (currentFileUpdateDescriptor.onUploadCompleteCallback != null)
				{
					currentFileUpdateDescriptor.onUploadCompleteCallback(currentFileUpdateDescriptor.publishFileID, success: true);
				}
				UnityEngine.Debug.Log("Item submitted OK");
			}
			else
			{
				if (currentFileUpdateDescriptor.onUploadCompleteCallback != null)
				{
					currentFileUpdateDescriptor.onUploadCompleteCallback(currentFileUpdateDescriptor.publishFileID, success: false);
				}
				UnityEngine.Debug.LogError(result.m_eResult.ToString());
			}
			currentFileUpdateDescriptor = null;
		}

		private void OnDeleteItemCallback(RemoteStoragePublishedFileDeleted_t pCallback)
		{
			UnityEngine.Debug.Log(string.Concat("[", 1323, " - RemoteStoragePublishedFileDeleted] - ", pCallback.m_nPublishedFileId, " -- ", pCallback.m_nAppID));
		}

		private void OnDeleteItemResult(RemoteStorageDeletePublishedFileResult_t result, bool ioFailure)
		{
			if (!ioFailure)
			{
				if (onUGCDeleteItem != null)
				{
					onUGCDeleteItem(result.m_nPublishedFileId.m_PublishedFileId, !ioFailure);
				}
			}
			else if (onUGCQueryError != null)
			{
				onUGCQueryError(result.m_eResult.ToString());
			}
		}

		private void SteamPersonaDownloadCompleted(PersonaStateChange_t result)
		{
			UGCPersonaDownloadDescriptor uGCPersonaDownloadDescriptor = ugcPersonaDownloadDescriptors.SingleOrDefault((UGCPersonaDownloadDescriptor x) => x.steamUserID.m_SteamID == result.m_ulSteamID);
			if (uGCPersonaDownloadDescriptor != null)
			{
				string friendPersonaName = SteamFriends.GetFriendPersonaName(new CSteamID(result.m_ulSteamID));
				if (uGCPersonaDownloadDescriptor.onPersonaDetailsDownloaded != null)
				{
					uGCPersonaDownloadDescriptor.onPersonaDetailsDownloaded(friendPersonaName, uGCPersonaDownloadDescriptor.publishFileID);
				}
			}
			ugcPersonaDownloadDescriptors.Remove(uGCPersonaDownloadDescriptor);
		}

		private void SteamUGCSubscribeCompleted(RemoteStorageSubscribePublishedFileResult_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				if (onUGCSubscribeComplete != null)
				{
					onUGCSubscribeComplete(result.m_nPublishedFileId.m_PublishedFileId);
					onUGCSubscribeComplete = null;
				}
			}
			else if (onUGCQueryError != null)
			{
				onUGCQueryError(result.m_eResult.ToString());
			}
		}

		private void SteamUGCUnsubscribeCompleted(RemoteStorageUnsubscribePublishedFileResult_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				if (onUGCUnsubscribeComplete != null)
				{
					onUGCUnsubscribeComplete(result.m_nPublishedFileId.m_PublishedFileId);
					onUGCUnsubscribeComplete = null;
				}
			}
			else if (onUGCQueryError != null)
			{
				onUGCQueryError(result.m_eResult.ToString());
			}
		}

		private void SteamUGCFileVoteCompleted(SetUserItemVoteResult_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				if (onItemVoteComplete != null)
				{
					onItemVoteComplete((ulong)result.m_nPublishedFileId);
					onItemVoteComplete = null;
				}
			}
			else if (onUGCQueryError != null)
			{
				onUGCQueryError(result.m_eResult.ToString());
			}
		}

		private void SteamUGCGetUserVoteTypeDownloaded(GetUserItemVoteResult_t result, bool ioFailure)
		{
			if (!ioFailure && result.m_eResult == EResult.k_EResultOK)
			{
				if (onUGCItemVoteTypeDownloaded != null)
				{
					int vote = 0;
					if (result.m_bVotedDown)
					{
						vote = -1;
					}
					else if (result.m_bVotedUp)
					{
						vote = 1;
					}
					onUGCItemVoteTypeDownloaded(vote, result.m_nPublishedFileId.m_PublishedFileId);
					onUGCItemVoteTypeDownloaded = null;
				}
			}
			else if (onUGCQueryError != null)
			{
				onUGCQueryError(result.m_eResult.ToString());
			}
		}

		public string GetLocalCacheDirectory()
		{
			if (!Directory.Exists(localCacheDirectory))
			{
				Directory.CreateDirectory(localCacheDirectory);
			}
			return localCacheDirectory;
		}

		private void CacheLocalFile(ulong publishedFileID, byte[] data, uint updatedTime, bool isPreview)
		{
			string path = Path.Combine(GetLocalCacheDirectory(), publishedFileID + "_" + ((!isPreview) ? "data" : "preview"));
			File.WriteAllBytes(path, data);
			DateTime lastWriteTimeUtc = new DateTime(1970, 1, 1).AddSeconds(updatedTime);
			File.SetLastWriteTimeUtc(path, lastWriteTimeUtc);
		}

		private byte[] GetLocalCachedFile(ulong publishedFileID, uint updatedTime, bool isPreview)
		{
			string path = Path.Combine(GetLocalCacheDirectory(), publishedFileID + "_" + ((!isPreview) ? "data" : "preview"));
			if (File.Exists(path))
			{
				DateTime dateTime = new DateTime(1970, 1, 1).AddSeconds(updatedTime);
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
				if (dateTime > lastWriteTimeUtc)
				{
					return null;
				}
				return File.ReadAllBytes(path);
			}
			return null;
		}

		private void CopyDirectory(string sourcePath, string destinationPath)
		{
			Directory.CreateDirectory(destinationPath);
			string[] directories = Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories);
			foreach (string text in directories)
			{
				Directory.CreateDirectory(text.Replace(sourcePath, destinationPath));
			}
			string[] files = Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories);
			foreach (string text2 in files)
			{
				File.Copy(text2, text2.Replace(sourcePath, destinationPath), overwrite: true);
			}
		}
	}
}
