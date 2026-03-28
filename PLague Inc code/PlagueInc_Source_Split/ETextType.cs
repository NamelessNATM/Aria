// Extracted from Monolith
	public enum ETextType
	{
		EAllText,
		ETutorialText
	}

	public delegate void LanguageChangeEvent(string language, string code);

	private const string FALLBACK_LANGUAGE = "English";

	private static Dictionary<string, Dictionary<string, string>> promo = new Dictionary<string, Dictionary<string, string>>();

	private static Dictionary<string, Dictionary<string, string>> mpLocalisedTexts = new Dictionary<string, Dictionary<string, string>>();

	private static Dictionary<string, string> mpCurrentLanguage;

	private static Dictionary<string, string> mpLanguageCodes;

	private static Dictionary<string, string> localisatedLanguageNames;

	private static Dictionary<string, Dictionary<string, string>> customLocalisationText = new Dictionary<string, Dictionary<string, string>>();

	private static Dictionary<string, string> customCurrentText = new Dictionary<string, string>();

	private static string customDefaultLanguage = null;

	private static string customLocalisedScenario = null;

	private static Dictionary<string, string> customScenarioLanguage;

	private static bool mbHasInitialised = false;

	public static CultureInfo systemCulture;

	private static string mCurrentLanguage = string.Empty;

	public static string ActiveLanguage
	{
		get
		{
			return mCurrentLanguage;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				mCurrentLanguage = string.Empty;
				mpCurrentLanguage = null;
				return;
			}
			if (!mpLanguageCodes.ContainsKey(value))
			{
				if (localisatedLanguageNames.ContainsValue(value))
				{
					foreach (KeyValuePair<string, string> localisatedLanguageName in localisatedLanguageNames)
					{
						if (localisatedLanguageName.Value == value)
						{
							value = localisatedLanguageName.Key;
						}
					}
				}
				else
				{
					value = mpLanguageCodes.Keys.First();
				}
			}
			if (!mpLocalisedTexts.ContainsKey(value))
			{
				InitialiseLanguage(value);
			}
			if (mpLocalisedTexts.ContainsKey(value))
			{
				mCurrentLanguage = value;
				SetCustomLanguage(mCurrentLanguage);
				mpCurrentLanguage = mpLocalisedTexts[mCurrentLanguage];
				mbHasInitialised = true;
				if (CLocalisationManager.languageChangeEvent != null)
				{
					CLocalisationManager.languageChangeEvent(mCurrentLanguage, GetLanguageCode(mCurrentLanguage));
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Could not find Language: " + value);
				if (mpLocalisedTexts.Count > 0)
				{
					mCurrentLanguage = mpLocalisedTexts.First().Key;
					mpCurrentLanguage = mpLocalisedTexts[mCurrentLanguage];
				}
			}
			if (value != "English" && !mpLocalisedTexts.ContainsKey("English"))
			{
				InitialiseLanguage("English");
			}
		}
	}

	public static string CustomLocalisedScenario => customLocalisedScenario;

	public static event LanguageChangeEvent languageChangeEvent;

	public static void Initialise()
	{
		systemCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		mpLanguageCodes = new Dictionary<string, string>();
		localisatedLanguageNames = new Dictionary<string, string>();
		customScenarioLanguage = new Dictionary<string, string>();
		AddLanguage("English", "English", "en");
		AddLanguage("French", "Français", "fr");
		AddLanguage("German", "Deutsch", "de");
		AddLanguage("Russian", "Русский", "ru");
		AddLanguage("Spanish", "Español", "es");
		AddLanguage("Italian", "Italiano", "it");
		AddLanguage("Portuges", "Português", "pt");
		AddLanguage("Chinese Simplified", "简体中文", "zh-Hans");
		AddLanguage("Chinese Traditional", "繁體中文", "zh-Hant");
		AddLanguage("Japanese", "日本の", "ja");
		AddLanguage("Norwegian", "Norsk", "nb");
		AddLanguage("Polish", "Polski", "pl");
		AddLanguage("Turkish", "Türkçe", "tr");
		AddLanguage("Korean", "한국어", "ko");
		TextAsset textAsset = EncodedResources.Load("Data/Languages/promo.txt");
		if (textAsset == null)
		{
			UnityEngine.Debug.Log("Promo txt error");
			return;
		}
		string text = textAsset.text;
		text = text.Replace("\r\n", "\n");
		text = text.Replace("\r", "\n");
		string[] array = text.Split('\n');
		int num = 0;
		Dictionary<string, string> dictionary = null;
		foreach (string text2 in array)
		{
			if (string.IsNullOrEmpty(text2) || text2[0] == '#')
			{
				continue;
			}
			for (int j = 0; j < text2.Length; j++)
			{
				if (text2[j] != ' ')
				{
					num = j;
					break;
				}
			}
			switch (num)
			{
			case 0:
				num++;
				continue;
			case 1:
			{
				string text3 = text2.Trim().Split(':')[0];
				dictionary = new Dictionary<string, string>();
				promo[text3.ToLower()] = dictionary;
				num++;
				continue;
			}
			}
			string[] array2 = text2.Trim().Split(':');
			if (array2.Length < 2)
			{
				continue;
			}
			if (array2.Length > 2)
			{
				for (int k = 2; k < array2.Length; k++)
				{
					ref string reference = ref array2[1];
					reference = reference + ":" + array2[k];
				}
			}
			if (dictionary != null)
			{
				dictionary[array2[0].ToLower()] = array2[1];
			}
		}
	}

	public static string GetPromoData(string section, string tag, string optional = null)
	{
		tag = tag.ToLower();
		if (!promo.ContainsKey(section))
		{
			return string.Empty;
		}
		if (optional != null)
		{
			optional = optional.ToLower();
			string key = tag + "@" + optional;
			if (promo[section].ContainsKey(key))
			{
				return promo[section][key];
			}
		}
		if (promo[section].ContainsKey(tag))
		{
			return promo[section][tag];
		}
		return promo[section]["default"];
	}

	public static string GetPromoDataForced(string section, string tag, string optional = null)
	{
		tag = tag.ToLower();
		if (!promo.ContainsKey(section))
		{
			return string.Empty;
		}
		if (optional != null)
		{
			optional = optional.ToLower();
			string key = tag + "@" + optional;
			if (promo[section].ContainsKey(key) && IsValidString(promo[section][key]))
			{
				return promo[section][key];
			}
		}
		if (promo[section].ContainsKey(tag) && IsValidString(promo[section][tag]))
		{
			return promo[section][tag];
		}
		return promo[section]["default"];
	}

	public static bool IsValidString(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		return s != "0";
	}

	public static string GetLocalisedText(string localisationTag, Dictionary<string, string> variables = null)
	{
		string text = GetText(localisationTag);
		if (variables == null)
		{
			return text;
		}
		foreach (KeyValuePair<string, string> variable in variables)
		{
			text = text.Replace("%" + variable.Key.ToLower(), variable.Value);
		}
		return text;
	}

	public static string GetParameterisedText(ParameterisedString msg, Disease disease, Country country)
	{
		return GetParameterisedText(msg, new Disease[1] { disease }, (country == null) ? null : new Country[1] { country });
	}

	public static string GetParameterisedText(ParameterisedString msg, Disease[] diseases, Country[] countries)
	{
		string text = ((!msg.useLocalisation) ? msg.text : GetText(msg.text));
		string[] array = new string[msg.parameters.Count];
		for (int i = 0; i < msg.parameters.Count; i++)
		{
			StringParameter stringParameter = msg.parameters[i];
			if (!string.IsNullOrEmpty(stringParameter.literal))
			{
				array[i] = GetText(stringParameter.literal);
			}
			else
			{
				if (string.IsNullOrEmpty(stringParameter.field))
				{
					continue;
				}
				string[] array2 = stringParameter.field.Split('.');
				string empty = string.Empty;
				string empty2 = string.Empty;
				int result;
				if (array2.Length > 2)
				{
					empty = array2[0];
					empty2 = array2[2];
					if (!int.TryParse(array2[1], out result))
					{
						result = 0;
					}
				}
				else
				{
					if (array2.Length <= 1)
					{
						UnityEngine.Debug.LogError("Bad parameterised string param: " + stringParameter.field);
						continue;
					}
					empty = array2[0];
					empty2 = array2[1];
					result = 0;
				}
				if (empty == "country")
				{
					if (countries == null || countries.Length <= result)
					{
						UnityEngine.Debug.LogError(string.Concat("No country found for index: ", result, " countries:", countries, " string: ", msg.text));
						continue;
					}
					switch (empty2)
					{
					case "name":
						array[i] = GetText(countries[result].name);
						break;
					case "dna":
						array[i] = countries[result].startCountryEvoBonus.ToString();
						break;
					case "nukedBy":
						array[i] = countries[result].nukedBy;
						break;
					}
				}
				else
				{
					if (!(empty == "disease"))
					{
						continue;
					}
					if (diseases == null || diseases.Length <= result)
					{
						UnityEngine.Debug.LogError(string.Concat("No diseases found for index: ", result, " countries:", countries, " string: ", msg.text));
						continue;
					}
					switch (empty2)
					{
					case "name":
						array[i] = diseases[result].name;
						break;
					case "preemptiveTech":
						array[i] = GetText(diseases[result].preemptiveName);
						break;
					case "playerName":
						if (CGameManager.IsCoopMPGame)
						{
							array[i] = ((CoopDisease)diseases[result]).playerName;
						}
						break;
					}
				}
			}
		}
		int num = text.IndexOf("%s");
		int num2 = 0;
		while (num >= 0 && num2 < array.Length)
		{
			text = text.Substring(0, num) + "{" + num2 + "}" + text.Substring(num + 2);
			num2++;
			num = text.IndexOf("%s");
		}
		return string.Format(text, array);
	}

	public static string GetText(string tagName, ETextType eTextType = ETextType.EAllText)
	{
		string textInternal = GetTextInternal(tagName, eTextType, string.Empty);
		return AutoReplaceActions(textInternal);
	}

	private static string GetTextInternal(string tagName, ETextType eTextType = ETextType.EAllText, string forceLanguage = "")
	{
		if (string.IsNullOrEmpty(tagName) || !mbHasInitialised)
		{
			return string.Empty;
		}
		string text = tagName;
		tagName = tagName.ToLower();
		if (GetTextFromDictionary(customCurrentText, tagName, out var text2))
		{
			return text2;
		}
		if (GetTextFromDictionary(customScenarioLanguage, tagName, out text2))
		{
			return text2;
		}
		Dictionary<string, string> map = mpCurrentLanguage;
		if (!string.IsNullOrEmpty(forceLanguage))
		{
			if (!mpLocalisedTexts.ContainsKey(forceLanguage))
			{
				return text;
			}
			map = mpLocalisedTexts[forceLanguage];
		}
		if (GetTextFromDictionary(map, tagName, out text2))
		{
			return text2;
		}
		if (forceLanguage != "English")
		{
			return GetTextInternal(text, eTextType, "English");
		}
		return text;
	}

	private static bool GetTextFromDictionary(Dictionary<string, string> map, string tag, out string text)
	{
		if (map == null)
		{
			text = string.Empty;
			return false;
		}
		string key = tag.ToLower();
		string key2 = tag.Trim();
		if (map.ContainsKey(key))
		{
			text = map[key];
		}
		else
		{
			if (!map.ContainsKey(key2))
			{
				text = string.Empty;
				return false;
			}
			text = map[key2];
		}
		if (string.IsNullOrEmpty(text.Trim()))
		{
			text = tag;
		}
		return true;
	}

	private static string AutoReplaceActions(string text)
	{
		if (CActionManager.instance != null && text.Contains("%INPUT_"))
		{
			List<KeyCode> list = CActionManager.instance.ActionMap1KeyCodes();
			for (int i = 0; i < CActionManager.instance.mAction.Count; i++)
			{
				string text2 = CActionManager.instance.mAction[i];
				string textFromKeyCode = GetTextFromKeyCode(list[i]);
				text = text.Replace("%" + text2, textFromKeyCode);
			}
			string newValue = GetTextFromKeyCode(GetMoveKey("INPUT_UP")) + GetTextFromKeyCode(GetMoveKey("INPUT_LEFT")) + GetTextFromKeyCode(GetMoveKey("INPUT_DOWN")) + GetTextFromKeyCode(GetMoveKey("INPUT_RIGHT"));
			text = text.Replace("%INPUT_WASD", newValue);
		}
		return text;
	}

	private static KeyCode GetMoveKey(string action)
	{
		KeyCode keyCode = CActionManager.instance.ActionGetKey(action);
		if (keyCode == KeyCode.LeftArrow || keyCode == KeyCode.RightArrow || keyCode == KeyCode.UpArrow || keyCode == KeyCode.DownArrow)
		{
			KeyCode keyCode2 = CActionManager.instance.ActionGetKey(action, secondary: true);
			if (keyCode2 == KeyCode.None)
			{
				return keyCode;
			}
			return keyCode2;
		}
		return keyCode;
	}

	public static string GetTextFromKeyCode(KeyCode keyCode)
	{
		string text = GetTextInternal("FE_Options_Controls_" + keyCode, ETextType.EAllText, string.Empty);
		if (text.Contains("FE_Options_Controls_".ToLower()))
		{
			char[] array = keyCode.ToString().ToCharArray();
			char c = ' ';
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c2 in array)
			{
				if (((char.IsUpper(c2) && !char.IsUpper(c)) || (char.IsNumber(c2) && !char.IsNumber(c))) && c != ' ')
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(c2);
				c = c2;
			}
			text = stringBuilder.ToString().TrimStart();
		}
		return text;
	}

	public static string GetTextFromLanguage(string languageName, string tagName)
	{
		if (mpLocalisedTexts.ContainsKey(languageName))
		{
			tagName = tagName.ToLower();
			if (mpLocalisedTexts[languageName].ContainsKey(tagName))
			{
				return mpCurrentLanguage[tagName];
			}
		}
		return "Cannot find Localication Text from Tag: " + tagName + "  Language: " + languageName;
	}

	public static string[] GetLanguages()
	{
		return mpLanguageCodes.Keys.ToArray();
	}

	public static void AddLanguage(string languageName, string languageLoc, string filepath)
	{
		mpLanguageCodes[languageName] = filepath;
		localisatedLanguageNames[languageName] = languageLoc;
	}

	public static bool LanguageExists(string languageName)
	{
		return mpLanguageCodes.ContainsKey(languageName);
	}

	public static void InitialiseLanguage(string languageName)
	{
		if (!mpLocalisedTexts.ContainsKey(languageName) && mpLanguageCodes.ContainsKey(languageName))
		{
			mpLocalisedTexts[languageName] = LoadLanguageFile("Data/Languages/" + mpLanguageCodes[languageName]);
		}
	}

	public static string GetLanguageCode(string languageName)
	{
		if (mpLanguageCodes.ContainsKey(languageName))
		{
			return mpLanguageCodes[languageName];
		}
		UnityEngine.Debug.LogError("Unknown language: '" + languageName + "'");
		return "en";
	}

	public static void AddCustomString(string s, bool force = false)
	{
		if (string.IsNullOrEmpty(s))
		{
			return;
		}
		string key = s.ToLower();
		if (force || !mpCurrentLanguage.ContainsKey(key))
		{
			if (CGameManager.game != null && CGameManager.game.CurrentLoadedScenario != null)
			{
				customLocalisedScenario = CGameManager.game.CurrentLoadedScenario.scenarioInformation.id;
			}
			if (!customScenarioLanguage.ContainsKey(key))
			{
				customScenarioLanguage[key] = s;
			}
		}
	}

	public static void AddCustomLanguages(Dictionary<string, string> languageData, string defaultLanguage)
	{
		if (CGameManager.game != null && CGameManager.game.CurrentLoadedScenario != null)
		{
			customLocalisedScenario = CGameManager.game.CurrentLoadedScenario.scenarioInformation.id;
		}
		customDefaultLanguage = defaultLanguage;
		foreach (KeyValuePair<string, string> languageDatum in languageData)
		{
			customLocalisationText[languageDatum.Key] = DesanitisePairs(LanguageDataToPairs(languageDatum.Key, languageDatum.Value));
		}
	}

	public static void SetCustomLanguage(string language)
	{
		if (customLocalisationText.ContainsKey(language))
		{
			customCurrentText = customLocalisationText[language];
		}
		else if (!string.IsNullOrEmpty(customDefaultLanguage) && customLocalisationText.ContainsKey(customDefaultLanguage))
		{
			customCurrentText = customLocalisationText[customDefaultLanguage];
		}
		else
		{
			customCurrentText = new Dictionary<string, string>();
		}
	}

	public static void ClearCustomLocalisation()
	{
		customScenarioLanguage.Clear();
		customLocalisationText.Clear();
		customCurrentText.Clear();
		customDefaultLanguage = null;
		customLocalisedScenario = null;
	}

	private static Dictionary<string, string> LanguageDataToPairs(string filepath, string data, string comparitor = "\r\n", string backup = "\n", string backup2 = "\r")
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int length = data.Length;
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		int num2 = 0;
		bool flag3 = false;
		bool flag4 = false;
		string text = null;
		string text2 = null;
		int num3 = 0;
		bool flag5 = true;
		int num4 = 0;
		int num5 = 0;
		int num6 = 1;
		bool flag6 = false;
		for (num4 = 0; num4 < length; num4++)
		{
			char c = data[num4];
			if (!flag2 && flag)
			{
				if (flag4)
				{
					flag4 = false;
					continue;
				}
				switch (c)
				{
				case '\\':
					flag4 = true;
					break;
				case '"':
					if (flag3)
					{
						text = data.Substring(num, num4 - num).ToLower();
					}
					else if (num4 >= num2)
					{
						num5 = text.Length - 1;
						while (num5 >= 0 && text[num5] == ' ')
						{
							num5--;
						}
						if (num5 < text.Length - 1)
						{
							text = text.Remove(num5 + 1);
						}
						if (!dictionary.ContainsKey(text))
						{
							text2 = data.Substring(num2, num4 - num2).Replace("\\n", "\n");
							num3++;
							dictionary.Add(text, text2);
						}
					}
					flag = false;
					break;
				}
				continue;
			}
			switch (c)
			{
			case '"':
				if (flag5)
				{
					if (flag3 && !flag6)
					{
						flag6 = true;
						UnityEngine.Debug.LogWarning(filepath + " Line: " + num6 + " - incomplete tag: '" + text + "'");
					}
					num = num4 + 1;
					flag5 = false;
					flag3 = true;
				}
				else
				{
					if (!flag3 && !flag6)
					{
						flag6 = true;
						UnityEngine.Debug.LogWarning(filepath + " Line: " + num6 + " - quote outside tag - '" + text + "' : '" + text2 + "'");
					}
					num2 = num4 + 1;
					flag3 = false;
				}
				flag = true;
				break;
			case '\n':
			case '\r':
				num6++;
				flag5 = true;
				flag2 = false;
				flag6 = false;
				flag = false;
				break;
			case '#':
				flag2 = true;
				flag6 = true;
				break;
			default:
				if (!flag6)
				{
					UnityEngine.Debug.LogWarning(filepath + " Line: " + num6 + " - non-whitespace/newlines outside of tag");
				}
				flag6 = true;
				break;
			case ' ':
			case ';':
			case '=':
				break;
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> LoadLanguageFile(string filepath, string comparitor = "\r\n", string backup = "\n", string backup2 = "\r")
	{
		TextAsset textAsset = EncodedResources.Load(filepath);
		if (textAsset == null)
		{
			UnityEngine.Debug.Log("Failed to load: " + filepath);
			return null;
		}
		string text = textAsset.text;
		return LanguageDataToPairs(filepath, text, comparitor, backup, backup2);
	}

	public static int GetLanguageNum()
	{
		return mpLanguageCodes.Count;
	}

	public static int GetLanguageID(string languageName)
	{
		int num = 0;
		foreach (string key in mpLanguageCodes.Keys)
		{
			if (key == languageName)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public static int GetCurrentLanguageID()
	{
		int num = 0;
		foreach (string key in mpLanguageCodes.Keys)
		{
			if (key == ActiveLanguage)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public static string GetLanguageName(int index)
	{
		int num = 0;
		foreach (string key in mpLanguageCodes.Keys)
		{
			if (index == num++)
			{
				return key;
			}
		}
		return "Invalid Language";
	}

	public static string GetLanguageNameLocalised(string languageName)
	{
		if (localisatedLanguageNames.ContainsKey(languageName))
		{
			return localisatedLanguageNames[languageName];
		}
		return string.Empty;
	}

	public static string SteamLanguageConversion(string steamLanguageName)
	{
		return steamLanguageName switch
		{
			"english" => "English", 
			"german" => "German", 
			"french" => "French", 
			"russian" => "Russian", 
			"spanish" => "Spanish", 
			"italian" => "Italian", 
			"portuguese" => "Portuguese", 
			"brazilian" => "Brazilian", 
			"schinese" => "Chinese Simplified", 
			"tchinese" => "Chinese Traditional", 
			"japanese" => "Japanese", 
			"norwegian" => "Norwegian", 
			"polish" => "Polish", 
			"turkish" => "Turkish", 
			_ => string.Empty, 
		};
	}

	public static string GetSteamLanguageTag(string forLanguageName)
	{
		if (localisatedLanguageNames.ContainsKey(forLanguageName))
		{
			return forLanguageName;
		}
		return string.Empty;
	}

	public static string GetTranslator(string steamLanguageName)
	{
		return steamLanguageName switch
		{
			"German" => "Liquid Bacon", 
			"French" => "Swann Wasselin", 
			"Russian" => "Inakrin Gibs", 
			"Spanish" => "Álvaro Ródenas Fernández 'Abetus'", 
			"Italian" => "Claudio Cruciata", 
			"Portuguese" => "Carlos 'Egon Runner' Lancauguês", 
			"Norwegian" => "Andreas E. Reichle", 
			"Brazilian" => "Carlos 'Egon Runner' Lanca", 
			"Chinese" => "Tarne", 
			"Japanese" => "Yusuke 'plus*' Iwamoto", 
			"Polish" => "Mateusz 'Flamerog' Banaś", 
			"Turkish" => "Erokay Yurdaer", 
			_ => string.Empty, 
		};
	}

	public static Dictionary<string, string> SanitisePairs(Dictionary<string, string> pairs)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> pair in pairs)
		{
			dictionary[CUtils.SanitiseString(pair.Key)] = CUtils.SanitiseString(pair.Value);
		}
		return dictionary;
	}

	public static Dictionary<string, string> DesanitisePairs(Dictionary<string, string> pairs)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> pair in pairs)
		{
			dictionary[CUtils.DesanitiseString(pair.Key)] = CUtils.DesanitiseString(pair.Value);
		}
		return dictionary;
	}
}
