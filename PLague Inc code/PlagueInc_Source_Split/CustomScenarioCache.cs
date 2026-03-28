// Extracted from Monolith
public static class CustomScenarioCache
{
	private static Dictionary<long, string> _Cache = new Dictionary<long, string>();

	private static Dictionary<int, byte[]> _IconCache = new Dictionary<int, byte[]>();

	public static HashSet<long> GetCachedIDs()
	{
		HashSet<long> hashSet = new HashSet<long>();
		string directory = GetDirectory();
		if (Directory.Exists(directory))
		{
			string[] directories = Directory.GetDirectories(directory);
			for (int i = 0; i < directories.Length; i++)
			{
				long result = 0L;
				string fileName = Path.GetFileName(directories[i]);
				if (long.TryParse(fileName, out result))
				{
					hashSet.Add(result);
				}
			}
		}
		return hashSet;
	}

	public static void Delete(long scenarioId)
	{
		string path = GetPath(scenarioId);
		Directory.Delete(path, recursive: true);
	}

	public static IEnumerator Load(long scenarioId, Action<Scenario> onLoaded)
	{
		string BasePath = GetPath(scenarioId);
		bool IsCached = _Cache.ContainsKey(scenarioId);
		WWW Request2 = ((!IsCached) ? CustomScenarioClient.MakeDownloadRequest(scenarioId) : CustomScenarioClient.MakeUpdateRequest(scenarioId, _Cache[scenarioId]));
		yield return Request2;
		if (Request2.isDone && string.IsNullOrEmpty(Request2.error))
		{
			JSONNode Json = JSON.Parse(Request2.text);
			string DownloadUrl = Json[(!IsCached) ? "downloadUrl" : "updateUrl"];
			if (!string.IsNullOrEmpty(DownloadUrl))
			{
				Request2 = new WWW(DownloadUrl);
				yield return Request2;
				if (Request2.isDone && string.IsNullOrEmpty(Request2.error) && SaveDownloadedScenario(BasePath, Request2.bytes))
				{
					_Cache[scenarioId] = Json["dateUpdated"];
					IsCached = true;
				}
			}
		}
		Scenario Result = null;
		if (IsCached)
		{
			string ScenarioIdStr = scenarioId.ToString();
			Result = Scenario.LoadScenario(ScenarioIdStr, isResources: false, isNdemic: true, BasePath);
			if (Result != null)
			{
				Result.scenarioInformation.id = ScenarioIdStr;
				Result.isOfficial = false;
			}
			while (Result.iconsLoading > 0)
			{
				yield return null;
			}
		}
		onLoaded(Result);
	}

	public static byte[] GetIcon(string url)
	{
		int hashCode = url.GetHashCode();
		if (_IconCache.ContainsKey(hashCode))
		{
			return _IconCache[hashCode];
		}
		return null;
	}

	public static void CacheIcon(byte[] icon, string url)
	{
		_IconCache[url.GetHashCode()] = icon;
	}

	private static bool SaveDownloadedScenario(string BasePath, byte[] zipData)
	{
		bool result = false;
		try
		{
			Directory.CreateDirectory(BasePath);
			foreach (KeyValuePair<string, byte[]> item in ZipUtils.UnzipFiles(zipData))
			{
				result = true;
				File.WriteAllBytes(Path.Combine(BasePath, Path.GetFileName(item.Key)), item.Value);
			}
			return result;
		}
		catch (IOException ex)
		{
			UnityEngine.Debug.LogError("IO error saving custom scenario: " + ex.Message);
			return result;
		}
		catch (SharpZipBaseException ex2)
		{
			UnityEngine.Debug.LogError("Zip error saving custom scenario: " + ex2.Message);
			return result;
		}
		catch (UnauthorizedAccessException ex3)
		{
			UnityEngine.Debug.LogError("Zip error saving custom scenario: " + ex3.Message);
			return result;
		}
		catch (Exception ex4)
		{
			UnityEngine.Debug.LogError("Other exception: " + ex4);
			return result;
		}
	}

	public static string GetDirectory()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		folderPath = Path.Combine(folderPath, "Ndemic Creations");
		folderPath = Path.Combine(folderPath, "Plague Inc. Evolved");
		return Path.Combine(folderPath, "Scenario Cache Mobile");
	}

	public static string GetPath(long scenarioId)
	{
		string directory = GetDirectory();
		directory = Path.Combine(directory, scenarioId.ToString());
		return directory + Path.DirectorySeparatorChar;
	}

	public static string[] GetLocalFiles(string savename, string extension = ".txt")
	{
		savename = Path.GetFileName(savename);
		string[] fileSystemEntries = Directory.GetFileSystemEntries(Path.Combine(GetDirectory(), savename), "*" + extension);
		for (int i = 0; i < fileSystemEntries.Length; i++)
		{
			fileSystemEntries[i] = Path.GetFileName(fileSystemEntries[i]);
		}
		return fileSystemEntries;
	}
}
