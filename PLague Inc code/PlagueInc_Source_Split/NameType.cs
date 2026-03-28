// Extracted from Monolith
	public enum NameType
	{
		None,
		Prefix,
		StartWord,
		Suffix,
		BothWord,
		EndWord
	}

	public static string lastRandomName = string.Empty;

	public static RandomNameGenerator instance;

	private IDictionary<NameType, List<string>> names = new Dictionary<NameType, List<string>>();

	private float[][] wordChances = new float[2][]
	{
		new float[6] { 0f, 0.3f, 0.5f, 0f, 0.2f, 0f },
		new float[6] { 0f, 0f, 0f, 0.3f, 0.2f, 0.5f }
	};

	private void Awake()
	{
		instance = this;
		lastRandomName = string.Empty;
		TextAsset textAsset = EncodedResources.Load("Data/Game/randomnames.txt");
		if (textAsset == null)
		{
			UnityEngine.Debug.LogError("Unable to load random names");
		}
		else
		{
			ParseRandomNames(textAsset.text);
		}
	}

	private void ParseRandomNames(string txt)
	{
		names.Clear();
		txt = txt.Replace("\r\n", "\n");
		txt = txt.Replace("\r", "\n");
		string[] array = txt.Split('\n');
		List<string> list = null;
		foreach (string text in array)
		{
			if (text.StartsWith("#") || text.Length <= 1)
			{
				continue;
			}
			if (!text.StartsWith(" ") && text.Length > 0)
			{
				int num = text.IndexOf(":");
				if (num >= 0)
				{
					string value = text.Substring(0, num);
					try
					{
						NameType key = (NameType)(int)Enum.Parse(typeof(NameType), value, ignoreCase: false);
						list = new List<string>();
						names[key] = list;
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError("Error: " + ex);
					}
				}
			}
			else
			{
				list?.Add(text.Substring(1));
			}
		}
	}

	public string GenerateName()
	{
		NameType[] array = new NameType[2];
		for (int i = 0; i < array.Length; i++)
		{
			float num = 0f;
			for (int j = 0; j < wordChances[i].Length; j++)
			{
				num += wordChances[i][j];
			}
			num = UnityEngine.Random.value * num;
			for (int k = 0; k < wordChances[i].Length; k++)
			{
				if (wordChances[i][k] > 0f)
				{
					num -= wordChances[i][k];
					if (num <= 0f)
					{
						array[i] = (NameType)k;
						break;
					}
				}
			}
		}
		int charLimit = 20;
		List<string> list = names[array[0]].FindAll((string a) => a.Length <= charLimit);
		string first = list[UnityEngine.Random.Range(0, list.Count)];
		charLimit -= first.Length;
		if (array[0] != NameType.Prefix && array[1] != NameType.Suffix)
		{
			charLimit--;
		}
		List<string> list2 = names[array[1]].FindAll((string a) => a.Length <= charLimit && a != first);
		if (list2.Count == 0)
		{
			lastRandomName = first;
			return lastRandomName;
		}
		string text = list2[UnityEngine.Random.Range(0, list2.Count)];
		string text2 = string.Empty;
		if (array[0] != NameType.Prefix && array[1] != NameType.Suffix)
		{
			text2 = " ";
		}
		else
		{
			text = text.Substring(0, 1).ToLowerInvariant() + text.Substring(1);
		}
		lastRandomName = first + text2 + text;
		return lastRandomName;
	}
}
namespace AurochDigital.UGC
{
