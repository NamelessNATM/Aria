// Extracted from Monolith
		private class UGCItemDownloadDescriptor
		{
			public UGCHandle_t ugcHandle;

			public ulong publishFileID;

			public uint lastModified;

			public OnUGCItemDownloadComplete onDownloadCompleteCallback;

			public Callback<DownloadItemResult_t> ugcItemDownloadCompletedCallback;
		}

