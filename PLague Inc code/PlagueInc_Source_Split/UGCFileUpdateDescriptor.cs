// Extracted from Monolith
		private class UGCFileUpdateDescriptor
		{
			public UGCUpdateHandle_t ugcHandle;

			public ulong publishFileID;

			public OnUGCItemUpdatedResult onUploadCompleteCallback;

			public CallResult<EItemUpdateStatus> ugcFileUploadStatusCallResult;
		}

