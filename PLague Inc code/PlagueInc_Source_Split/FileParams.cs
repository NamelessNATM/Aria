// Extracted from Monolith
		public class FileParams
		{
			public string folderPath;

			public string previewPath;

			public string title;

			public string description;

			public PublishedFileVisibility visibility = PublishedFileVisibility.None;

			public IList<string> tags;

			public string metaData;

			public OnUGCItemUpdatedResult onUploadCompleteCallback;
		}

