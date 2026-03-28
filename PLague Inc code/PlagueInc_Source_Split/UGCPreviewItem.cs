// Extracted from Monolith
		private class UGCPreviewItem
		{
			public ulong publishFileID;

			public string previewURL;

			public uint lastModified;

			public UGCPreviewItem(ulong publishFileID, string previewURL, uint lastModified)
			{
				this.publishFileID = publishFileID;
				this.previewURL = previewURL;
				this.lastModified = lastModified;
			}
		}

