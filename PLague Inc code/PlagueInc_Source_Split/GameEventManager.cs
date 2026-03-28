// Extracted from Monolith
public class GameEventManager
{
	private static HashSet<string> CustomDisabledCategories = new HashSet<string> { "boost_mechanic", "narrative_specific", "scenario_specific", "achievements" };

	public List<GameEvent> events = new List<GameEvent>();

	private IDictionary<string, GameEvent> eventList = new Dictionary<string, GameEvent>();

	private HashSet<GameEvent.EEventDiseaseType> eventTypesLoaded = new HashSet<GameEvent.EEventDiseaseType>();

	private bool allowAchievement;

	private StringBuilder testReport = new StringBuilder();

	private GameEvent currentEvent;

	private float currentTestEventChance = 1f;

	private List<Country> canRunCountries = new List<Country>(200);

	private List<LocalDisease> canRunLocalDiseases = new List<LocalDisease>(200);

	private List<EventOutcome> chances = new List<EventOutcome>();

	private Disease currentDisease;

	private Country currentCountry;

	private LocalDisease currentLocal;

	private IDictionary<string, Disease> diseaseMapReference = new Dictionary<string, Disease>();

	private int diseaseTurn;

	private bool _test_randomEncountered;

	public void LoadEvents(string eventData, GameEvent.EEventDiseaseType eventType, bool achievements, string categories = null)
	{
		byte[] bytes = null;
		if (!string.IsNullOrEmpty(eventData))
		{
			bytes = Encoding.UTF8.GetBytes(eventData);
		}
		LoadEvents(bytes, eventType, achievements, categories);
	}

	public void LoadEvents(byte[] bytes, GameEvent.EEventDiseaseType eventType, bool achievements, string categories = null)
	{
		allowAchievement = achievements;
		if (eventTypesLoaded.Contains(eventType))
		{
			return;
		}
		eventTypesLoaded.Add(eventType);
		AllEvents allEvents = new AllEvents();
		using (MemoryStream stream = new MemoryStream(bytes))
		{
			try
			{
				XmlReader xmlReader = XmlReader.Create(stream);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(AllEvents));
				xmlSerializer.UnknownElement += delegate(object sender, XmlElementEventArgs e)
				{
					UnityEngine.Debug.LogError("Unknown Element: \t'" + e.Element.Name + "' (contains: '" + e.Element.InnerXml + "')\t LineNumber: " + e.LineNumber + "\t LinePosition: " + e.LinePosition);
				};
				xmlSerializer.UnknownAttribute += delegate(object sender, XmlAttributeEventArgs e)
				{
					UnityEngine.Debug.LogError("Unknown Attribute: \t'" + e.Attr.Name + "' (value: '" + e.Attr.InnerXml + "')\t LineNumber: " + e.LineNumber + "\t LinePosition: " + e.LinePosition);
				};
				xmlSerializer.UnknownNode += delegate(object sender, XmlNodeEventArgs e)
				{
					UnityEngine.Debug.LogError("Unknown Node: \t'" + e.Name + "' (local: '" + e.LocalName + "')\tNamespace: " + e.NamespaceURI + "\tText: " + e.Text + "\t LineNumber: " + e.LineNumber + "\t LinePosition: " + e.LinePosition);
				};
				allEvents = (AllEvents)xmlSerializer.Deserialize(xmlReader);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(string.Concat("Error importing xml: ", ex, "\n\n", Encoding.UTF8.GetString(bytes)));
			}
		}
		List<GameEvent> list = new List<GameEvent>();
		if (!string.IsNullOrEmpty(categories))
		{
			HashSet<string> hashSet = new HashSet<string>(categories.Split(','));
			string text = CUtils.LoadData("Events/event_catagories");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			text = text.Replace(Environment.NewLine, "\n");
			string[] array = text.Split('\n');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				string text3 = text2.Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					string[] array3 = text3.Split(':');
					dictionary[array3[0]] = array3[1];
				}
			}
			GameEvent[] gameEvents = allEvents.gameEvents;
			foreach (GameEvent gameEvent in gameEvents)
			{
				if (dictionary.TryGetValue(gameEvent.name, out var value))
				{
					bool flag = hashSet.Contains(value);
					bool flag2 = CustomDisabledCategories.Contains(value);
					if (flag && !flag2)
					{
						list.Add(gameEvent);
					}
				}
			}
		}
		else
		{
			list = new List<GameEvent>(allEvents.gameEvents);
		}
		Disease disease = World.instance.GetDisease(0);
		List<GameEvent> list2 = new List<GameEvent>();
		foreach (GameEvent item in list)
		{
			if (item.typeCondition == null || item.typeCondition.types.Contains(disease.diseaseType))
			{
				list2.Add(item);
			}
		}
		if (events == null)
		{
			events = new List<GameEvent>(list2);
		}
		else
		{
			events.AddRange(list2);
		}
		foreach (GameEvent item2 in list)
		{
			eventList[item2.name] = item2;
			item2.finished = false;
		}
	}

	public void TestEvents(World w, Disease d)
	{
		Country nexus = d.nexus;
		LocalDisease localDisease = d.GetLocalDisease(nexus);
		eventList.Clear();
		testReport.Length = 0;
		foreach (GameEvent @event in events)
		{
			eventList[@event.name] = @event;
		}
		foreach (GameEvent event2 in events)
		{
			UnityEngine.Debug.Log("EVENT: " + event2.name);
			TestEvent(event2, w, d, nexus, localDisease);
		}
		UnityEngine.Debug.Log(string.Concat("Disease: ", d.name, " type: ", d.diseaseType, " Report:\n", testReport.ToString()));
	}

	public void TestEvent(GameEvent ev, World world, Disease disease, Country country, LocalDisease localDisease)
	{
		currentEvent = ev;
		currentTestEventChance = 1f;
		if (ev.diseaseCondition != null && ev.diseaseCondition.randomChance > 0 && ev.diseaseCondition.randomRoll > 0)
		{
			currentTestEventChance = (float)ev.diseaseCondition.randomRoll * 1f / (float)ev.diseaseCondition.randomChance;
		}
		testReport.Append(ev.name).Append(":\n");
		bool flag = true;
		currentCountry = null;
		currentLocal = null;
		currentDisease = disease;
		if (ev.diseaseCondition != null)
		{
			if (ev.diseaseCondition.preemptiveTech != null && ev.diseaseCondition.preemptiveTech.Length > 0)
			{
				Technology technology = disease.SelectRandomTech(ev.diseaseCondition.preemptiveTech);
				if (technology != null)
				{
					disease.preemptiveTech = technology.id;
					disease.preemptiveName = technology.name;
				}
			}
			if (ev.diseaseCondition.eventsFired != null)
			{
				bool flag2 = true;
				if (ev.diseaseCondition.anyEventFired)
				{
					flag2 = false;
				}
				for (int i = 0; i < ev.diseaseCondition.eventsFired.Length; i++)
				{
					string key = ev.diseaseCondition.eventsFired[i];
					if (!eventList.ContainsKey(key))
					{
						continue;
					}
					if (ev.diseaseCondition.anyEventFired)
					{
						if (eventList[key].finished)
						{
							flag2 = true;
						}
					}
					else if (!eventList[key].finished)
					{
						flag2 = false;
					}
				}
				if (!flag2)
				{
					flag = false;
				}
			}
			if (ev.diseaseCondition.eventsNotFired != null)
			{
				bool flag3 = true;
				for (int j = 0; j < ev.diseaseCondition.eventsNotFired.Length; j++)
				{
					string key2 = ev.diseaseCondition.eventsNotFired[j];
					if (eventList.ContainsKey(key2) && eventList[key2].finished)
					{
						flag3 = false;
					}
				}
				if (!flag3)
				{
					flag = false;
				}
			}
			if (disease.recentEventCounter < ev.recentEventCounter)
			{
				flag = false;
			}
			flag = flag && CheckParameters(ev.diseaseCondition.parameterConditions, disease, test: true) != 0.0;
			if (flag)
			{
				if (ev.diseaseCondition.techNotResearched != null)
				{
					bool flag4 = true;
					for (int k = 0; k < ev.diseaseCondition.techNotResearched.Length; k++)
					{
						string text = ev.diseaseCondition.techNotResearched[k];
						if (text != "disease.preemptiveTech" && disease.GetTechnology(text) == null)
						{
							UnityEngine.Debug.LogError(string.Concat(ev.name, " tried to check for non-researched non-existent tech in ", disease.diseaseType, " '", text, "'"));
							testReport.Append("ERROR: ").Append(ev.name).Append(" Tried to check for non-researched non-existent tech '")
								.Append(text)
								.Append("'")
								.Append("\n");
						}
						if (disease.IsTechEvolved(text))
						{
							flag4 = false;
						}
					}
					if (!flag4)
					{
						flag = false;
					}
				}
				if (ev.diseaseCondition.techResearched != null)
				{
					bool flag5 = true;
					if (ev.diseaseCondition.anyTechResearched)
					{
						flag5 = false;
					}
					for (int l = 0; l < ev.diseaseCondition.techResearched.Length; l++)
					{
						string text2 = ev.diseaseCondition.techResearched[l];
						if (text2 != "disease.preemptiveTech" && disease.GetTechnology(text2) == null)
						{
							UnityEngine.Debug.LogError(string.Concat(ev.name, " tried to check for researched non-existent tech in ", disease.diseaseType, " '", text2, "'"));
							testReport.Append("ERROR: ").Append(ev.name).Append(" Tried to check for researched non-existent tech '")
								.Append(text2)
								.Append("'")
								.Append("\n");
						}
						if (ev.diseaseCondition.anyTechResearched)
						{
							if (disease.IsTechEvolved(text2))
							{
								flag5 = true;
							}
						}
						else if (!disease.IsTechEvolved(text2))
						{
							flag5 = false;
						}
					}
					if (!flag5)
					{
						flag = false;
					}
				}
			}
			testReport.Append("  DISEASE: ").Append((!flag) ? "NO" : "YES");
			if (flag)
			{
				testReport.Append(". Chance 1 in ").Append(currentTestEventChance);
			}
			testReport.Append("\n");
		}
		currentCountry = country;
		currentLocal = localDisease;
		bool flag6 = ev.countryCondition != null && ev.countryCondition.parameterConditions.Length > 0;
		bool flag7 = ev.localCondition != null && ev.localCondition.parameterConditions.Length > 0;
		if (flag6 || flag7)
		{
			bool flag8 = true;
			currentTestEventChance = 1f;
			if (flag6)
			{
				flag8 &= CheckParameters(ev.countryCondition.parameterConditions, country, test: true) != 0.0;
			}
			if (flag7)
			{
				if (ev.localCondition.randomChance > 0 && ev.localCondition.randomRoll > 0)
				{
					currentTestEventChance *= (float)ev.localCondition.randomRoll * 1f / (float)ev.localCondition.randomChance;
				}
				flag8 &= CheckParameters(ev.localCondition.parameterConditions, localDisease, test: true) != 0.0;
			}
			if (flag)
			{
				testReport.Append("    COUNTRY: ").Append(country.id).Append((!flag8) ? " NO" : " YES");
				if (flag8)
				{
					testReport.Append(". Chance 1 in ").Append(currentTestEventChance);
				}
				testReport.Append("\n");
			}
		}
		List<EventOutcome> list = new List<EventOutcome>();
		if (ev.eventOutcomes == null)
		{
			return;
		}
		int num = 0;
		bool flag9 = false;
		bool flag10 = false;
		for (int m = 0; m < ev.eventOutcomes.Length; m++)
		{
			EventOutcome eventOutcome = ev.eventOutcomes[m];
			if (eventOutcome.logicalOp != 0 && list.Count > 0)
			{
				int num2 = ModelUtils.IntRand(0, num);
				for (int n = 0; n < list.Count; n++)
				{
					EventOutcome eventOutcome2 = list[n];
					num2 -= eventOutcome2.chance;
					if (num2 <= 0)
					{
						list.Clear();
						break;
					}
				}
			}
			if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.ALWAYS)
			{
				if (eventOutcome.diseaseCondition != null || eventOutcome.countryCondition != null || eventOutcome.localCondition != null)
				{
					UnityEngine.Debug.LogError(ev.name + ": Cannot have DiseaseCondition/CountryContion or LocalCondition in an ELSE Outcome - ignoring.");
					continue;
				}
			}
			else if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.IF)
			{
				flag9 = true;
				flag10 = false;
				if (CheckConditions(disease, localDisease, world, country, eventOutcome, ev, test: true))
				{
					flag10 = true;
				}
			}
			else if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.ELSEIF)
			{
				if (!flag9 && !flag10)
				{
					UnityEngine.Debug.Log("Incorrect ELSEIF Statement - " + ev.name);
					continue;
				}
				if (CheckConditions(disease, localDisease, world, country, eventOutcome, ev, test: true))
				{
					flag10 = true;
				}
			}
			else if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.ELSE)
			{
				if (!flag9 && !flag10)
				{
					UnityEngine.Debug.LogError("No preceding IF - will always trigger - " + ev.name);
				}
				if (eventOutcome.diseaseCondition != null || eventOutcome.countryCondition != null || eventOutcome.localCondition != null)
				{
					UnityEngine.Debug.LogError(ev.name + ": Cannot have DiseaseCondition/CountryContion or LocalCondition in an ELSE Outcome - ignoring.");
				}
			}
			else
			{
				if (eventOutcome.chance == 0)
				{
					UnityEngine.Debug.Log(ev.name + " Zero chance event found - skipping");
					continue;
				}
				if (CheckConditions(disease, localDisease, world, country, eventOutcome, ev, test: true))
				{
					list.Add(eventOutcome);
					num += eventOutcome.chance;
				}
			}
			if (eventOutcome.diseaseEffect != null)
			{
				ApplyParameterEffects(eventOutcome.diseaseEffect.parameterEffects, disease);
			}
			if (eventOutcome.localEffect != null)
			{
				ApplyParameterEffects(eventOutcome.localEffect.parameterEffects, localDisease);
			}
			if (eventOutcome.countryEffect != null)
			{
				ApplyParameterEffects(eventOutcome.countryEffect.parameterEffects, country);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		int num3 = ModelUtils.IntRand(0, num);
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			EventOutcome eventOutcome3 = list[num4];
			num3 -= eventOutcome3.chance;
			if (num3 <= 0)
			{
				list.Clear();
				break;
			}
		}
	}

	public void Evaluate(World world, Disease disease)
	{
		foreach (GameEvent @event in events)
		{
			GameEvent gameEvent = (currentEvent = @event);
			if (disease.recentEventCounter <= gameEvent.recentEventCounter)
			{
				continue;
			}
			if (world.firedEvents.ContainsKey(gameEvent.name) && world.firedEvents[gameEvent.name].ContainsKey(disease.id) && gameEvent.limit >= 0)
			{
				if (gameEvent.limit <= 0)
				{
					continue;
				}
				int num = world.firedEvents[gameEvent.name][disease.id];
				if (num >= gameEvent.limit)
				{
					continue;
				}
			}
			bool flag = true;
			if (gameEvent.tutorial && (disease.isSpeedRun || !disease.showExtraPopups))
			{
				gameEvent.finished = true;
			}
			else
			{
				if ((gameEvent.requireScenario == "Empty" && !string.IsNullOrEmpty(disease.scenario)) || (gameEvent.scenarios == GameEvent.EEventScenarioType.RESTRICTED && world.scenarioEventRestriction) || (!string.IsNullOrEmpty(gameEvent.requireScenario) && disease.scenario != gameEvent.requireScenario))
				{
					continue;
				}
				currentCountry = null;
				currentLocal = null;
				currentDisease = disease;
				diseaseMapReference.Clear();
				diseaseMapReference["ACTING_DISEASE"] = disease;
				if (gameEvent.diseaseCondition != null && !CheckDiseaseCondition(world, gameEvent.diseaseCondition, disease, test: false))
				{
					continue;
				}
				bool flag2 = gameEvent.localCondition != null && gameEvent.localCondition.parameterConditions.Length > 0;
				bool flag3 = gameEvent.countryCondition != null && gameEvent.countryCondition.parameterConditions.Length > 0;
				if (flag3 || flag2)
				{
					canRunCountries.Clear();
					canRunLocalDiseases.Clear();
					for (int i = 0; i < world.countries.Count; i++)
					{
						bool flag4 = true;
						currentCountry = world.countries[i];
						currentLocal = disease.GetLocalDisease(currentCountry);
						if (flag3)
						{
							flag4 = CheckParameters(gameEvent.countryCondition.parameterConditions, currentCountry, test: false) != 0.0;
						}
						if (flag4 && flag2)
						{
							flag4 = CheckParameters(gameEvent.localCondition.parameterConditions, currentLocal, test: false) != 0.0;
							if (flag4 && gameEvent.localCondition.randomRoll > 0 && gameEvent.localCondition.randomChance > 0 && ModelUtils.IntRand(0, gameEvent.localCondition.randomRoll) >= gameEvent.localCondition.randomChance)
							{
								flag4 = false;
							}
						}
						if (flag4)
						{
							canRunCountries.Add(currentCountry);
							canRunLocalDiseases.Add(currentLocal);
						}
					}
					if (canRunCountries.Count == 0)
					{
						flag = false;
						continue;
					}
					int index = ModelUtils.IntRand(0, canRunCountries.Count - 1);
					currentCountry = canRunCountries[index];
					currentLocal = canRunLocalDiseases[index];
				}
				if (CGameManager.IsMultiplayerGame)
				{
					CGameManager.game.ReplayData.AddEvent(ReplayData.ReplayEventType.LOG_MESSAGE, world.DiseaseTurn, world.eventTurn, disease, World.instance.DiseaseTurn + "/" + World.instance.eventTurn + ": event: " + gameEvent.name + " running for " + disease.name + " in country: " + ((currentCountry == null) ? "none" : currentCountry.id));
				}
				chances.Clear();
				if (gameEvent.eventOutcomes != null)
				{
					int num2 = 0;
					bool flag5 = false;
					bool flag6 = false;
					EventOutcome eventOutcome = null;
					if (gameEvent.eventOutcomes.Length == 1)
					{
						eventOutcome = gameEvent.eventOutcomes[0];
						if (CheckConditions(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent))
						{
							flag6 = true;
							ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent);
						}
					}
					else
					{
						for (int j = 0; j < gameEvent.eventOutcomes.Length; j++)
						{
							eventOutcome = gameEvent.eventOutcomes[j];
							if (eventOutcome.logicalOp != 0 && chances.Count > 0)
							{
								int num3 = ModelUtils.IntRand(0, num2);
								for (int k = 0; k < chances.Count; k++)
								{
									EventOutcome eventOutcome2 = chances[k];
									num3 -= eventOutcome2.chance;
									if (num3 <= 0)
									{
										ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome2, gameEvent);
										chances.Clear();
										break;
									}
								}
							}
							if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.ALWAYS)
							{
								if (eventOutcome.diseaseCondition != null || eventOutcome.countryCondition != null || eventOutcome.localCondition != null)
								{
									UnityEngine.Debug.LogError(gameEvent.name + ": Cannot have DiseaseCondition/CountryContion or LocalCondition in an ELSE Outcome - ignoring.");
								}
								else
								{
									ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent);
								}
							}
							else if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.IF)
							{
								if (gameEvent.debug)
								{
									UnityEngine.Debug.Log(gameEvent.name + " IF CONDITION");
								}
								flag5 = true;
								flag6 = false;
								if (CheckConditions(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent))
								{
									if (gameEvent.debug)
									{
										UnityEngine.Debug.Log(gameEvent.name + " IF CONDITION MATCHED");
									}
									flag6 = true;
									ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent);
								}
							}
							else if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.ELSEIF)
							{
								if (!flag5)
								{
									UnityEngine.Debug.LogError(gameEvent.name + " No preceding IF - invalid ELSEIF");
								}
								else if (!flag6 && CheckConditions(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent))
								{
									flag6 = true;
									ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent);
								}
							}
							else if (eventOutcome.logicalOp == EventOutcome.ELogicalOp.ELSE)
							{
								if (flag6)
								{
									continue;
								}
								if (!flag5)
								{
									UnityEngine.Debug.LogError(gameEvent.name + " No preceding IF - invalid ELSE");
									continue;
								}
								if (eventOutcome.diseaseCondition != null || eventOutcome.countryCondition != null || eventOutcome.localCondition != null)
								{
									UnityEngine.Debug.LogError(gameEvent.name + ": Cannot have DiseaseCondition/CountryContion or LocalCondition in an ELSE Outcome - ignoring.");
								}
								ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent);
							}
							else
							{
								if (flag6)
								{
									continue;
								}
								if (eventOutcome.chance == 0)
								{
									UnityEngine.Debug.LogError(gameEvent.name + " Zero chance event found - skipping");
									continue;
								}
								if (gameEvent.debug)
								{
									UnityEngine.Debug.Log(gameEvent.name + " adding chance");
								}
								if (CheckConditions(disease, currentLocal, world, currentCountry, eventOutcome, gameEvent))
								{
									chances.Add(eventOutcome);
									num2 += eventOutcome.chance;
								}
							}
						}
						if (gameEvent.debug)
						{
							UnityEngine.Debug.Log(gameEvent.name + " chances: " + chances.Count);
						}
						if (chances.Count > 0)
						{
							int num4 = ModelUtils.IntRand(0, num2);
							for (int l = 0; l < chances.Count; l++)
							{
								EventOutcome eventOutcome3 = chances[l];
								num4 -= eventOutcome3.chance;
								if (num4 <= 0)
								{
									ApplyOutcome(disease, currentLocal, world, currentCountry, eventOutcome3, gameEvent);
									chances.Clear();
									break;
								}
							}
						}
					}
				}
				if (!world.firedEvents.ContainsKey(gameEvent.name))
				{
					world.firedEvents[gameEvent.name] = new Dictionary<int, int>();
				}
				if (!world.firedEvents[gameEvent.name].ContainsKey(disease.id))
				{
					world.firedEvents[gameEvent.name][disease.id] = 1;
				}
				else
				{
					IDictionary<int, int> dictionary;
					IDictionary<int, int> dictionary2 = (dictionary = world.firedEvents[gameEvent.name]);
					int id;
					int key = (id = disease.id);
					id = dictionary[id];
					dictionary2[key] = id + 1;
				}
				if (world.firedEvents[gameEvent.name][disease.id] >= gameEvent.limit)
				{
					gameEvent.finished = true;
				}
				if (gameEvent.resetRecentEventCounter)
				{
					disease.recentEventCounter = 0;
				}
			}
		}
	}

	public bool CheckConditions(Disease disease, LocalDisease localDisease, World world, Country country, EventOutcome oc, GameEvent ev, bool test = false)
	{
		if (oc.diseaseCondition != null && !CheckDiseaseCondition(world, oc.diseaseCondition, disease, test) && !test)
		{
			return false;
		}
		if (oc.countryCondition != null && CheckParameters(oc.countryCondition.parameterConditions, country, test) == 0.0 && !test)
		{
			return false;
		}
		if (oc.localCondition != null && CheckParameters(oc.localCondition.parameterConditions, localDisease, test) == 0.0 && !test)
		{
			return false;
		}
		return true;
	}

	public void ApplyOutcome(Disease disease, LocalDisease localDisease, World world, Country country, EventOutcome oc, GameEvent ev)
	{
		if (oc == null)
		{
			UnityEngine.Debug.Log("Outcome null " + ev.name);
			return;
		}
		bool flag = false;
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (!TutorialSystem.IsModuleSectionComplete("Free Play"))
			{
				diseaseTurn = world.DiseaseTurn;
			}
			flag = world.DiseaseTurn - diseaseTurn < 10;
		}
		if (oc.gameEndMessage != null)
		{
			disease.endMessageImage = oc.gameEndMessage.icon;
			disease.endMessageText = oc.gameEndMessage.text;
			disease.endMessageTitle = oc.gameEndMessage.title;
			World.instance.ShowGameEndMessage(disease);
		}
		if (oc.diseaseEffect != null && !flag)
		{
			if (!string.IsNullOrEmpty(oc.diseaseEffect.function))
			{
				Type typeFromHandle = typeof(Disease);
				MethodInfo method = typeFromHandle.GetMethod(oc.diseaseEffect.function);
				if (method != null)
				{
					if (method.IsDefined(typeof(GameEventFunction), inherit: false))
					{
						if (method.GetParameters().Length == 1)
						{
							method.Invoke(disease, new object[1] { country });
						}
						else
						{
							method.Invoke(disease, null);
						}
					}
					else
					{
						UnityEngine.Debug.LogError("method: " + oc.diseaseEffect.function + " was not marked as [GameEventFunction]");
					}
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find method: " + oc.diseaseEffect.function);
				}
			}
			if (oc.diseaseEffect.evolveRandomTech)
			{
				World.instance.EvolveRandomTech(disease, oc.diseaseEffect.randomTech, country);
			}
			if (oc.diseaseEffect.deEvolveRandomTech)
			{
				World.instance.DeEvolveRandomTech(disease);
			}
			ApplyParameterEffects(oc.diseaseEffect.parameterEffects, disease);
		}
		if (oc.localEffect != null && oc.localEffect.parameterEffects.Length > 0)
		{
			if (country == null)
			{
				currentCountry = (country = World.instance.countries[ModelUtils.IntRand(0, World.instance.countries.Count - 1)]);
				currentLocal = (localDisease = currentCountry.GetLocalDisease(disease));
			}
			if (localDisease == null)
			{
				currentLocal = (localDisease = currentCountry.GetLocalDisease(disease));
			}
			ApplyParameterEffects(oc.localEffect.parameterEffects, localDisease);
		}
		if (oc.countryEffect != null)
		{
			if (country == null)
			{
				currentCountry = (country = World.instance.countries[ModelUtils.IntRand(0, World.instance.countries.Count - 1)]);
				currentLocal = (localDisease = country.GetLocalDisease(disease));
			}
			if (oc.countryEffect.parameterEffects != null && oc.countryEffect.parameterEffects.Length > 0)
			{
				ApplyParameterEffects(oc.countryEffect.parameterEffects, country);
			}
			if (oc.countryEffect.apeLabStatus.HasValue)
			{
				if (disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
				{
					UnityEngine.Debug.Log(string.Concat("Event changed vampire lab state in: ", country.id, " from: ", country.apeLabStatus, " to: ", oc.countryEffect.apeLabStatus.Value));
				}
				country.ChangeApeLabStateF(oc.countryEffect.apeLabStatus.Value);
			}
		}
		if (oc.newsMessages != null)
		{
			if (CGameManager.IsMultiplayerGame || oc.visibility == EventOutcome.EEventNewsVisibility.Other)
			{
				EventOutcome.EEventNewsVisibility? visibility = oc.visibility;
				if (visibility.GetValueOrDefault() != 0 || !visibility.HasValue)
				{
					EventOutcome.EEventNewsVisibility? visibility2 = oc.visibility;
					if (visibility2.GetValueOrDefault() != EventOutcome.EEventNewsVisibility.Private || !visibility2.HasValue || disease != CNetworkManager.network.LocalPlayerInfo.disease)
					{
						EventOutcome.EEventNewsVisibility? visibility3 = oc.visibility;
						if (visibility3.GetValueOrDefault() != EventOutcome.EEventNewsVisibility.Other || !visibility3.HasValue || CGameManager.IsAIGame || disease != CNetworkManager.network.OpponentPlayerInfo.disease)
						{
							goto IL_054e;
						}
					}
				}
			}
			for (int i = 0; i < oc.newsMessages.Count; i++)
			{
				if ((oc.newsMessages[i].onlyIfNotNoticed && disease.diseaseNoticed) || string.IsNullOrEmpty(oc.newsMessages[i].text))
				{
					continue;
				}
				int p = 1;
				if (oc.newsPriorities != null)
				{
					if (oc.newsPriorities.Count > i)
					{
						p = oc.newsPriorities[i];
					}
					else if (oc.newsPriorities.Count > 0)
					{
						p = oc.newsPriorities[0];
					}
				}
				world.AddNewsItem(new IGame.NewsItem(oc.newsMessages[i], disease, country, p));
			}
		}
		goto IL_054e;
		IL_08c3:
		if (oc.achievement.HasValue && allowAchievement)
		{
			world.AddAchievement(oc.achievement.Value);
		}
		if (!oc.dynamicNewsItem || world.dynamicNews.Count <= 0)
		{
			return;
		}
		DynamicNewsItem dynamicNewsItem = world.dynamicNews[UnityEngine.Random.Range(0, world.dynamicNews.Count)];
		string text = dynamicNewsItem.title;
		string content = dynamicNewsItem.content;
		if (string.IsNullOrEmpty(text))
		{
			text = content;
		}
		if (!string.IsNullOrEmpty(text))
		{
			ParameterisedString parameterisedString = new ParameterisedString(text, "disease.name");
			parameterisedString.useLocalisation = false;
			world.AddNewsItem(new IGame.NewsItem(parameterisedString, disease, country, dynamicNewsItem.priority));
			if (dynamicNewsItem.popup && !string.IsNullOrEmpty(content) && !flag)
			{
				ParameterisedString parameterisedString2 = new ParameterisedString(content, "disease.name");
				parameterisedString2.useLocalisation = false;
				world.popupMessages.Add(new PopupMessage(dynamicNewsItem.icon, parameterisedString, CGameManager.GetDisplayDate(), parameterisedString2, disease, country));
			}
			disease.recentEventCounter = 0;
		}
		world.dynamicNews.Remove(dynamicNewsItem);
		world.dynamicNewsSeen.Add(dynamicNewsItem.id);
		return;
		IL_054e:
		if (oc.debugMessage != null)
		{
			UnityEngine.Debug.Log(oc.debugMessage);
		}
		if (oc.popupTitle != null && !string.IsNullOrEmpty(oc.popupTitle.text) && !flag)
		{
			if (CGameManager.IsMultiplayerGame || oc.visibility == EventOutcome.EEventNewsVisibility.Other)
			{
				EventOutcome.EEventNewsVisibility? visibility4 = oc.visibility;
				if (visibility4.GetValueOrDefault() != 0 || !visibility4.HasValue)
				{
					EventOutcome.EEventNewsVisibility? visibility5 = oc.visibility;
					if (visibility5.GetValueOrDefault() != EventOutcome.EEventNewsVisibility.Private || !visibility5.HasValue || disease != CNetworkManager.network.LocalPlayerInfo.disease)
					{
						EventOutcome.EEventNewsVisibility? visibility6 = oc.visibility;
						if (visibility6.GetValueOrDefault() != EventOutcome.EEventNewsVisibility.Other || !visibility6.HasValue || CGameManager.IsAIGame || disease != CNetworkManager.network.OpponentPlayerInfo.disease)
						{
							goto IL_08c3;
						}
					}
				}
			}
			List<Disease> list = new List<Disease>(World.instance.diseases);
			Country[] countries = new Country[1] { country };
			for (int j = 0; j < oc.popupTitle.parameters.Count; j++)
			{
				StringParameter stringParameter = oc.popupTitle.parameters[j];
				if (stringParameter.field == null)
				{
					continue;
				}
				string[] array = stringParameter.field.Split('.');
				if (array[0] == "disease" && array.Length == 2)
				{
					string[] array2 = new string[3]
					{
						array[0],
						null,
						array[1]
					};
					if (string.IsNullOrEmpty(stringParameter.reference))
					{
						array2[1] = disease.id.ToString();
					}
					else
					{
						array2[1] = diseaseMapReference[stringParameter.reference].id.ToString();
					}
					stringParameter.field = string.Join(".", array2);
				}
			}
			for (int k = 0; k < oc.popupMessage.parameters.Count; k++)
			{
				StringParameter stringParameter2 = oc.popupMessage.parameters[k];
				if (stringParameter2.field == null)
				{
					continue;
				}
				string[] array3 = stringParameter2.field.Split('.');
				if (array3[0] == "disease" && array3.Length == 2)
				{
					string[] array4 = new string[3]
					{
						array3[0],
						null,
						array3[1]
					};
					if (string.IsNullOrEmpty(stringParameter2.reference))
					{
						array4[1] = disease.id.ToString();
					}
					else
					{
						array4[1] = diseaseMapReference[stringParameter2.reference].id.ToString();
					}
					stringParameter2.field = string.Join(".", array4);
				}
			}
			List<PopupMessage> popupMessages = world.popupMessages;
			string popupIcon = oc.popupIcon;
			ParameterisedString popupTitle = oc.popupTitle;
			string displayDate = CGameManager.GetDisplayDate();
			ParameterisedString popupMessage = oc.popupMessage;
			Disease[] diseases = list.ToArray();
			int popupType2;
			if (oc.popupType.HasValue)
			{
				PopupMessage.PopupType? popupType = oc.popupType;
				popupType2 = (int)popupType.Value;
			}
			else
			{
				popupType2 = 0;
			}
			popupMessages.Add(new PopupMessage(popupIcon, popupTitle, displayDate, popupMessage, diseases, countries, (PopupMessage.PopupType)popupType2));
		}
		goto IL_08c3;
	}

	private double CheckParameters(ParameterCondition[] conditions, object ob, bool test, ParameterCondition.ECombinationOp parentOperation = ParameterCondition.ECombinationOp.NONE)
	{
		if (currentEvent.debug)
		{
			UnityEngine.Debug.Log(string.Concat("[", World.instance.DiseaseTurn, "/", World.instance.eventTurn, "] ", currentEvent.name, " EVALUATE: ", conditions.Length, " PARENT: ", parentOperation, " D: ", (currentDisease == null) ? "NULL" : currentDisease.name, " C: ", (currentCountry == null) ? "none" : currentCountry.id, " LD: ", (currentLocal == null) ? (-1) : currentLocal.diseaseID));
		}
		if (test && parentOperation == ParameterCondition.ECombinationOp.NONE)
		{
			_test_randomEncountered = false;
		}
		switch (parentOperation)
		{
		case ParameterCondition.ECombinationOp.GREATER_THAN:
		{
			if (conditions.Length != 2)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": CheckParameters had a GREATER_THAN with ", conditions, " conditions, needs exactly 2"));
				return 0.0;
			}
			double doubleOperand11 = GetDoubleOperand(conditions, ob, test, 0);
			double doubleOperand12 = GetDoubleOperand(conditions, ob, test, 1);
			return (doubleOperand11 > doubleOperand12) ? 1 : 0;
		}
		case ParameterCondition.ECombinationOp.LESS_THAN:
		{
			if (conditions.Length != 2)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": CheckParameters had a LESS_THAN with ", conditions, " conditions, needs exactly 2"));
				return 0.0;
			}
			double doubleOperand2 = GetDoubleOperand(conditions, ob, test, 0);
			double doubleOperand3 = GetDoubleOperand(conditions, ob, test, 1);
			return (doubleOperand2 < doubleOperand3) ? 1 : 0;
		}
		case ParameterCondition.ECombinationOp.LESS_THAN_OR_EQUAL:
		{
			if (conditions.Length != 2)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": CheckParameters had a LESS_THAN_OR_EQUAL with ", conditions, " conditions, needs exactly 2"));
				return 0.0;
			}
			double doubleOperand14 = GetDoubleOperand(conditions, ob, test, 0);
			double doubleOperand15 = GetDoubleOperand(conditions, ob, test, 1);
			return (doubleOperand14 <= doubleOperand15) ? 1 : 0;
		}
		case ParameterCondition.ECombinationOp.GREATER_THAN_OR_EQUAL:
		{
			if (conditions.Length != 2)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": CheckParameters had a GREATER_THAN_OR_EQUAL with ", conditions, " conditions, needs exactly 2"));
				return 0.0;
			}
			double doubleOperand4 = GetDoubleOperand(conditions, ob, test, 0);
			double doubleOperand5 = GetDoubleOperand(conditions, ob, test, 1);
			return (doubleOperand4 >= doubleOperand5) ? 1 : 0;
		}
		case ParameterCondition.ECombinationOp.EQUALS:
		{
			if (conditions.Length != 2)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": CheckParameters had a EQUALS with ", conditions, " conditions, needs exactly 2"));
				return 0.0;
			}
			double doubleOperand8 = GetDoubleOperand(conditions, ob, test, 0);
			double doubleOperand9 = GetDoubleOperand(conditions, ob, test, 1);
			return (doubleOperand8 == doubleOperand9) ? 1 : 0;
		}
		case ParameterCondition.ECombinationOp.NOT_EQUAL:
		{
			if (conditions.Length != 2)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": CheckParameters had a NOT_EQUAL with ", conditions, " conditions, needs exactly 2"));
				return 0.0;
			}
			double doubleOperand6 = GetDoubleOperand(conditions, ob, test, 0);
			double doubleOperand7 = GetDoubleOperand(conditions, ob, test, 1);
			return (doubleOperand6 != doubleOperand7) ? 1 : 0;
		}
		case ParameterCondition.ECombinationOp.PLUS:
		{
			double num = 0.0;
			for (int l = 0; l < conditions.Length; l++)
			{
				num += GetDoubleOperand(conditions, ob, test, l);
			}
			return num;
		}
		case ParameterCondition.ECombinationOp.MINUS:
		{
			double num6 = GetDoubleOperand(conditions, ob, test, 0);
			for (int num7 = 1; num7 < conditions.Length; num7++)
			{
				num6 -= GetDoubleOperand(conditions, ob, test, num7);
			}
			return num6;
		}
		case ParameterCondition.ECombinationOp.MULTIPLY:
		{
			double num3 = GetDoubleOperand(conditions, ob, test, 0);
			for (int n = 1; n < conditions.Length; n++)
			{
				num3 *= GetDoubleOperand(conditions, ob, test, n);
			}
			return num3;
		}
		case ParameterCondition.ECombinationOp.DIVIDE:
		{
			double num2 = GetDoubleOperand(conditions, ob, test, 0);
			for (int m = 1; m < conditions.Length; m++)
			{
				double doubleOperand = GetDoubleOperand(conditions, ob, test, m);
				if (doubleOperand == 0.0)
				{
					return 0.0;
				}
				num2 /= doubleOperand;
			}
			return num2;
		}
		case ParameterCondition.ECombinationOp.MIN:
		{
			double num8 = 0.0;
			for (int num9 = 0; num9 < conditions.Length; num9++)
			{
				double doubleOperand13 = GetDoubleOperand(conditions, ob, test, num9);
				if (doubleOperand13 < num8 || num9 == 0)
				{
					num8 = doubleOperand13;
				}
			}
			return num8;
		}
		case ParameterCondition.ECombinationOp.MAX:
		{
			double num4 = 0.0;
			for (int num5 = 0; num5 < conditions.Length; num5++)
			{
				double doubleOperand10 = GetDoubleOperand(conditions, ob, test, num5);
				if (doubleOperand10 > num4 || num5 == 0)
				{
					num4 = doubleOperand10;
				}
			}
			return num4;
		}
		default:
		{
			if (conditions == null)
			{
				return 1.0;
			}
			bool flag = false;
			for (int i = 0; i < conditions.Length; i++)
			{
				ParameterCondition parameterCondition = conditions[i];
				TryCacheLookupData(parameterCondition, ob);
				bool flag2 = false;
				if (parameterCondition.parameterConditions != null && parameterCondition.parameterConditions.Length > 0)
				{
					if (parameterCondition.mapOperation != 0)
					{
						if (parameterCondition.mapOperation == EMapOp.ALL || parameterCondition.mapOperation == EMapOp.ALL_OTHER)
						{
							bool flag3 = true;
							Disease disease = currentDisease;
							LocalDisease localDisease = currentLocal;
							for (int j = 0; j < World.instance.diseases.Count; j++)
							{
								currentDisease = World.instance.diseases[j];
								if (currentDisease != disease || parameterCondition.mapOperation != EMapOp.ALL_OTHER)
								{
									if (currentCountry != null)
									{
										currentLocal = currentCountry.GetLocalDisease(currentDisease);
									}
									object ob2 = currentCountry;
									if (ob is Disease)
									{
										ob2 = currentDisease;
									}
									if (ob is LocalDisease)
									{
										ob2 = currentLocal;
									}
									flag3 = flag3 && CheckParameters(parameterCondition.parameterConditions, ob2, test, parameterCondition.combinationOperation) != 0.0;
									if (!flag3)
									{
										break;
									}
								}
							}
							currentDisease = disease;
							currentLocal = localDisease;
							flag2 = flag3;
						}
						else if (parameterCondition.mapOperation == EMapOp.ANY_ONE || parameterCondition.mapOperation == EMapOp.ONE_OTHER)
						{
							bool flag4 = false;
							Disease disease2 = currentDisease;
							LocalDisease localDisease2 = currentLocal;
							for (int k = 0; k < World.instance.diseases.Count; k++)
							{
								int index = (k + World.instance.DiseaseTurn) % World.instance.diseases.Count;
								currentDisease = World.instance.diseases[index];
								if (currentDisease == disease2 && parameterCondition.mapOperation == EMapOp.ONE_OTHER)
								{
									continue;
								}
								if (currentCountry != null)
								{
									currentLocal = currentCountry.GetLocalDisease(currentDisease);
								}
								object ob3 = currentCountry;
								if (ob is Disease)
								{
									ob3 = currentDisease;
								}
								if (ob is LocalDisease)
								{
									ob3 = currentLocal;
								}
								if (CheckParameters(parameterCondition.parameterConditions, ob3, test, parameterCondition.combinationOperation) != 0.0)
								{
									if (!string.IsNullOrEmpty(parameterCondition.mapReference))
									{
										diseaseMapReference[parameterCondition.mapReference] = currentDisease;
									}
									flag4 = true;
									break;
								}
							}
							currentDisease = disease2;
							currentLocal = localDisease2;
							flag2 = flag4;
						}
					}
					else
					{
						flag2 = CheckParameters(parameterCondition.parameterConditions, ob, test, parameterCondition.combinationOperation) != 0.0;
					}
				}
				else
				{
					flag2 = ResolveCondition(parameterCondition, ob, test);
				}
				if (test && _test_randomEncountered)
				{
					_test_randomEncountered = false;
					flag2 = true;
				}
				if (parentOperation == ParameterCondition.ECombinationOp.NOT)
				{
					flag = !flag2;
					break;
				}
				if (i == 0)
				{
					flag = flag2;
				}
				else
				{
					switch (parentOperation)
					{
					case ParameterCondition.ECombinationOp.NONE:
					case ParameterCondition.ECombinationOp.AND:
						flag = flag && flag2;
						break;
					case ParameterCondition.ECombinationOp.OR:
						flag = flag || flag2;
						break;
					}
				}
				if ((flag && parentOperation == ParameterCondition.ECombinationOp.OR) || (!flag && (parentOperation == ParameterCondition.ECombinationOp.AND || parentOperation == ParameterCondition.ECombinationOp.NONE)))
				{
					break;
				}
			}
			return flag ? 1 : 0;
		}
		}
	}

	private double GetDoubleOperand(ParameterCondition[] conditions, object ob, bool test, int position)
	{
		double num = 0.0;
		ob = GetConditionTargetObject(conditions[position], ob);
		if (conditions[position].parameterConditions != null)
		{
			ParameterCondition parameterCondition = conditions[position];
			if (parameterCondition.sumOperation != 0)
			{
				if (currentEvent.debug)
				{
					UnityEngine.Debug.Log(currentEvent.name + " SUM OP: " + parameterCondition.sumOperation);
				}
				if (parameterCondition.sumOperation == EMapOp.ALL || parameterCondition.mapOperation == EMapOp.ALL_OTHER)
				{
					Disease disease = currentDisease;
					LocalDisease localDisease = currentLocal;
					ParameterCondition.ECombinationOp eCombinationOp = parameterCondition.combinationOperation;
					if (eCombinationOp == ParameterCondition.ECombinationOp.NONE)
					{
						eCombinationOp = ParameterCondition.ECombinationOp.PLUS;
					}
					for (int i = 0; i < World.instance.diseases.Count; i++)
					{
						currentDisease = World.instance.diseases[i];
						if (currentDisease != disease || parameterCondition.mapOperation != EMapOp.ALL_OTHER)
						{
							if (currentCountry != null)
							{
								currentLocal = currentCountry.GetLocalDisease(currentDisease);
							}
							object ob2 = currentCountry;
							if (ob is Disease)
							{
								ob2 = currentDisease;
							}
							if (ob is LocalDisease)
							{
								ob2 = currentLocal;
							}
							num += CheckParameters(parameterCondition.parameterConditions, ob2, test, eCombinationOp);
						}
					}
					if (currentEvent.debug)
					{
						UnityEngine.Debug.Log(currentEvent.name + " - SUM ALL: " + num);
					}
					currentDisease = disease;
					currentLocal = localDisease;
				}
				else if (parameterCondition.sumOperation == EMapOp.ANY_ONE || parameterCondition.sumOperation == EMapOp.ONE_OTHER)
				{
					Disease disease2 = currentDisease;
					LocalDisease localDisease2 = currentLocal;
					ParameterCondition.ECombinationOp eCombinationOp2 = parameterCondition.combinationOperation;
					if (eCombinationOp2 == ParameterCondition.ECombinationOp.NONE)
					{
						eCombinationOp2 = ParameterCondition.ECombinationOp.PLUS;
					}
					for (int j = 0; j < World.instance.diseases.Count; j++)
					{
						int index = (j + World.instance.DiseaseTurn) % World.instance.diseases.Count;
						currentDisease = World.instance.diseases[index];
						if (currentDisease != disease2 || parameterCondition.mapOperation != EMapOp.ONE_OTHER)
						{
							if (currentCountry != null)
							{
								currentLocal = currentCountry.GetLocalDisease(currentDisease);
							}
							object ob3 = currentCountry;
							if (ob is Disease)
							{
								ob3 = currentDisease;
							}
							if (ob is LocalDisease)
							{
								ob3 = currentLocal;
							}
							num = CheckParameters(parameterCondition.parameterConditions, ob3, test, eCombinationOp2);
							if (!string.IsNullOrEmpty(parameterCondition.mapReference))
							{
								diseaseMapReference[parameterCondition.mapReference] = currentDisease;
								UnityEngine.Debug.Log("TARGET FOR: " + parameterCondition.mapReference + " is " + currentDisease.name);
							}
							break;
						}
					}
					if (currentEvent.debug)
					{
						UnityEngine.Debug.Log(currentEvent.name + " - SUM ONE: " + num);
					}
					currentDisease = disease2;
					currentLocal = localDisease2;
				}
			}
			else
			{
				num = CheckParameters(conditions[position].parameterConditions, ob, test, conditions[position].combinationOperation);
			}
		}
		else if (conditions[position].arguments != null)
		{
			if (conditions[position].arguments.Length > 1)
			{
				UnityEngine.Debug.LogWarning(string.Concat(currentEvent.name, " has multiple arguments inside a parameter condition - only first is used: ", conditions[position].arguments[0], " CONDITION: ", position));
			}
			double num2 = 0.0;
			BaseArgument baseArgument = conditions[position].arguments[0];
			if (baseArgument.GetType() == typeof(RandomVal))
			{
				RandomVal r = baseArgument as RandomVal;
				_test_randomEncountered = true;
				num2 = Convert.ToDouble(GetRandom(r));
			}
			else if (baseArgument.GetType() == typeof(FieldVal))
			{
				Disease disease3 = currentDisease;
				LocalDisease localDisease3 = currentLocal;
				FieldVal fieldVal = (FieldVal)baseArgument;
				if (!string.IsNullOrEmpty(fieldVal.reference))
				{
					currentDisease = diseaseMapReference[fieldVal.reference];
					if (currentCountry != null)
					{
						currentLocal = currentCountry.GetLocalDisease(currentDisease);
					}
				}
				if (fieldVal.target == EReflectionTarget.COUNTRY)
				{
					ob = currentCountry;
				}
				else if (fieldVal.target == EReflectionTarget.DISEASE)
				{
					ob = currentDisease;
				}
				else if (fieldVal.target == EReflectionTarget.LOCALDISEASE)
				{
					ob = currentLocal;
				}
				else if (currentDisease != disease3)
				{
					if (ob is Disease)
					{
						ob = currentDisease;
					}
					if (ob is LocalDisease)
					{
						ob = currentLocal;
					}
				}
				num2 = Convert.ToDouble(GetOtherField(conditions[position].field, ob, typeof(double)));
				currentDisease = disease3;
				currentLocal = localDisease3;
			}
			else if (baseArgument.GetType() == typeof(LiteralVal))
			{
				num2 = CustomDoubleParse((baseArgument as LiteralVal).val);
			}
			else if (baseArgument.GetType() == typeof(TechVal))
			{
				TechVal techVal = baseArgument as TechVal;
				num2 = ((currentDisease.IsTechEvolved(techVal.techID) != techVal.triggered) ? 0.0 : 1.0);
			}
			num = num2;
		}
		else
		{
			UnityEngine.Debug.Log("GetDoubleOperand - failed to parse argument");
		}
		return num;
	}

	private double CustomDoubleParse(string input)
	{
		double num = 0.0;
		int num2 = input.Length;
		bool flag = false;
		bool flag2 = input[0] == '-';
		for (int i = (flag2 ? 1 : 0); i < input.Length; i++)
		{
			char c = input[i];
			switch (c)
			{
			case ',':
			case '.':
				if (flag)
				{
					return double.NaN;
				}
				num2 = i + 1;
				flag = true;
				break;
			default:
				return double.NaN;
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				num = num * 10.0 + (double)(c - 48);
				break;
			}
		}
		return (double)((!flag2) ? 1 : (-1)) * num / CustomPow(10, input.Length - num2);
	}

	private double CustomPow(int num, int exp)
	{
		double num2 = 1.0;
		while (exp > 0)
		{
			if (exp % 2 == 1)
			{
				num2 *= (double)num;
			}
			exp >>= 1;
			num *= num;
		}
		return num2;
	}

	private object GetConditionTargetObject(ParameterCondition cond, object ob)
	{
		if (cond.target == EReflectionTarget.COUNTRY)
		{
			if (currentCountry == null)
			{
				UnityEngine.Debug.LogError("Error in " + currentEvent.name + " - tried to target COUNTRY somewhere we have no country...");
				return false;
			}
			ob = currentCountry;
		}
		else if (cond.target == EReflectionTarget.DISEASE)
		{
			if (currentDisease == null)
			{
				UnityEngine.Debug.LogError("Error in " + currentEvent.name + " - tried to target DISEASE somewhere we have no disease...");
				return false;
			}
			ob = currentDisease;
		}
		else if (cond.target == EReflectionTarget.LOCALDISEASE)
		{
			if (currentLocal == null)
			{
				UnityEngine.Debug.LogError("Error in " + currentEvent.name + " - tried to target LOCAL somewhere we have no local disease...");
				return false;
			}
			ob = currentLocal;
		}
		return ob;
	}

	private bool ResolveCondition(ParameterCondition cond, object ob, bool test)
	{
		Type type = null;
		ob = GetConditionTargetObject(cond, ob);
		if (cond.techTrigger != null)
		{
			return cond.techTrigger.triggered == currentDisease.techEvolved.Contains(cond.techTrigger.techID);
		}
		IDictionary<int, int> value;
		int value2;
		if (cond.eventTrigger != null)
		{
			return cond.eventTrigger.triggered == (World.instance.firedEvents.TryGetValue(cond.eventTrigger.eventID, out value) && value.TryGetValue(currentDisease.id, out value2));
		}
		object obj;
		if (cond.fieldInfo == null)
		{
			if (cond.propInfo == null)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " CONDITION: ", ob, " does not have field named: ", cond.fieldName));
				return false;
			}
			type = cond.propInfo.PropertyType;
			obj = cond.propInfo.GetValue(ob, null);
		}
		else
		{
			type = cond.fieldInfo.FieldType;
			obj = cond.fieldInfo.GetValue(ob);
		}
		if (obj == null)
		{
			if (type != typeof(string))
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " field: ", cond.fieldInfo, " prop: ", cond.propInfo, " on ", ob, " is null"));
				return false;
			}
			obj = string.Empty;
		}
		IComparable comparable = obj as IComparable;
		bool flag = false;
		IComparable comparable2 = null;
		try
		{
			comparable2 = ((cond.random != null) ? (GetRandom(cond.random) as IComparable) : ((cond.field != null) ? (GetOtherField(cond.field, ob, type) as IComparable) : ((cond.targetOb != null) ? cond.targetOb : (cond.targetOb = ((!type.IsEnum) ? (Convert.ChangeType(cond.val, type) as IComparable) : (Enum.Parse(type, cond.val) as IComparable))))));
			switch (cond.comparison)
			{
			case ParameterCondition.EComparison.NOT_EQUAL:
				flag = comparable.CompareTo(comparable2) != 0;
				break;
			case ParameterCondition.EComparison.EQUALS:
				flag = comparable.CompareTo(comparable2) == 0;
				break;
			case ParameterCondition.EComparison.LESS_THAN:
				flag = comparable.CompareTo(comparable2) < 0;
				break;
			case ParameterCondition.EComparison.LESS_THAN_OR_EQUAL:
				flag = comparable.CompareTo(comparable2) <= 0;
				break;
			case ParameterCondition.EComparison.GREATER_THAN:
				flag = comparable.CompareTo(comparable2) > 0;
				break;
			case ParameterCondition.EComparison.GREATER_THAN_OR_EQUAL:
				flag = comparable.CompareTo(comparable2) >= 0;
				break;
			default:
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " effect on ", ob, " field: ", cond.fieldName, ": Unsupported comparison: ", cond.comparison));
				break;
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " - Error comparing ", cond.fieldName, " on ", ob.GetType(), " to '", cond.val, "' ", comparable, " ", cond.comparison, " ", comparable2, "\n", ex));
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	private static void TryCacheLookupData(ParameterCondition cond, object ob)
	{
		if (string.IsNullOrEmpty(cond.fieldName))
		{
			return;
		}
		Type type = cond.target switch
		{
			EReflectionTarget.DISEASE => typeof(Disease), 
			EReflectionTarget.COUNTRY => typeof(Country), 
			EReflectionTarget.LOCALDISEASE => typeof(LocalDisease), 
			_ => ob.GetType(), 
		};
		if (cond.fieldInfo == null && cond.propInfo == null)
		{
			cond.fieldInfo = type.GetField(cond.fieldName);
			if (cond.fieldInfo == null)
			{
				cond.propInfo = type.GetProperty(cond.fieldName);
			}
		}
	}

	private object GetTarget(EReflectionTarget targetType, object ob)
	{
		return targetType switch
		{
			EReflectionTarget.COUNTRY => currentCountry, 
			EReflectionTarget.DISEASE => currentDisease, 
			EReflectionTarget.LOCALDISEASE => currentLocal, 
			_ => ob, 
		};
	}

	private void ApplyParameterEffects(ParameterEffect[] effects, object ob)
	{
		if (effects == null)
		{
			return;
		}
		foreach (ParameterEffect parameterEffect in effects)
		{
			Disease disease = currentDisease;
			LocalDisease localDisease = currentLocal;
			if (!string.IsNullOrEmpty(parameterEffect.mapReference))
			{
				currentDisease = diseaseMapReference[parameterEffect.mapReference];
				if (currentCountry != null)
				{
					currentLocal = currentCountry.GetLocalDisease(currentDisease);
				}
				if (ob == disease)
				{
					ob = currentDisease;
				}
				if (ob == localDisease)
				{
					ob = currentLocal;
				}
			}
			if (parameterEffect.effects != null && parameterEffect.effects.Length > 0)
			{
				if (parameterEffect.mapOperation != 0)
				{
					Disease disease2 = currentDisease;
					for (int j = 0; j < World.instance.diseases.Count; j++)
					{
						Disease disease3 = World.instance.diseases[(j + World.instance.DiseaseTurn) % World.instance.diseases.Count];
						if (disease3 == disease2 && (parameterEffect.mapOperation == EMapOp.ALL_OTHER || parameterEffect.mapOperation == EMapOp.ONE_OTHER))
						{
							continue;
						}
						currentDisease = disease3;
						if (currentCountry != null)
						{
							currentLocal = currentCountry.GetLocalDisease(currentDisease);
						}
						if (ob is Disease)
						{
							ob = currentDisease;
						}
						if (ob is LocalDisease)
						{
							ob = currentLocal;
						}
						if (parameterEffect.parameters == null || parameterEffect.parameters.Length < 1 || CheckParameters(parameterEffect.parameters, ob, test: false) != 0.0)
						{
							ApplyParameterEffects(parameterEffect.effects, ob);
							if (parameterEffect.mapOperation == EMapOp.ANY_ONE || parameterEffect.mapOperation == EMapOp.ONE_OTHER)
							{
								break;
							}
						}
					}
				}
				else
				{
					ApplyParameterEffects(parameterEffect.effects, ob);
				}
			}
			else
			{
				object target = GetTarget(parameterEffect.target, ob);
				if (target == null)
				{
					UnityEngine.Debug.LogError(string.Concat(currentEvent.name, ": Unable to retrieve: ", parameterEffect.target, " - ob: ", ob, " to apply effect to ", parameterEffect.fieldName));
					continue;
				}
				Type type = target.GetType();
				FieldInfo fieldInfo = parameterEffect.fieldInfo;
				PropertyInfo propertyInfo = parameterEffect.propInfo;
				Type type2 = null;
				if (parameterEffect.popFrom.HasValue && parameterEffect.popTo.HasValue)
				{
					if (!(target is LocalDisease))
					{
						UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " EFFECT: ", target, " is not a local disease, cannot affect populations"));
						continue;
					}
					type2 = typeof(double);
				}
				else
				{
					if (fieldInfo == null && propertyInfo == null)
					{
						fieldInfo = type.GetField(parameterEffect.fieldName);
						if (fieldInfo == null)
						{
							propertyInfo = type.GetProperty(parameterEffect.fieldName);
							if (propertyInfo == null)
							{
								UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " EFFECT: ", target, " does not have field named: ", parameterEffect.fieldName));
								continue;
							}
							parameterEffect.propInfo = propertyInfo;
						}
						else
						{
							parameterEffect.fieldInfo = fieldInfo;
						}
					}
					if (fieldInfo != null)
					{
						type2 = fieldInfo.FieldType;
					}
					if (propertyInfo != null)
					{
						type2 = propertyInfo.PropertyType;
					}
				}
				object obj = parameterEffect.val;
				try
				{
					if (parameterEffect.parameters != null)
					{
						obj = GetDoubleOperand(parameterEffect.parameters, target, test: false, 0);
					}
					else if (parameterEffect.field != null)
					{
						obj = GetOtherField(parameterEffect.field, target, type2);
					}
					else if (parameterEffect.random != null)
					{
						obj = GetRandom(parameterEffect.random);
					}
					if (parameterEffect.popFrom.HasValue && parameterEffect.popTo.HasValue)
					{
						Country country = ((LocalDisease)ob).country;
						Disease disease4 = ((LocalDisease)ob).disease;
						double number = (double)Convert.ChangeType(obj, typeof(double));
						country.TransferPopulation(number, parameterEffect.popFrom.Value, disease4, parameterEffect.popTo.Value, 0.0);
					}
					else if (parameterEffect.op == ParameterEffect.EOperator.SET)
					{
						if (type2.IsEnum)
						{
							if (propertyInfo != null)
							{
								propertyInfo.SetValue(target, Enum.Parse(type2, obj.ToString()) as IComparable, null);
							}
							else
							{
								fieldInfo.SetValue(target, Enum.Parse(type2, obj.ToString()));
							}
						}
						else
						{
							try
							{
								if (propertyInfo != null)
								{
									propertyInfo.SetValue(target, Convert.ChangeType(obj, type2), null);
								}
								else
								{
									fieldInfo.SetValue(target, Convert.ChangeType(obj, type2));
								}
							}
							catch (Exception)
							{
								int num = (DataImporter.ParseBool(obj.ToString()) ? 1 : 0);
								if (propertyInfo != null)
								{
									propertyInfo.SetValue(target, Convert.ChangeType(num, type2), null);
								}
								else
								{
									fieldInfo.SetValue(target, Convert.ChangeType(num, type2));
								}
							}
						}
					}
					else if (propertyInfo != null)
					{
						propertyInfo.SetValue(target, ApplyOperation(propertyInfo.GetValue(target, null), parameterEffect.op, obj, type2), null);
					}
					else
					{
						fieldInfo.SetValue(target, ApplyOperation(fieldInfo.GetValue(target), parameterEffect.op, obj, type2));
					}
				}
				catch (Exception ex2)
				{
					UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " - Error setting '", parameterEffect.fieldName, "' ", fieldInfo, "/", propertyInfo, " on ", target, " to '", obj, "'\n", ex2));
				}
			}
			currentDisease = disease;
			currentLocal = localDisease;
		}
	}

	private object GetRandom(RandomVal r)
	{
		_test_randomEncountered = true;
		if (r.isFloat)
		{
			return ModelUtils.FloatRand(r.min, r.max);
		}
		return ModelUtils.IntRand((int)r.min, (int)r.max);
	}

	private object GetOtherField(FieldVal field, object ob, Type outputType)
	{
		if (field.target == EReflectionTarget.DISEASE)
		{
			ob = currentDisease;
		}
		else if (field.target == EReflectionTarget.LOCALDISEASE)
		{
			ob = currentLocal;
		}
		else if (field.target == EReflectionTarget.COUNTRY)
		{
			ob = currentCountry;
		}
		Type type = ob.GetType();
		if (field.fieldInfo == null && field.propInfo == null)
		{
			field.fieldInfo = type.GetField(field.fieldName);
		}
		object obj = null;
		if (field.fieldInfo == null)
		{
			if (field.propInfo == null)
			{
				field.propInfo = type.GetProperty(field.fieldName);
			}
			if (field.propInfo == null)
			{
				UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " comparison field ", field.fieldName, " on ", ob, " not found"));
				return null;
			}
			obj = field.propInfo.GetValue(ob, null);
		}
		else
		{
			obj = field.fieldInfo.GetValue(ob);
		}
		if (obj == null)
		{
			UnityEngine.Debug.LogError(string.Concat(currentEvent.name, " Comparison field value for ", field.fieldName, " on ", ob, " is null"));
		}
		if (field.val == null)
		{
			if (field.randoms.Count > 0)
			{
				for (int i = 0; i < field.randoms.Count; i++)
				{
					obj = ApplyOperation(obj, field.op, GetRandom(field.randoms[i]), outputType);
				}
			}
			if (field.fields.Count > 0)
			{
				for (int j = 0; j < field.fields.Count; j++)
				{
					obj = ApplyOperation(obj, field.op, GetOtherField(field.fields[j], ob, outputType), outputType);
				}
			}
			return obj;
		}
		if (field.op == ParameterEffect.EOperator.SET)
		{
			UnityEngine.Debug.LogError(currentEvent.name + " Cannot use SET on a comparison field: " + field.fieldName);
			return null;
		}
		return ApplyOperation(obj, field.op, field.val, outputType);
	}

	private object ApplyOperation(object startVal, ParameterEffect.EOperator op, object changeVal, Type outputFieldType)
	{
		if (outputFieldType == typeof(int))
		{
			int num = (int)Convert.ChangeType(changeVal, typeof(int));
			int num2 = (int)startVal;
			switch (op)
			{
			case ParameterEffect.EOperator.DIVIDED_BY:
				num2 = ((num != 0) ? (num2 / num) : 0);
				break;
			case ParameterEffect.EOperator.MINUS:
				num2 -= num;
				break;
			case ParameterEffect.EOperator.PLUS:
				num2 += num;
				break;
			case ParameterEffect.EOperator.TIMES:
				num2 *= num;
				break;
			default:
				UnityEngine.Debug.LogError("Unsupported operator: " + op);
				break;
			}
			return num2;
		}
		if (outputFieldType == typeof(float))
		{
			float num3 = (float)Convert.ChangeType(changeVal, typeof(float));
			float num4 = (float)Convert.ChangeType(startVal, typeof(float));
			switch (op)
			{
			case ParameterEffect.EOperator.DIVIDED_BY:
				num4 = ((num3 == 0f) ? 0f : (num4 / num3));
				break;
			case ParameterEffect.EOperator.MINUS:
				num4 -= num3;
				break;
			case ParameterEffect.EOperator.PLUS:
				num4 += num3;
				break;
			case ParameterEffect.EOperator.TIMES:
				num4 *= num3;
				break;
			default:
				UnityEngine.Debug.LogError("Unsupported operator: " + op);
				break;
			}
			return num4;
		}
		if (outputFieldType == typeof(double))
		{
			double num5 = (double)Convert.ChangeType(changeVal, typeof(double));
			double num6 = (double)Convert.ChangeType(startVal, typeof(double));
			switch (op)
			{
			case ParameterEffect.EOperator.DIVIDED_BY:
				num6 = ((num5 == 0.0) ? 0.0 : (num6 / num5));
				break;
			case ParameterEffect.EOperator.MINUS:
				num6 -= num5;
				break;
			case ParameterEffect.EOperator.PLUS:
				num6 += num5;
				break;
			case ParameterEffect.EOperator.TIMES:
				num6 *= num5;
				break;
			default:
				UnityEngine.Debug.LogError("Unsupported operator: " + op);
				break;
			}
			return num6;
		}
		if (outputFieldType == typeof(long))
		{
			double num7 = (double)Convert.ChangeType(changeVal, typeof(double));
			long num8 = (long)startVal;
			switch (op)
			{
			case ParameterEffect.EOperator.DIVIDED_BY:
				num8 = ((num7 == 0.0) ? 0 : ((long)((double)num8 / num7)));
				break;
			case ParameterEffect.EOperator.MINUS:
				num8 = (long)((double)num8 - num7);
				break;
			case ParameterEffect.EOperator.PLUS:
				num8 = (long)((double)num8 + num7);
				break;
			case ParameterEffect.EOperator.TIMES:
				num8 = (long)((double)num8 * num7);
				break;
			default:
				UnityEngine.Debug.LogError("Unsupported operator: " + op);
				break;
			}
			return num8;
		}
		UnityEngine.Debug.LogError(string.Concat("Unable to use: ", op, " on variable of type: ", outputFieldType));
		return null;
	}

	private bool CheckDiseaseCondition(World world, DiseaseCondition diseaseCondition, Disease disease, bool test)
	{
		bool flag = true;
		if (diseaseCondition.preemptiveTech != null && diseaseCondition.preemptiveTech.Length > 0)
		{
			Technology technology = disease.SelectRandomTech(diseaseCondition.preemptiveTech);
			if (technology != null)
			{
				disease.preemptiveTech = technology.id;
				disease.preemptiveName = technology.name;
			}
		}
		if (diseaseCondition.eventsFired != null)
		{
			if (diseaseCondition.anyEventFired)
			{
				flag = false;
				for (int i = 0; i < diseaseCondition.eventsFired.Length; i++)
				{
					string key = diseaseCondition.eventsFired[i];
					if (eventList.ContainsKey(key) && world.firedEvents.ContainsKey(key) && world.firedEvents[key].ContainsKey(disease.id))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
				}
			}
			else
			{
				for (int j = 0; j < diseaseCondition.eventsFired.Length; j++)
				{
					string key2 = diseaseCondition.eventsFired[j];
					if (eventList.ContainsKey(key2) && !eventList[key2].finished && (!world.firedEvents.ContainsKey(key2) || !world.firedEvents[key2].ContainsKey(disease.id)))
					{
						flag = false;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			return flag;
		}
		if (diseaseCondition.eventsNotFired != null)
		{
			for (int k = 0; k < diseaseCondition.eventsNotFired.Length; k++)
			{
				string key3 = diseaseCondition.eventsNotFired[k];
				if (eventList.ContainsKey(key3) && world.firedEvents.ContainsKey(key3) && world.firedEvents[key3].ContainsKey(disease.id))
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			return flag;
		}
		if (diseaseCondition.techNotResearched != null)
		{
			try
			{
				for (int l = 0; l < diseaseCondition.techNotResearched.Length; l++)
				{
					string text = diseaseCondition.techNotResearched[l];
					if (text == "disease.preemptiveTech")
					{
						text = disease.preemptiveTech;
					}
					if (disease.IsTechEvolved(text))
					{
						flag = false;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("Error evaluating techNotRexearched in " + currentEvent.name + "\n" + ex);
			}
		}
		if (!flag)
		{
			return flag;
		}
		if (diseaseCondition.techResearched != null)
		{
			if (diseaseCondition.techResearched.Length == 0)
			{
				if (disease.techEvolved.Count > 0)
				{
					flag = false;
				}
			}
			else if (diseaseCondition.anyTechResearched)
			{
				flag = false;
				for (int m = 0; m < diseaseCondition.techResearched.Length; m++)
				{
					string id = diseaseCondition.techResearched[m];
					if (disease.IsTechEvolved(id))
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				for (int n = 0; n < diseaseCondition.techResearched.Length; n++)
				{
					string text2 = diseaseCondition.techResearched[n];
					if (text2 == "disease.preemptiveTech")
					{
						text2 = disease.preemptiveTech;
					}
					if (!disease.IsTechEvolved(text2))
					{
						flag = false;
						break;
					}
				}
			}
		}
		if (!flag)
		{
			return flag;
		}
		if (diseaseCondition.parameterConditions != null && diseaseCondition.parameterConditions.Length > 0)
		{
			flag = CheckParameters(diseaseCondition.parameterConditions, disease, test) != 0.0;
		}
		if (!flag)
		{
			return flag;
		}
		if (diseaseCondition.randomRoll > 0 && diseaseCondition.randomChance > 0 && ModelUtils.IntRand(0, diseaseCondition.randomRoll) >= diseaseCondition.randomChance)
		{
			flag = false;
		}
		return flag;
	}
}
[XmlRoot("Data")]
