// Extracted from Monolith
public class DataImporter
{
	public static List<GovernmentAction> ImportGovernmentActions(string txt, GovernmentAction.EActionDiseaseType type)
	{
		List<GovernmentAction> list = new List<GovernmentAction>();
		IDictionary<string, GovernmentAction> dictionary = new Dictionary<string, GovernmentAction>();
		UnserializeDataHash(dictionary, txt, "government_actions");
		foreach (KeyValuePair<string, GovernmentAction> item in dictionary)
		{
			item.Value.id = item.Key;
			item.Value.type = type;
			list.Add(item.Value);
		}
		return list;
	}

	public static List<DynamicNewsItem> ImportDynamicNews(string txt)
	{
		List<DynamicNewsItem> list = new List<DynamicNewsItem>();
		IDictionary<string, DynamicNewsItem> dictionary = new Dictionary<string, DynamicNewsItem>();
		UnserializeDataHash(dictionary, txt, "news");
		foreach (KeyValuePair<string, DynamicNewsItem> item in dictionary)
		{
			item.Value.id = item.Key;
			list.Add(item.Value);
		}
		return list;
	}

	public static ScenarioInformation GetScenarioInformation(string textData)
	{
		Dictionary<string, ScenarioInformation> dictionary = new Dictionary<string, ScenarioInformation>();
		UnserializeDataHash(dictionary, textData, "scenarios");
		using (Dictionary<string, ScenarioInformation>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, ScenarioInformation> current = enumerator.Current;
				current.Value.id = current.Key;
				return current.Value;
			}
		}
		return null;
	}

	public static ScenarioInformation ImportScenarioInformation(string txt)
	{
		ScenarioInformation scenarioInformation = new ScenarioInformation();
		UnserializeData(scenarioInformation, txt, "Scenario Information");
		return scenarioInformation;
	}

	public static string GetDiseaseFile(Disease.EDiseaseType type)
	{
		return type.ToString().ToLower();
	}

	public static Disease ImportDisease(IGame.GameType type, string txt, bool loading, Scenario scen)
	{
		Disease disease = type switch
		{
			IGame.GameType.VersusMP => new MPDisease(), 
			IGame.GameType.CoopMP => new CoopDisease(), 
			_ => new SPDisease(), 
		};
		UnserializeData(disease, txt, "global");
		ImportDiseaseTech(disease, txt, loading, scen);
		return disease;
	}

	public static void ImportDiseaseTech(Disease d, string txt, bool loading, Scenario scen)
	{
		IDictionary<string, Technology> dictionary = new Dictionary<string, Technology>();
		UnityEngine.Debug.Log("IMPORTING DISEASE TECH");
		UnserializeDataHash(dictionary, txt, "disease_tech");
		IDictionary<int, Technology> dictionary2 = new Dictionary<int, Technology>();
		IDictionary<int, Technology> dictionary3 = new Dictionary<int, Technology>();
		IDictionary<int, Technology> dictionary4 = new Dictionary<int, Technology>();
		Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
		string text = CUtils.LoadData("Game/legacy_sprites");
		string[] array = text.Split(';');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array3 = text2.Split(':');
				if (array3.Length == 2 && !dictionary5.ContainsKey(array3[0]))
				{
					dictionary5[array3[0].Trim()] = array3[1].Trim();
				}
			}
		}
		foreach (KeyValuePair<string, Technology> item in dictionary)
		{
			item.Value.id = item.Key;
			if (dictionary5.ContainsKey(item.Value.baseGraphic))
			{
				item.Value.baseGraphic = dictionary5[item.Value.baseGraphic];
			}
			item.Value.requiredTechAND = TechListFromString(item.Value.techRequirementAnd);
			item.Value.requiredTechOR = TechListFromString(item.Value.techRequirementOr);
			item.Value.notTechAND = TechListFromString(item.Value.notRequirementAnd);
			item.Value.notTechOR = TechListFromString(item.Value.notRequirementOr);
			d.technologies.Add(item.Value);
			if (item.Value.gridType == Technology.ETechType.ability)
			{
				if (dictionary2.ContainsKey(item.Value.gridPosition))
				{
					UnityEngine.Debug.LogWarning(d.name + " ability tech - overlap on " + item.Value.gridPosition);
				}
				dictionary2[item.Value.gridPosition] = item.Value;
			}
			else if (item.Value.gridType == Technology.ETechType.transmission)
			{
				if (dictionary3.ContainsKey(item.Value.gridPosition))
				{
					UnityEngine.Debug.LogWarning(d.name + " transmission tech - overlap on " + item.Value.gridPosition);
				}
				dictionary3[item.Value.gridPosition] = item.Value;
			}
			else
			{
				if (dictionary4.ContainsKey(item.Value.gridPosition))
				{
					UnityEngine.Debug.LogWarning(d.name + " symptom tech - overlap on " + item.Value.gridPosition);
				}
				dictionary4[item.Value.gridPosition] = item.Value;
			}
			if (scen != null && scen.customIcons != null)
			{
				if (scen.customIcons.ContainsKey(item.Value.graphicOverlay))
				{
					item.Value.customOverlay = scen.customIcons[item.Value.graphicOverlay];
				}
				if (scen.customIcons.ContainsKey(item.Value.baseGraphic))
				{
					item.Value.customGraphic = scen.customIcons[item.Value.baseGraphic];
				}
			}
		}
		for (int j = 0; j < d.technologies.Count; j++)
		{
			Technology technology = d.technologies[j];
			IDictionary<int, Technology> dictionary6 = ((technology.gridType == Technology.ETechType.transmission) ? dictionary3 : ((technology.gridType != Technology.ETechType.ability) ? dictionary4 : dictionary2));
			if (technology.isPreEvolved && !loading)
			{
				d.EvolveTech(technology, free: true);
			}
			if ((!string.IsNullOrEmpty(technology.techRequirementOr) && !(technology.techRequirementOr == "0")) || technology.startPoint != 0)
			{
				continue;
			}
			int num = technology.gridPosition - 1;
			num += num / 11;
			int[] array4 = ((num % 12 <= 5) ? new int[6] { -1, 1, -7, -6, 5, 6 } : new int[6] { -1, 1, -6, -5, 6, 7 });
			if (num % 12 == 0)
			{
				array4[0] = 0;
				array4[2] = 0;
				array4[4] = 0;
			}
			else if (num % 6 == 0)
			{
				array4[0] = 0;
			}
			else if (num % 6 == 5)
			{
				array4[1] = 0;
				array4[3] = 0;
				array4[5] = 0;
			}
			else if (num % 12 == 10)
			{
				array4[1] = 0;
			}
			int[] array5 = array4;
			foreach (int num2 in array5)
			{
				if (num2 != 0)
				{
					int num3 = num + num2;
					int key = num3 - num3 / 12 + 1;
					if (dictionary6.ContainsKey(key))
					{
						technology.requiredTechOR.Add(dictionary6[key].id);
					}
				}
			}
		}
	}

	private static List<string> TechListFromString(string s)
	{
		if (string.IsNullOrEmpty(s) || s == "0")
		{
			return new List<string>();
		}
		return new List<string>(s.Split(','));
	}

	public static void ApplyLuckyDip(Disease d)
	{
		List<Technology> list = new List<Technology>(d.technologies);
		List<Technology> list2 = new List<Technology>();
		while (list2.Count < 5 && list.Count > 0)
		{
			int index = ModelUtils.IntRand(0, list.Count - 1);
			Technology technology = d.technologies[index];
			if (!d.IsTechEvolved(technology) && !list2.Contains(technology))
			{
				list2.Add(technology);
			}
			list.Remove(technology);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			d.EvolveTech(list2[i], free: true);
			list2[i].cantDevolve = true;
		}
	}

	public static void ShuffleTech(Disease d)
	{
		IDictionary<Technology.ETechType, List<int>> dictionary = new Dictionary<Technology.ETechType, List<int>>();
		IDictionary<Technology.ETechType, List<int>> dictionary2 = new Dictionary<Technology.ETechType, List<int>>();
		for (int i = 0; i < d.technologies.Count; i++)
		{
			Technology technology = d.technologies[i];
			technology.requiredTechAND.Clear();
			technology.requiredTechOR.Clear();
			if (!dictionary2.ContainsKey(technology.gridType))
			{
				dictionary2[technology.gridType] = new List<int>();
			}
			if (!dictionary.ContainsKey(technology.gridType))
			{
				dictionary[technology.gridType] = new List<int>();
			}
			dictionary[technology.gridType].Add(technology.gridPosition);
			if (technology.startPoint != 0)
			{
				dictionary2[technology.gridType].Add(technology.gridPosition);
				technology.startPoint = 0;
			}
		}
		IDictionary<string, int> dictionary3 = new Dictionary<string, int>();
		IDictionary<string, int> dictionary4 = new Dictionary<string, int>();
		for (int j = 0; j < d.technologies.Count; j++)
		{
			Technology technology2 = d.technologies[j];
			int index = ModelUtils.IntRand(0, dictionary[technology2.gridType].Count - 1);
			int num = dictionary[technology2.gridType][index];
			dictionary[technology2.gridType].RemoveAt(index);
			if (dictionary2[technology2.gridType].Contains(num))
			{
				technology2.startPoint = 1;
			}
			technology2.gridPosition = num;
			dictionary3[technology2.id] = num;
			dictionary4[technology2.id] = technology2.startPoint;
		}
		d.shuffleMap = dictionary3;
		d.shuffleStartMap = dictionary4;
		RegenerateGridRequirements(d);
	}

	public static void ApplyShuffle(Disease d)
	{
		if (d.shuffleMap != null)
		{
			foreach (Technology technology in d.technologies)
			{
				if (d.shuffleMap.ContainsKey(technology.id))
				{
					technology.requiredTechAND.Clear();
					technology.requiredTechOR.Clear();
					technology.gridPosition = d.shuffleMap[technology.id];
					technology.startPoint = d.shuffleStartMap[technology.id];
				}
				else
				{
					UnityEngine.Debug.LogError("Applying disease tech shuffle - could not find position for " + technology.id);
				}
			}
			RegenerateGridRequirements(d);
		}
		else
		{
			UnityEngine.Debug.LogError("Tried to reapply a shuffle but disease had no map set");
		}
	}

	public static void RegenerateGridRequirements(Disease d)
	{
		UnityEngine.Debug.Log("Regenerating Requirements");
		IDictionary<int, Technology> dictionary = new Dictionary<int, Technology>();
		IDictionary<int, Technology> dictionary2 = new Dictionary<int, Technology>();
		IDictionary<int, Technology> dictionary3 = new Dictionary<int, Technology>();
		for (int i = 0; i < d.technologies.Count; i++)
		{
			Technology technology = d.technologies[i];
			if (technology.gridType == Technology.ETechType.ability)
			{
				dictionary[technology.gridPosition] = technology;
			}
			else if (technology.gridType == Technology.ETechType.symptom)
			{
				dictionary3[technology.gridPosition] = technology;
			}
			else if (technology.gridType == Technology.ETechType.transmission)
			{
				dictionary2[technology.gridPosition] = technology;
			}
		}
		for (int j = 0; j < d.technologies.Count; j++)
		{
			Technology technology2 = d.technologies[j];
			IDictionary<int, Technology> dictionary4 = ((technology2.gridType == Technology.ETechType.transmission) ? dictionary2 : ((technology2.gridType != Technology.ETechType.ability) ? dictionary3 : dictionary));
			if (technology2.startPoint != 0)
			{
				continue;
			}
			int num = technology2.gridPosition - 1;
			num += num / 11;
			int[] array = ((num % 12 <= 5) ? new int[6] { -1, 1, -7, -6, 5, 6 } : new int[6] { -1, 1, -6, -5, 6, 7 });
			if (num % 12 == 0)
			{
				array[0] = 0;
				array[2] = 0;
				array[4] = 0;
			}
			else if (num % 6 == 0)
			{
				array[0] = 0;
			}
			else if (num % 6 == 5)
			{
				array[1] = 0;
				array[3] = 0;
				array[5] = 0;
			}
			else if (num % 12 == 10)
			{
				array[1] = 0;
			}
			int[] array2 = array;
			foreach (int num2 in array2)
			{
				if (num2 != 0)
				{
					int num3 = num + num2;
					int key = num3 - num3 / 12 + 1;
					if (dictionary4.ContainsKey(key))
					{
						technology2.requiredTechOR.Add(dictionary4[key].id);
					}
				}
			}
		}
	}

	public static string FixLineEndings(string txt)
	{
		if (!string.IsNullOrEmpty(txt))
		{
			return txt.Replace("\r\n", "\n").Replace("\r", "\n");
		}
		return txt;
	}

	public static void ImportWorld(World w, string countryTxt, string routeTxt, string countryOrderTxt)
	{
		//Discarded unreachable code: IL_0164, IL_0248, IL_05c4, IL_0650, IL_0732, IL_07be
		countryTxt = FixLineEndings(countryTxt);
		routeTxt = FixLineEndings(routeTxt);
		w.Clear();
		List<string> sections = GetSections(countryTxt);
		List<Country> list = new List<Country>();
		IDictionary<string, Country> dictionary = new Dictionary<string, Country>();
		for (int i = 0; i < sections.Count; i++)
		{
			string text = sections[i].Trim();
			if (!string.IsNullOrEmpty(text) && text[0] != '#')
			{
				Country country = w.CreateCountry();
				country.id = text;
				UnserializeData(country, countryTxt, text, quiet: true);
				if (country.airport)
				{
					list.Add(country);
				}
				w.AddCountry(country);
				dictionary[country.id] = country;
			}
		}
		List<string> lines = GetLines(routeTxt, "air_routes");
		IDictionary<Country, IDictionary<Country, bool>> dictionary2 = new Dictionary<Country, IDictionary<Country, bool>>();
		List<TravelRoute> list2 = new List<TravelRoute>();
		for (int j = 0; j < lines.Count; j++)
		{
			string text2 = lines[j];
			string[] array = text2.Split(':');
			if (array.Length <= 1)
			{
				continue;
			}
			string[] array2 = array[0].Split(',');
			float num = 0f;
			try
			{
				num = float.Parse(array[1]);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Error parsing air route spawn rate: '" + text2 + "' - " + ex);
				continue;
			}
			TravelRoute travelRoute = new TravelRoute(num);
			if (string.IsNullOrEmpty(array2[0]) || string.IsNullOrEmpty(array2[1]))
			{
				continue;
			}
			try
			{
				if (array2[0] == "-")
				{
					travelRoute.source = null;
				}
				else
				{
					travelRoute.source = dictionary[array2[0]];
				}
				if (array2[1] == "-")
				{
					travelRoute.destination = null;
				}
				else
				{
					travelRoute.destination = dictionary[array2[1]];
				}
				if (travelRoute.source == null)
				{
					travelRoute.source = travelRoute.destination;
					travelRoute.destination = null;
				}
			}
			catch (Exception ex2)
			{
				UnityEngine.Debug.LogError("Error finding source/destination countries: '" + text2 + "' - " + ex2);
				continue;
			}
			if (travelRoute.source == null && travelRoute.destination == null)
			{
				list2.Add(travelRoute);
			}
			else
			{
				if (!travelRoute.source.airport || (travelRoute.destination != null && !travelRoute.destination.airport))
				{
					continue;
				}
				if (travelRoute.source != null && travelRoute.destination != null)
				{
					travelRoute.source.airRoutes.Add(travelRoute);
					if (!dictionary2.ContainsKey(travelRoute.source))
					{
						dictionary2[travelRoute.source] = new Dictionary<Country, bool>();
					}
					if (!dictionary2.ContainsKey(travelRoute.destination))
					{
						dictionary2[travelRoute.destination] = new Dictionary<Country, bool>();
					}
					dictionary2[travelRoute.source][travelRoute.destination] = true;
					dictionary2[travelRoute.destination][travelRoute.source] = true;
				}
				if (travelRoute.destination == null)
				{
					list2.Add(travelRoute);
				}
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			TravelRoute travelRoute2 = list2[k];
			if (travelRoute2.source == null)
			{
				foreach (Country item in list)
				{
					foreach (Country item2 in list)
					{
						TravelRoute travelRoute3 = new TravelRoute(travelRoute2.frequency);
						travelRoute3.source = item;
						travelRoute3.destination = item2;
						travelRoute3.source.airRoutes.Add(travelRoute3);
					}
				}
				continue;
			}
			foreach (Country item3 in list)
			{
				if (item3 != travelRoute2.source && (!dictionary2.ContainsKey(travelRoute2.source) || !dictionary2[travelRoute2.source].ContainsKey(item3)) && (!dictionary2.ContainsKey(item3) || !dictionary2[item3].ContainsKey(travelRoute2.source)))
				{
					TravelRoute travelRoute4 = new TravelRoute(travelRoute2.frequency);
					travelRoute4.source = travelRoute2.source;
					travelRoute4.destination = item3;
					travelRoute4.source.airRoutes.Add(travelRoute4);
				}
			}
		}
		List<string> lines2 = GetLines(routeTxt, "ocean_routes");
		for (int l = 0; l < lines2.Count; l++)
		{
			string text3 = lines2[l];
			string[] array3 = text3.Split(':');
			if (array3.Length <= 1)
			{
				continue;
			}
			string[] array4 = array3[0].Split(',');
			float num2 = 0f;
			try
			{
				num2 = float.Parse(array3[1]);
			}
			catch (Exception ex3)
			{
				UnityEngine.Debug.LogError("Error parsing sea route spawn rate: '" + text3 + "' - " + ex3);
				continue;
			}
			TravelRoute travelRoute5 = new TravelRoute(num2);
			if (array4[0] != "-" && array4[1] != "-")
			{
				try
				{
					travelRoute5.source = dictionary[array4[0]];
					travelRoute5.destination = dictionary[array4[1]];
				}
				catch (Exception ex4)
				{
					UnityEngine.Debug.LogError("Error finding source/destination countries: '" + text3 + "' - " + ex4);
					continue;
				}
				travelRoute5.source.hasPorts = true;
				travelRoute5.destination.hasPorts = true;
				travelRoute5.source.seaRoutes.Add(travelRoute5);
			}
		}
		List<string> lines3 = GetLines(routeTxt, "ape_migration_ocean_routes");
		for (int m = 0; m < lines3.Count; m++)
		{
			string text4 = lines2[m];
			string[] array5 = text4.Split(':');
			if (array5.Length <= 1)
			{
				continue;
			}
			string[] array6 = array5[0].Split(',');
			float num3 = 0f;
			try
			{
				num3 = float.Parse(array5[1]);
			}
			catch (Exception ex5)
			{
				UnityEngine.Debug.LogError("Error parsing sea route spawn rate: '" + text4 + "' - " + ex5);
				continue;
			}
			TravelRoute travelRoute6 = new TravelRoute(num3);
			if (array6[0] != "-" && array6[1] != "-")
			{
				try
				{
					travelRoute6.source = dictionary[array6[0]];
					travelRoute6.destination = dictionary[array6[1]];
				}
				catch (Exception ex6)
				{
					UnityEngine.Debug.LogError("Error finding source/destination countries: '" + text4 + "' - " + ex6);
					continue;
				}
				travelRoute6.source.apeMigrationRoutes.Add(travelRoute6);
				travelRoute6.destination.apeMigrationRoutes.Add(travelRoute6);
			}
		}
		string singleValue = GetSingleValue(routeTxt, "land_routes_mult");
		if (!string.IsNullOrEmpty(singleValue))
		{
			w.landRoutesMult = int.Parse(singleValue);
		}
		if (!string.IsNullOrEmpty(countryOrderTxt))
		{
			List<Country> list3 = new List<Country>();
			bool flag = false;
			using (StringReader stringReader = new StringReader(countryOrderTxt))
			{
				while (stringReader.Peek() >= 0)
				{
					string countryID = stringReader.ReadLine();
					int num4 = w.countries.FindIndex((Country o) => o.id.Equals(countryID));
					if (num4 == -1)
					{
						flag = true;
						break;
					}
					list3.Add(w.countries[num4]);
					w.countries[num4].countryNumber = list3.Count - 1;
				}
			}
			if (!flag)
			{
				w.countries = list3;
			}
			else
			{
				UnityEngine.Debug.LogWarning("Failed ordering countries using default");
			}
		}
		else
		{
			UnityEngine.Debug.LogError("countryorder.txt not found, therefore not sorting countries");
		}
	}

	public static List<Gene> ImportGenes(string geneText)
	{
		IDictionary<string, Gene> dictionary = new Dictionary<string, Gene>();
		UnserializeDataHash(dictionary, geneText, "genes");
		List<Gene> list = new List<Gene>();
		foreach (KeyValuePair<string, Gene> item in dictionary)
		{
			item.Value.id = item.Key;
			list.Add(item.Value);
		}
		return list;
	}

	public static Dictionary<EAbilityType, ActiveAbility> ImportAbilities(string abilityText, Scenario scen)
	{
		//Discarded unreachable code: IL_0071
		Dictionary<string, ActiveAbility> dictionary = new Dictionary<string, ActiveAbility>();
		UnserializeDataHash(dictionary, abilityText, "AA");
		Dictionary<EAbilityType, ActiveAbility> dictionary2 = new Dictionary<EAbilityType, ActiveAbility>();
		foreach (KeyValuePair<string, ActiveAbility> item in dictionary)
		{
			try
			{
				EAbilityType key = (EAbilityType)(int)Enum.Parse(typeof(EAbilityType), item.Key);
				if (!dictionary2.ContainsKey(key))
				{
					dictionary2[key] = item.Value;
				}
			}
			catch
			{
			}
		}
		return dictionary2;
	}

	public static Dictionary<string, GemAbility> ImportGemAbilities(string gemText)
	{
		Dictionary<string, GemAbility> dictionary = new Dictionary<string, GemAbility>();
		UnserializeDataHash(dictionary, gemText, "gems");
		return dictionary;
	}

	public static void UnserializeDataHash<T>(IDictionary<string, T> hash, string txt, string sectionName, bool quiet = false) where T : new()
	{
		//Discarded unreachable code: IL_02f8
		txt = txt.Replace("\r\n", "\n");
		txt = txt.Replace("\r", "\n");
		string[] array = txt.Split('\n');
		bool flag = false;
		int num = 0;
		Type type = null;
		T val = default(T);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (flag)
			{
				if (string.IsNullOrEmpty(text) || text[0] == '#')
				{
					continue;
				}
				for (int j = 0; j < num && j < text.Length; j++)
				{
					if (text[j] != ' ')
					{
						num = j;
						break;
					}
				}
				string[] array2;
				FieldInfo field;
				PropertyInfo propertyInfo;
				Type type2;
				object value;
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					val = new T();
					type = val.GetType();
					string text3 = text.Trim();
					if (text3.Length > 0)
					{
						text3 = text3.Split(':')[0];
						hash[text3] = val;
						num++;
					}
					break;
				}
				default:
					{
						array2 = text.Trim().Split(':');
						if (array2.Length < 2)
						{
							UnityEngine.Debug.LogError("Invalid data line '" + text + "' - expected param:val line:" + (i + 1) + " depth:" + num);
							break;
						}
						if (array2.Length > 2)
						{
							for (int k = 2; k < array2.Length; k++)
							{
								ref string reference = ref array2[1];
								reference = reference + ":" + array2[k];
							}
						}
						string text2 = ConvertParameterName(array2[0]);
						type2 = null;
						field = type.GetField(text2);
						propertyInfo = null;
						if (field == null)
						{
							propertyInfo = type.GetProperty(text2);
							if (propertyInfo == null)
							{
								if (!quiet)
								{
									UnityEngine.Debug.LogError(string.Concat("Could not find field (", field, ") or property (", propertyInfo, ") for: '", text2, "' - original - '", array2[0], "' on type: ", type));
								}
								break;
							}
							type2 = propertyInfo.PropertyType;
						}
						else
						{
							type2 = field.FieldType;
						}
						if (type2 == typeof(bool))
						{
							SetValue(val, field, propertyInfo, ParseBool(array2[1].ToLower()));
							break;
						}
						if (type2.IsEnum)
						{
							try
							{
								SetValue(val, field, propertyInfo, Enum.Parse(type2, array2[1]));
							}
							catch (FormatException ex)
							{
								UnityEngine.Debug.LogError(string.Concat("Unable to convert '", array2[1], "' to ", type2, " for ", text2, "\n", ex));
								goto IL_034a;
							}
							break;
						}
						goto IL_034a;
					}
					IL_034a:
					try
					{
						value = Convert.ChangeType(array2[1], type2);
					}
					catch (FormatException)
					{
						value = (ParseBool(array2[1].ToLower()) ? 1 : 0);
					}
					SetValue(val, field, propertyInfo, value);
					break;
				}
			}
			else if (text.StartsWith(sectionName + ":"))
			{
				flag = true;
				num++;
			}
		}
	}

	public static void SetValue(object object_, FieldInfo field, PropertyInfo property, object value)
	{
		if (property != null)
		{
			property.SetValue(object_, value, null);
		}
		else
		{
			field.SetValue(object_, value);
		}
	}

	public static bool ParseBool(string data)
	{
		if (data == "1" || data.ToLower() == "true")
		{
			return true;
		}
		if (data == "0" || data.ToLower() == "false")
		{
			return false;
		}
		UnityEngine.Debug.LogWarning($"Unrecognised boolean value '{data}'.");
		return false;
	}

	public static void UnserializeData<T>(T ob, string txt, string sectionName, bool quiet = false)
	{
		txt = txt.Replace("\r\n", "\n");
		txt = txt.Replace("\r", "\n");
		string[] array = txt.Split('\n');
		bool flag = false;
		int num = 0;
		Type type = ob.GetType();
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			text = text.Replace("\r", string.Empty);
			if (flag)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string text2 = text.Trim();
				if (string.IsNullOrEmpty(text2) || text2[0] == '#')
				{
					continue;
				}
				for (int j = 0; j < num; j++)
				{
					if (text[j] != ' ')
					{
						num = j;
						break;
					}
				}
				if (num == 0)
				{
					break;
				}
				string[] array2 = text2.Split(":".ToCharArray(), 2);
				if (array2.Length < 2)
				{
					UnityEngine.Debug.LogError("Invalid data line '" + text + "' - expected param:val");
					continue;
				}
				string text3 = ConvertParameterName(array2[0]);
				FieldInfo field = type.GetField(text3);
				Type type2 = null;
				PropertyInfo propertyInfo = null;
				if (field == null)
				{
					propertyInfo = type.GetProperty(text3);
					if (propertyInfo == null)
					{
						if (!quiet)
						{
							UnityEngine.Debug.LogError("Section: " + sectionName + " Could not find field or property in " + type.Name + " for: '" + text3 + "' - original - '" + array2[0] + "'");
						}
						continue;
					}
					type2 = propertyInfo.PropertyType;
				}
				else
				{
					type2 = field.FieldType;
				}
				string text4 = array2[1].Split('#')[0].Trim();
				if (type2 == typeof(bool))
				{
					object obj;
					switch (text4)
					{
					case "1":
					case "True":
					case "true":
						obj = "true";
						break;
					default:
						obj = "false";
						break;
					}
					text4 = (string)obj;
				}
				if ((type2 == typeof(long) || type2 == typeof(int)) && text4.Contains("."))
				{
					UnityEngine.Debug.LogWarning(sectionName + "." + text3 + " has float value but is long/int type - line\n" + text);
					text4 = text4.Split('.')[0];
				}
				if (type2.IsEnum)
				{
					try
					{
						if (propertyInfo != null)
						{
							propertyInfo.SetValue(ob, Enum.Parse(type2, text4), null);
						}
						else
						{
							field.SetValue(ob, Enum.Parse(type2, text4));
						}
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError("Error setting '" + text3 + "' - line: '" + text + "' error:\n" + ex);
					}
					continue;
				}
				if (type2 == typeof(Vector2))
				{
					Vector2 vector = default(Vector2);
					string[] array3 = text4.Split(',');
					vector.x = float.Parse(array3[0]);
					vector.y = float.Parse(array3[1]);
					field.SetValue(ob, vector);
					continue;
				}
				try
				{
					if (propertyInfo != null)
					{
						propertyInfo.SetValue(ob, Convert.ChangeType(text4, type2), null);
						continue;
					}
					if (type2 == typeof(string))
					{
						text4 = text4.Replace("*ret*", "\n");
						text4 = text4.Replace("\\n", "\n");
					}
					field.SetValue(ob, Convert.ChangeType(text4, type2));
				}
				catch (Exception ex2)
				{
					UnityEngine.Debug.LogError("Error setting '" + text3 + "' - line: '" + text + "' error:\n" + ex2);
				}
			}
			else if (text == sectionName + ":")
			{
				flag = true;
				num++;
			}
		}
	}

	public static string ConvertParameterName(string param)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < param.Length; i++)
		{
			if (param[i] != ' ')
			{
				if (param[i] == '_' && i > 0)
				{
					flag = true;
				}
				else if (flag)
				{
					stringBuilder.Append(char.ToUpper(param[i]));
					flag = false;
				}
				else
				{
					stringBuilder.Append(param[i]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static List<string> GetSections(string txt)
	{
		string[] array = txt.Split('\n');
		List<string> list = new List<string>();
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && text[0] != '#' && text[0] != ' ')
			{
				list.Add(text.Split(':')[0].Trim());
			}
		}
		return list;
	}

	private static string GetSingleValue(string txt, string id)
	{
		string[] array = txt.Split('\n');
		foreach (string text in array)
		{
			if (text.StartsWith(id + ":"))
			{
				return text.Substring(id.Length + 1);
			}
		}
		return null;
	}

	private static List<string> GetLines(string txt, string section)
	{
		string[] array = txt.Split('\n');
		bool flag = false;
		int num = 0;
		List<string> list = new List<string>();
		foreach (string text in array)
		{
			if (flag)
			{
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				string text2 = text.Trim();
				if (string.IsNullOrEmpty(text2) || text2[0] == '#')
				{
					continue;
				}
				for (int j = 0; j < num; j++)
				{
					if (text[j] != ' ')
					{
						num = j;
						break;
					}
				}
				if (num == 0)
				{
					break;
				}
				list.Add(text2);
			}
			else if (text == section + ":")
			{
				flag = true;
				num++;
			}
		}
		return list;
	}
}
[AttributeUsage(AttributeTargets.Field)]
