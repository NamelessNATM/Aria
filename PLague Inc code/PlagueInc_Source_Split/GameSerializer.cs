// Extracted from Monolith
public class GameSerializer
{
	private const string SERIALIZE_VERSION = "0.1.1";

	public static void LoadGame(string str, World w, ReplayData replay, IGame.GameHistory gameHistory, List<Gene> availableGenes, ref List<Vehicle> vehicles, out int previousGameTime, out int initialGameSeed)
	{
		str = CUtils.Unzip(CUtils.Base64DecodeBytes(str));
		string[] array = str.Split('\n');
		previousGameTime = 0;
		initialGameSeed = 0;
		if (!array[0].StartsWith("version:") || array[0].Substring(8) != "0.1.1")
		{
			UnityEngine.Debug.LogError("Could not load game, version does not match: " + array[0] + " vs 0.1.1");
			return;
		}
		Type type = null;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		string encoded = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].StartsWith("world:"))
			{
				type = null;
				UnserializeWorld(w, array[i].Substring(6));
			}
			else if (array[i].StartsWith("bonus:"))
			{
				type = null;
				BonusIcon.ResetCounter(int.Parse(array[i].Substring(6)));
			}
			else if (array[i].StartsWith("gameTime:"))
			{
				type = null;
				previousGameTime = int.Parse(array[i].Substring(9));
			}
			else if (array[i].StartsWith("initialGameSeed:"))
			{
				type = null;
				initialGameSeed = int.Parse(array[i].Substring(16));
			}
			else if (array[i].StartsWith("vehicle:"))
			{
				type = null;
				Vehicle.ResetCounter(int.Parse(array[i].Substring(8)));
			}
			else if (array[i].StartsWith("replay:"))
			{
				if (replay != null)
				{
					UnserializeReplay(replay, array[i].Substring(7));
				}
				type = null;
			}
			else if (array[i].StartsWith("historystats:"))
			{
				UnserializeStatsHistory(gameHistory.GameStats, array[i].Substring(13));
				type = null;
			}
			else if (array[i].StartsWith("historynews:"))
			{
				encoded = array[i].Substring(12);
				type = null;
			}
			else if (array[i].StartsWith("countries:"))
			{
				type = typeof(Country);
			}
			else if (array[i].StartsWith("vehicles:"))
			{
				type = typeof(Vehicle);
			}
			else if (array[i].StartsWith("diseases:"))
			{
				type = typeof(Disease);
			}
			else if (array[i].StartsWith("local:"))
			{
				type = typeof(LocalDisease);
			}
			else if (array[i].StartsWith("vampire:"))
			{
				type = null;
				Vampire.ResetCounter(int.Parse(array[i].Substring(8)));
			}
			else if (type == typeof(Country))
			{
				list3.Add(array[i]);
			}
			else if (type == typeof(Disease))
			{
				list.Add(array[i]);
			}
			else if (type == typeof(LocalDisease))
			{
				list2.Add(array[i]);
			}
			else if (type == typeof(Vehicle))
			{
				list4.Add(array[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			UnserializeDisease(w, list[j], availableGenes);
		}
		for (int k = 0; k < list3.Count; k++)
		{
			UnserializeCountry(w, list3[k]);
		}
		for (int l = 0; l < list2.Count; l++)
		{
			UnserializeLocalDisease(w, list2[l]);
		}
		foreach (string item in list4)
		{
			Vehicle vehicle = UnserializeVehicle(w, item);
			UnityEngine.Debug.Log(string.Concat("UNSERIALIZED: ", vehicle.id, " - ", vehicle.type, " sub: ", vehicle.subType));
			vehicles.Add(vehicle);
		}
		UnserializeNewsHistory(gameHistory.NewsStories, encoded);
	}

	public static string Save(IGame game, World world, IGame.GameHistory history, int timeElapsed, bool networking)
	{
		Country[] array = world.countries.ToArray();
		Disease[] array2 = world.diseases.ToArray();
		LocalDisease[] array3 = new LocalDisease[array.Length * array2.Length];
		int num = 0;
		for (int i = 0; i < array2.Length; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				array3[num++] = array2[i].GetLocalDisease(array[j]);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("version:").Append("0.1.1");
		stringBuilder.Append("\nworld:").Append(SerializeWorld(world, networking));
		stringBuilder.Append("\nbonus:").Append(BonusIcon.GetCounter());
		stringBuilder.Append("\nvehicle:").Append(Vehicle.GetCounter());
		stringBuilder.Append("\nvampire:").Append(Vampire.GetCounter());
		stringBuilder.Append("\ncountries:").Append(array.Length);
		for (int k = 0; k < array.Length; k++)
		{
			stringBuilder.Append("\n").Append(array[k].id).Append(":")
				.Append(SerializeCountry(array[k], networking));
		}
		if (game != null)
		{
			List<Vehicle> list = game.ActiveVehicles.FindAll((Vehicle vehicle) => vehicle.subType == Vehicle.EVehicleSubType.ApeHorde || vehicle.subType == Vehicle.EVehicleSubType.VampireHordeFast || vehicle.subType == Vehicle.EVehicleSubType.VampireHordeSlow || vehicle.subType == Vehicle.EVehicleSubType.ApeHordeNoColony || vehicle.type == Vehicle.EVehicleType.Drone || vehicle.type == Vehicle.EVehicleType.TargetingDrone);
			if (list.Count > 0)
			{
				stringBuilder.Append("\nvehicles:").Append(list.Count);
				foreach (Vehicle item in list)
				{
					stringBuilder.Append("\n").Append(item.id).Append(":")
						.Append(SerializeVehicle(item));
				}
			}
		}
		stringBuilder.Append("\ndiseases:").Append(array2.Length);
		for (int l = 0; l < array2.Length; l++)
		{
			stringBuilder.Append("\n").Append(array2[l].id).Append(":")
				.Append(SerializeDisease(array2[l], networking));
		}
		stringBuilder.Append("\nlocal:").Append(array3.Length);
		for (int m = 0; m < array3.Length; m++)
		{
			stringBuilder.Append("\n").Append(array3[m].disease.id).Append("/")
				.Append(array3[m].country.id)
				.Append(":")
				.Append(SerializeLocalDisease(array3[m], networking));
		}
		stringBuilder.Append("\nhistorystats:").Append(SerializeStatsHistory(history.GameStats));
		stringBuilder.Append("\nhistorynews:").Append(SerializeNewsHistory(history.NewsStories));
		stringBuilder.Append("\ngameTime:").Append(timeElapsed);
		stringBuilder.Append("\ninitialSeed:").Append(game.initialGameSeed);
		return CUtils.Base64Encode(CUtils.Zip(stringBuilder.ToString()));
	}

	private static string SerializeVehicle(Vehicle vehicle)
	{
		StringBuilder stringBuilder = SerializeBase(vehicle);
		if (vehicle.actingDisease != null)
		{
			stringBuilder.Append("disease_acting_id:");
			stringBuilder.Append(vehicle.actingDisease.id);
			stringBuilder.Append("\n");
		}
		if (vehicle.source != null)
		{
			stringBuilder.Append("source_country_id:");
			stringBuilder.Append(vehicle.source.id);
			stringBuilder.Append("\n");
		}
		if (vehicle.destination != null)
		{
			stringBuilder.Append("destination_country_id:");
			stringBuilder.Append(vehicle.destination.id);
			stringBuilder.Append("\n");
		}
		if (vehicle.currentCountry != null)
		{
			stringBuilder.Append("current_country_id:");
			stringBuilder.Append(vehicle.currentCountry.id);
			stringBuilder.Append("\n");
		}
		if (vehicle.lastHordeCountry != null)
		{
			stringBuilder.Append("last_horde_country_id:");
			stringBuilder.Append(vehicle.lastHordeCountry.id);
			stringBuilder.Append("\n");
		}
		Vector3? sourcePosition = vehicle.sourcePosition;
		if (sourcePosition.HasValue)
		{
			stringBuilder.Append("source_position:");
			stringBuilder.Append(CUtils.SerializeVector3(vehicle.sourcePosition));
			stringBuilder.Append("\n");
		}
		Vector3? destinationPosition = vehicle.destinationPosition;
		if (destinationPosition.HasValue)
		{
			stringBuilder.Append("destination_position:");
			stringBuilder.Append(CUtils.SerializeVector3(vehicle.destinationPosition));
			stringBuilder.Append("\n");
		}
		stringBuilder.Append("current_position:");
		stringBuilder.Append(CUtils.SerializeVector3(vehicle.currentPosition));
		stringBuilder.Append("\n");
		if (vehicle.infected != null && vehicle.infected.Length > 0)
		{
			stringBuilder.Append("infected:");
			for (int i = 0; i < vehicle.infected.Length; i++)
			{
				stringBuilder.Append(vehicle.infected[i]);
				if (i < vehicle.infected.Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("\n");
		}
		if (vehicle.zombies != null && vehicle.zombies.Length > 0)
		{
			stringBuilder.Append("zombies:");
			for (int j = 0; j < vehicle.zombies.Length; j++)
			{
				stringBuilder.Append(vehicle.zombies[j]);
				if (j < vehicle.zombies.Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("\n");
		}
		if (vehicle.apes != null && vehicle.apes.Length > 0)
		{
			stringBuilder.Append("apes:");
			for (int k = 0; k < vehicle.apes.Length; k++)
			{
				stringBuilder.Append(vehicle.apes[k]).Append('/').Append(vehicle.apesEnteringDead[k])
					.Append('/')
					.Append(vehicle.apesHordeRatio[k])
					.Append('/')
					.Append(vehicle.apesStashed[k]);
				if (k < vehicle.apes.Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static Vehicle UnserializeVehicle(World world, string encodedString)
	{
		Vehicle vehicle = Vehicle.Create();
		int num = encodedString.IndexOf(':');
		string text = CUtils.Base64Decode(encodedString.Substring(num + 1));
		UnserializeBase(vehicle, text);
		string[] array = text.Split('\n');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.StartsWith("disease_acting_id:"))
			{
				int actingDiseaseID = int.Parse(text2.Substring(18));
				Disease disease2 = world.diseases.Find((Disease disease) => disease.id == actingDiseaseID);
				if (disease2 != null)
				{
					vehicle.actingDisease = disease2;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find acting disease for vehicle during deserialization");
				}
				continue;
			}
			if (text2.StartsWith("source_country_id:"))
			{
				string sourceCountryID = text2.Substring(18);
				Country country2 = world.countries.Find((Country country) => country.id.Equals(sourceCountryID));
				if (country2 != null)
				{
					vehicle.source = country2;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find source country for vehicle during deserialization");
				}
				continue;
			}
			if (text2.StartsWith("current_country_id:"))
			{
				string currentCountryID = text2.Substring(19);
				Country country3 = world.countries.Find((Country country) => country.id.Equals(currentCountryID));
				if (country3 != null)
				{
					vehicle.currentCountry = country3;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find current country for vehicle during deserialization");
				}
				continue;
			}
			if (text2.StartsWith("destination_country_id:"))
			{
				string destinationCountryID = text2.Substring(23);
				Country country4 = world.countries.Find((Country country) => country.id.Equals(destinationCountryID));
				if (country4 != null)
				{
					vehicle.destination = country4;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find destination country for vehicle during deserialization");
				}
				continue;
			}
			if (text2.StartsWith("last_horde_country_id:"))
			{
				string lastHordeCountryID = text2.Substring(22);
				Country country5 = world.countries.Find((Country country) => country.id.Equals(lastHordeCountryID));
				if (country5 != null)
				{
					vehicle.lastHordeCountry = country5;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find last horde country for vehicle during deserialization for : " + lastHordeCountryID);
				}
				continue;
			}
			if (text2.StartsWith("source_position:"))
			{
				Vector3? vector = (vehicle.sourcePosition = CUtils.UnserializeNullableVector3(text2.Substring(16)));
				continue;
			}
			if (text2.StartsWith("destination_position:"))
			{
				Vector3? vector2 = (vehicle.destinationPosition = CUtils.UnserializeNullableVector3(text2.Substring(21)));
				continue;
			}
			if (text2.StartsWith("current_position:"))
			{
				vehicle.sourcePosition = (vehicle.currentPosition = CUtils.UnserializeNullableVector3(text2.Substring(17)));
				continue;
			}
			if (text2.StartsWith("infected:"))
			{
				string[] array3 = text2.Substring(9).Split(',');
				vehicle.infected = new int[world.diseases.Count];
				for (int j = 0; j < vehicle.infected.Length; j++)
				{
					vehicle.infected[j] = int.Parse(array3[j]);
				}
				continue;
			}
			if (text2.StartsWith("zombies:"))
			{
				string[] array4 = text2.Substring(8).Split(',');
				vehicle.zombies = new int[world.diseases.Count];
				for (int k = 0; k < vehicle.zombies.Length; k++)
				{
					vehicle.zombies[k] = int.Parse(array4[k]);
				}
				continue;
			}
			if (text2.StartsWith("apes:"))
			{
				string[] array5 = text2.Substring(5).Split(',');
				vehicle.apes = new long[world.diseases.Count];
				vehicle.apesEnteringDead = new float[world.diseases.Count];
				vehicle.apesHordeRatio = new float[world.diseases.Count];
				vehicle.apesStashed = new long[world.diseases.Count];
				for (int l = 0; l < vehicle.apes.Length; l++)
				{
					string[] array6 = array5[l].Split('/');
					if (array6.Length == 4)
					{
						vehicle.apes[l] = long.Parse(array6[0]);
						vehicle.apesEnteringDead[l] = float.Parse(array6[1]);
						vehicle.apesHordeRatio[l] = float.Parse(array6[2]);
						vehicle.apesStashed[l] = long.Parse(array6[3]);
					}
					else
					{
						vehicle.apes[l] = long.Parse(array5[l]);
						vehicle.apesHordeRatio[l] = 1f;
						vehicle.apesStashed[l] = vehicle.apes[l];
						vehicle.apesEnteringDead[l] = 0f;
					}
				}
				continue;
			}
			FieldInfo[] fields = typeof(Vehicle).GetFields();
			bool flag = false;
			int num2 = text2.IndexOf(":");
			if (num2 != -1)
			{
				string text3 = text2.Substring(0, num2);
				FieldInfo[] array7 = fields;
				foreach (FieldInfo fieldInfo in array7)
				{
					if (text3.Equals(fieldInfo.Name))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					UnityEngine.Debug.LogError("Trying to deserialize unknown field :" + text3);
				}
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				UnityEngine.Debug.LogError("Trying to deserialize unknown line :" + text2);
			}
		}
		return vehicle;
	}

	private static string SerializeWorld(World w, bool forNetworking)
	{
		StringBuilder stringBuilder = SerializeBase(w);
		stringBuilder.Append("events:");
		foreach (KeyValuePair<string, IDictionary<int, int>> firedEvent in w.firedEvents)
		{
			stringBuilder.Append(firedEvent.Key).Append(";");
			foreach (KeyValuePair<int, int> item in firedEvent.Value)
			{
				stringBuilder.Append(item.Key).Append(",").Append(item.Value)
					.Append(";");
			}
			stringBuilder.Append("|");
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("diseaseTurn:").Append(w.DiseaseTurn.ToString());
		stringBuilder.Append("\n");
		stringBuilder.Append("gameType:").Append(CGameManager.gameType.ToString());
		stringBuilder.Append("\n");
		stringBuilder.Append("pipes:");
		foreach (KeyValuePair<int, Country.PopulationPipe> countryTransferPipe in w.countryTransferPipes)
		{
			stringBuilder.Append(countryTransferPipe.Key).Append("/").Append(countryTransferPipe.Value.val)
				.Append(",");
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("dynamicNewsSeen:");
		foreach (string item2 in w.dynamicNewsSeen)
		{
			stringBuilder.Append(item2).Append(",");
		}
		stringBuilder.Append("\n");
		UnityEngine.Debug.Log("gameType: " + CGameManager.gameType);
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static void UnserializeWorld(World w, string encoded)
	{
		string text = CUtils.Base64Decode(encoded);
		UnserializeBase(w, text);
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].StartsWith("events:"))
			{
				string[] array2 = array[i].Substring(7).Split('|');
				string[] array3 = array2;
				foreach (string text2 in array3)
				{
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					int num = text2.IndexOf(';');
					string key = text2.Substring(0, num);
					if (!w.firedEvents.ContainsKey(key))
					{
						w.firedEvents[key] = new Dictionary<int, int>();
					}
					string[] array4 = text2.Substring(num + 1).Split(';');
					string[] array5 = array4;
					foreach (string text3 in array5)
					{
						if (!string.IsNullOrEmpty(text3))
						{
							string[] array6 = text3.Split(',');
							w.firedEvents[key][int.Parse(array6[0])] = int.Parse(array6[1]);
						}
					}
				}
			}
			if (array[i].StartsWith("diseaseTurn:"))
			{
				w.DiseaseTurn = int.Parse(array[i].Substring(12));
			}
			if (array[i].StartsWith("gameType:"))
			{
				CGameManager.gameType = (IGame.GameType)(int)Enum.Parse(typeof(IGame.GameType), array[i].Substring(9), ignoreCase: true);
			}
			if (array[i].StartsWith("pipes:"))
			{
				string[] array7 = array[i].Substring(6).Split(',');
				for (int l = 0; l < array7.Length; l++)
				{
					if (!string.IsNullOrEmpty(array7[l]))
					{
						string[] array8 = array7[l].Split('/');
						Country.PopulationPipe populationPipe = new Country.PopulationPipe();
						populationPipe.Set(double.Parse(array8[1]));
						w.countryTransferPipes[int.Parse(array8[0])] = populationPipe;
					}
				}
			}
			if (array[i].StartsWith("dynamicNewsSeen:"))
			{
				string[] collection = array[i].Substring(16).Split(',');
				w.dynamicNewsSeen.AddRange(collection);
			}
		}
		for (int m = 0; m < w.dynamicNewsSeen.Count; m++)
		{
			UnityEngine.Debug.Log("SAW: " + w.dynamicNewsSeen[m]);
		}
		w.dynamicNews.RemoveAll((DynamicNewsItem a) => w.dynamicNewsSeen.Contains(a.id));
	}

	private static string SerializeDisease(Disease d, bool forNetworking)
	{
		StringBuilder stringBuilder = SerializeBase(d);
		stringBuilder.Append("evoPoints:").Append(CUtils.Base64Encode(d.evoPoints.ToString())).Append("\n");
		stringBuilder.Append("tech:");
		foreach (string item in d.techEvolved)
		{
			stringBuilder.Append(item).Append(",");
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("genes:");
		if (d.genes != null)
		{
			for (int i = 0; i < d.genes.Count; i++)
			{
				stringBuilder.Append(d.genes[i].id);
				if (i < d.genes.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("\ntechhistory:");
		foreach (History item2 in d.history)
		{
			if (item2 is TechHistory techHistory)
			{
				stringBuilder.Append(techHistory.turn).Append("@").Append(techHistory.id)
					.Append(",");
			}
		}
		stringBuilder.Append("\nnexus:").Append(d.nexus.id);
		if (d.secondNexus != null)
		{
			stringBuilder.Append("\nsecondNexus:").Append(d.secondNexus.id);
		}
		if (d.superCureCountry != null)
		{
			stringBuilder.Append("\nsuperCure:").Append(d.superCureCountry.id);
		}
		if (d.HasCheat(Disease.ECheatType.SHUFFLE))
		{
			stringBuilder.Append("\ntechposition:");
			foreach (Technology technology in d.technologies)
			{
				stringBuilder.Append(technology.id).Append("=").Append(technology.gridPosition)
					.Append(",");
			}
			stringBuilder.Append("\ntechstart:");
			foreach (Technology technology2 in d.technologies)
			{
				stringBuilder.Append(technology2.id).Append("=").Append(technology2.startPoint)
					.Append(",");
			}
		}
		if (d.aaCostMultipliers != null)
		{
			stringBuilder.Append("\naacosts:");
			foreach (KeyValuePair<EAbilityType, float> aaCostMultiplier in d.aaCostMultipliers)
			{
				stringBuilder.Append(aaCostMultiplier.Key).Append("=").Append(aaCostMultiplier.Value)
					.Append(",");
			}
		}
		stringBuilder.Append("\n");
		foreach (string activeAbility in d.activeAbilities)
		{
			stringBuilder.Append("\naaunlock:");
			stringBuilder.Append(activeAbility).Append(",");
		}
		foreach (Vampire vampire in d.vampires)
		{
			stringBuilder.Append("\nvampire:");
			stringBuilder.Append(SerializeVampire(vampire));
		}
		stringBuilder.Append("\n");
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static void UnserializeDisease(World w, string encoded, List<Gene> availableGenes)
	{
		int num = encoded.IndexOf(':');
		int diseaseID = int.Parse(encoded.Substring(0, num));
		Disease disease = w.diseases.Find((Disease a) => a.id == diseaseID);
		if (disease == null)
		{
			disease = w.CreateDisease();
			w.AddDisease(disease);
			disease.id = diseaseID;
		}
		disease.vampires.Clear();
		string text = CUtils.Base64Decode(encoded.Substring(num + 1));
		UnserializeBase(disease, text);
		string[] array = text.Split('\n');
		foreach (string line in array)
		{
			if (line.StartsWith("evoPoints:"))
			{
				int result = 0;
				string str = line.Substring(10);
				int.TryParse(CUtils.Base64Decode(str), out result);
				disease.evoPoints = result;
			}
			else if (line.StartsWith("tech:"))
			{
				string[] array2 = line.Substring(5).Split(',');
				foreach (string text2 in array2)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						disease.techEvolved.Add(text2);
					}
				}
			}
			else if (line.StartsWith("genes:"))
			{
				string value = line.Substring(6);
				if (string.IsNullOrEmpty(value))
				{
					disease.genes = new List<Gene>();
					continue;
				}
				string[] geneIDs = line.Substring(6).Split(',');
				List<Gene> list = new List<Gene>();
				for (int gi = 0; gi < geneIDs.Length; gi++)
				{
					if (!string.IsNullOrEmpty(geneIDs[gi]))
					{
						Gene gene = availableGenes.Find((Gene a) => a.id == geneIDs[gi]);
						if (gene != null)
						{
							list.Add(gene);
						}
					}
				}
				disease.genes = list;
			}
			else if (line.StartsWith("techhistory:"))
			{
				string[] array3 = line.Substring(12).Split(',');
				for (int k = 0; k < array3.Length; k++)
				{
					string text3 = array3[k];
					if (!string.IsNullOrEmpty(text3))
					{
						string[] array4 = text3.Split('@');
						disease.history.Add(new TechHistory(array4[1], evolved: true, int.Parse(array4[0]), k));
					}
				}
			}
			else if (line.StartsWith("nexus:"))
			{
				Country country = w.countries.Find((Country a) => a.id == line.Substring(6));
				if (country != null)
				{
					w.nexusCountries.Add(country);
					disease.nexus = country;
					disease.nexus.diseaseNexus = disease;
					continue;
				}
				UnityEngine.Debug.LogError("Could not find country for nexus for : " + disease.name + " - " + line.Substring(6) + " (" + line + ")");
			}
			else if (line.StartsWith("secondNexus:"))
			{
				Country country2 = w.countries.Find((Country a) => a.id == line.Substring(12));
				if (country2 != null)
				{
					disease.secondNexus = country2;
					continue;
				}
				UnityEngine.Debug.LogError("Could not find country for secondNexus for : " + disease.name + " - " + line.Substring(12) + " (" + line + ")");
			}
			else if (line.StartsWith("superCure:"))
			{
				Country country3 = w.countries.Find((Country a) => a.id == line.Substring(10));
				if (country3 != null)
				{
					disease.superCureCountry = country3;
					disease.superCureCountry.diseaseSuperCure = disease;
					continue;
				}
				UnityEngine.Debug.LogError("Could not find country for super cure for : " + disease.name + " - " + line.Substring(10) + " (" + line + ")");
			}
			else if (line.StartsWith("techposition:"))
			{
				string[] array5 = line.Substring(13).Split(',');
				IDictionary<string, int> dictionary = new Dictionary<string, int>();
				foreach (string text4 in array5)
				{
					if (!string.IsNullOrEmpty(text4))
					{
						string[] array6 = text4.Split('=');
						dictionary[array6[0]] = int.Parse(array6[1]);
					}
				}
				disease.shuffleMap = dictionary;
			}
			else if (line.StartsWith("techstart:"))
			{
				string[] array7 = line.Substring(10).Split(',');
				IDictionary<string, int> dictionary2 = new Dictionary<string, int>();
				foreach (string text5 in array7)
				{
					if (!string.IsNullOrEmpty(text5))
					{
						string[] array8 = text5.Split('=');
						dictionary2[array8[0]] = int.Parse(array8[1]);
					}
				}
				disease.shuffleStartMap = dictionary2;
			}
			else if (line.StartsWith("aacosts:"))
			{
				string[] array9 = line.Substring(8).Split(',');
				IDictionary<EAbilityType, float> dictionary3 = new Dictionary<EAbilityType, float>();
				foreach (string text6 in array9)
				{
					if (!string.IsNullOrEmpty(text6))
					{
						string[] array10 = text6.Split('=');
						dictionary3[(EAbilityType)(int)Enum.Parse(typeof(EAbilityType), array10[0])] = float.Parse(array10[1]);
					}
				}
				disease.aaCostMultipliers = dictionary3;
			}
			else if (line.StartsWith("aaunlock:"))
			{
				string[] array11 = line.Substring(9).Split(',');
				for (int num2 = 0; num2 < array11.Length; num2++)
				{
					disease.SetAbilityActive(array11[num2]);
				}
			}
			else if (line.StartsWith("vampire:"))
			{
				Vampire item = UnserializeVampire(w, line.Substring(8));
				disease.vampires.Add(item);
			}
		}
	}

	private static Vampire UnserializeVampire(World world, string encodedString)
	{
		Vampire vampire = Vampire.Create();
		string text = CUtils.Base64Decode(encodedString);
		UnserializeBase(vampire, text);
		string[] array = text.Split('\n');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.StartsWith("d:"))
			{
				int actingDiseaseID = int.Parse(text2.Substring(2));
				Disease disease2 = world.diseases.Find((Disease disease) => disease.id == actingDiseaseID);
				if (disease2 != null)
				{
					vampire.actingDisease = disease2;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find acting disease for vampire during deserialization");
				}
			}
			else if (text2.StartsWith("c:"))
			{
				string countryID = text2.Substring(2);
				Country country = world.countries.Find((Country c) => c.id.Equals(countryID));
				if (country != null)
				{
					vampire.currentCountry = country;
				}
				else
				{
					UnityEngine.Debug.LogError("Could not find country for vamp during deserialization for : " + countryID);
				}
			}
			else if (text2.StartsWith("p:"))
			{
				Vector3? vector = (vampire.currentPosition = CUtils.UnserializeNullableVector3(text2.Substring(2)));
			}
		}
		return vampire;
	}

	private static string SerializeVampire(Vampire vamp)
	{
		StringBuilder stringBuilder = SerializeBase(vamp);
		if (vamp.currentCountry != null)
		{
			stringBuilder.Append("c:");
			stringBuilder.Append(vamp.currentCountry.id);
			stringBuilder.Append("\n");
		}
		Vector3? currentPosition = vamp.currentPosition;
		if (currentPosition.HasValue)
		{
			stringBuilder.Append("p:");
			stringBuilder.Append(CUtils.SerializeVector3(vamp.currentPosition));
			stringBuilder.Append("\n");
		}
		if (vamp.actingDisease != null)
		{
			stringBuilder.Append("d:");
			stringBuilder.Append(vamp.actingDisease.id);
			stringBuilder.Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static string SerializeCountry(Country c, bool forNetworking)
	{
		StringBuilder stringBuilder = SerializeBase(c);
		stringBuilder.Append("p:");
		foreach (KeyValuePair<int, Country.PopulationPipe> pipe in c.pipes)
		{
			stringBuilder.Append(pipe.Key).Append("/").Append(pipe.Value.val)
				.Append(",");
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("a:");
		foreach (Country.GovernmentActionEvent governmentActionEvent in c.governmentActionEvents)
		{
			stringBuilder.Append(governmentActionEvent.id).Append(":").Append(governmentActionEvent.turn)
				.Append(",");
		}
		stringBuilder.Append("\n");
		if (c.apeColonyPosition.HasValue)
		{
			stringBuilder.Append("c:").Append(CUtils.SerializeVector3(c.apeColonyPosition.Value));
			stringBuilder.Append("\n");
		}
		if (c.initialSpawnPosition.HasValue)
		{
			stringBuilder.Append("i:").Append(CUtils.SerializeVector3(c.initialSpawnPosition.Value));
			stringBuilder.Append("\n");
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("ra:");
		foreach (TravelRoute airRoute in c.airRoutes)
		{
			string value = string.Empty;
			string value2 = string.Empty;
			if (airRoute.destination != null)
			{
				value = airRoute.destination.id;
			}
			if (airRoute.source != null)
			{
				value2 = airRoute.source.id;
			}
			stringBuilder.Append(value2).Append(":").Append(value)
				.Append(":")
				.Append(airRoute.forward)
				.Append(":")
				.Append(airRoute.currentTime.ToString("r"))
				.Append(",");
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("rs:");
		foreach (TravelRoute seaRoute in c.seaRoutes)
		{
			string value3 = string.Empty;
			string value4 = string.Empty;
			if (seaRoute.destination != null)
			{
				value3 = seaRoute.destination.id;
			}
			if (seaRoute.source != null)
			{
				value4 = seaRoute.source.id;
			}
			stringBuilder.Append(value4).Append(":").Append(value3)
				.Append(":")
				.Append(seaRoute.forward)
				.Append(":")
				.Append(seaRoute.currentTime.ToString("r"))
				.Append(",");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static void UnserializeCountry(World w, string encoded)
	{
		int num = encoded.IndexOf(':');
		string countryID = encoded.Substring(0, num);
		Country country = w.countries.Find((Country a) => a.id == countryID);
		if (country != null)
		{
			for (int i = 0; i < w.diseases.Count; i++)
			{
				w.diseases[i].CreateLocalDisease(country);
			}
			string text = CUtils.Base64Decode(encoded.Substring(num + 1));
			UnserializeBase(country, text);
			string[] array = text.Split('\n');
			foreach (string text2 in array)
			{
				if (text2.StartsWith("p:"))
				{
					string[] array2 = text2.Substring(2).Split(',');
					for (int k = 0; k < array2.Length; k++)
					{
						if (!string.IsNullOrEmpty(array2[k]))
						{
							string[] array3 = array2[k].Split('/');
							Country.PopulationPipe populationPipe = new Country.PopulationPipe();
							populationPipe.Set(double.Parse(array3[1]));
							country.pipes[int.Parse(array3[0])] = populationPipe;
						}
					}
				}
				if (text2.StartsWith("a:"))
				{
					string[] array4 = text2.Substring(2).Split(',');
					string[] array5 = array4;
					foreach (string text3 in array5)
					{
						if (!string.IsNullOrEmpty(text3))
						{
							string[] array6 = text3.Split(':');
							country.actionsTaken.Add(array6[0]);
							if (array6.Length > 1)
							{
								country.governmentActionEvents.Add(new Country.GovernmentActionEvent(array6[0], int.Parse(array6[1])));
							}
						}
					}
				}
				if (text2.StartsWith("ra:"))
				{
					string[] array7 = text2.Substring(3).Split(',');
					string[] array8 = array7;
					foreach (string text4 in array8)
					{
						if (string.IsNullOrEmpty(text4))
						{
							continue;
						}
						string[] array9 = text4.Split(':');
						if (array9.Length >= 3)
						{
							string sourceName2 = array9[0];
							string destName2 = array9[1];
							bool forward = bool.Parse(array9[2]);
							float currentTime = float.Parse(array9[3]);
							TravelRoute travelRoute = country.airRoutes.Find((TravelRoute a) => ((a.source == null && string.IsNullOrEmpty(sourceName2)) || (a.source != null && a.source.id == sourceName2)) && ((a.destination == null && string.IsNullOrEmpty(destName2)) || (a.destination != null && a.destination.id == destName2)));
							if (travelRoute != null)
							{
								travelRoute.initialised = true;
								travelRoute.currentTime = currentTime;
								travelRoute.forward = forward;
							}
						}
					}
				}
				if (text2.StartsWith("rs:"))
				{
					string[] array10 = text2.Substring(3).Split(',');
					string[] array11 = array10;
					foreach (string text5 in array11)
					{
						if (string.IsNullOrEmpty(text5))
						{
							continue;
						}
						string[] array12 = text5.Split(':');
						if (array12.Length >= 3)
						{
							string sourceName = array12[0];
							string destName = array12[1];
							bool forward2 = bool.Parse(array12[2]);
							float currentTime2 = float.Parse(array12[3]);
							TravelRoute travelRoute2 = country.seaRoutes.Find((TravelRoute a) => ((a.source == null && string.IsNullOrEmpty(sourceName)) || (a.source != null && a.source.id == sourceName)) && ((a.destination == null && string.IsNullOrEmpty(destName)) || (a.destination != null && a.destination.id == destName)));
							if (travelRoute2 != null)
							{
								travelRoute2.initialised = true;
								travelRoute2.currentTime = currentTime2;
								travelRoute2.forward = forward2;
							}
						}
					}
				}
				if (text2.StartsWith("c:"))
				{
					country.apeColonyPosition = CUtils.UnserializeVector3(text2.Substring(2));
				}
				if (text2.StartsWith("i:"))
				{
					country.initialSpawnPosition = CUtils.UnserializeVector3(text2.Substring(2));
				}
				if (text2.StartsWith("v:"))
				{
					CountryView countryView = CInterfaceManager.instance.GetCountryView(country.id);
					if (countryView == null)
					{
						UnityEngine.Debug.LogError("No country view found for country: " + country.id);
					}
					else
					{
						countryView.Unserialize(text2.Substring(2));
					}
				}
			}
			if (country.fortState != 0)
			{
				w.fortCountries.Add(country);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not find country '" + countryID + "'");
		}
	}

	private static string SerializeStatsHistory(IDictionary<int, List<GameStats>> history)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, List<GameStats>> item in history)
		{
			stringBuilder.Append(item.Key).Append(":");
			stringBuilder.Append(SerializeGameStats(item.Value));
			stringBuilder.Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static void UnserializeStatsHistory(IDictionary<int, List<GameStats>> history, string encoded)
	{
		string text = CUtils.Base64Decode(encoded);
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				int num = text2.IndexOf(':');
				int key = int.Parse(text2.Substring(0, num));
				history[key] = UnserializeGameStats(text2.Substring(num + 1));
			}
		}
	}

	private static string SerializeNewsHistory(List<IGame.NewsItem> history)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IGame.NewsItem item in history)
		{
			stringBuilder.Append(SerializeNewsItem(item)).Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static void UnserializeNewsHistory(List<IGame.NewsItem> history, string encoded)
	{
		string text = CUtils.Base64Decode(encoded);
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				history.Add(UnserializeNewsItem(text2));
			}
		}
	}

	private static string SerializeGameStats(List<GameStats> stats)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < stats.Count; i++)
		{
			stringBuilder.Append(CUtils.Base64Encode(SerializeBase(stats[i]).ToString())).Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static List<GameStats> UnserializeGameStats(string encoded)
	{
		string text = CUtils.Base64Decode(encoded);
		string[] array = text.Split('\n');
		List<GameStats> list = new List<GameStats>();
		foreach (string text2 in array)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				GameStats gameStats = new GameStats();
				UnserializeBase(gameStats, CUtils.Base64Decode(text2));
				list.Add(gameStats);
			}
		}
		return list;
	}

	private static string SerializeNewsItem(IGame.NewsItem item)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		for (int i = 0; i < item.countries.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder2.Append('/');
			}
			stringBuilder2.Append((item.countries[i] == null) ? string.Empty : item.countries[i].id);
		}
		for (int j = 0; j < item.diseases.Length; j++)
		{
			if (j > 0)
			{
				stringBuilder3.Append('/');
			}
			stringBuilder3.Append((item.diseases[j] != null) ? item.diseases[j].id : 0);
		}
		stringBuilder.Append(item.turn).Append(":").Append(stringBuilder2.ToString())
			.Append(":")
			.Append(stringBuilder3.ToString())
			.Append(":")
			.Append(item.priority)
			.Append(":")
			.Append(CUtils.Base64Encode(item.news.text));
		for (int k = 0; k < item.news.parameters.Count; k++)
		{
			stringBuilder.Append(":");
			if (!string.IsNullOrEmpty(item.news.parameters[k].field))
			{
				stringBuilder.Append(item.news.parameters[k].field);
			}
			stringBuilder.Append("|");
			if (!string.IsNullOrEmpty(item.news.parameters[k].literal))
			{
				stringBuilder.Append(item.news.parameters[k].literal);
			}
		}
		return stringBuilder.ToString();
	}

	private static IGame.NewsItem UnserializeNewsItem(string str)
	{
		IGame.NewsItem newsItem = new IGame.NewsItem();
		string[] array = str.Split(':');
		if (array.Length >= 5)
		{
			newsItem.turn = int.Parse(array[0]);
			string[] array2 = array[1].Split('/');
			Country[] array3 = new Country[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array3[i] = World.instance.GetCountry(array2[i]);
			}
			newsItem.countries = array3;
			string[] array4 = array[2].Split('/');
			Disease[] array5 = new Disease[array4.Length];
			for (int j = 0; j < array4.Length; j++)
			{
				array5[j] = World.instance.GetDisease(int.Parse(array4[j]));
			}
			newsItem.diseases = array5;
			newsItem.priority = int.Parse(array[3]);
			newsItem.news = new ParameterisedString(CUtils.Base64Decode(array[4]));
			for (int k = 5; k < array.Length; k++)
			{
				string[] array6 = array[k].Split('|');
				if (array6.Length == 2)
				{
					newsItem.news.parameters.Add(new StringParameter(array6[0], array6[1]));
				}
			}
		}
		return newsItem;
	}

	public static string SerializeReplay(ReplayData data)
	{
		StringBuilder stringBuilder = SerializeBase(data);
		stringBuilder.Append("parameters:");
		for (int i = 0; i < data.diseases.Count; i++)
		{
			ReplayData.DiseaseParameters ob = data.diseases[i];
			stringBuilder.Append(CUtils.Base64Encode(SerializeBase(ob).ToString()));
			if (i < data.diseases.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("spawns:");
		for (int j = 0; j < data.diseases.Count; j++)
		{
			ReplayData.DiseaseParameters diseaseParameters = data.diseases[j];
			stringBuilder.Append(CUtils.SerializeVector3(diseaseParameters.initialSpawnPosition));
			if (j < data.diseases.Count - 1)
			{
				stringBuilder.Append("|");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("eventseeds:");
		for (int k = 0; k < data.eventSeeds.Count; k++)
		{
			stringBuilder.Append(data.eventSeeds[k]);
			if (k < data.eventSeeds.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("gameseeds:");
		for (int l = 0; l < data.gameSeeds.Count; l++)
		{
			stringBuilder.Append(data.gameSeeds[l]);
			if (l < data.gameSeeds.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("genes:");
		if (data.genes != null)
		{
			for (int m = 0; m < data.genes.Length; m++)
			{
				stringBuilder.Append(data.genes[m]);
				if (m < data.genes.Length - 1)
				{
					stringBuilder.Append(",");
				}
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append("events:");
		for (int n = 0; n < data.replayEvents.Count; n++)
		{
			ReplayData.ReplayEvent ob2 = data.replayEvents[n];
			stringBuilder.Append(CUtils.Base64Encode(SerializeBase(ob2).ToString()));
			if (n < data.replayEvents.Count - 1)
			{
				stringBuilder.Append(",");
			}
		}
		stringBuilder.Append("\n");
		if (data.turnOrder != null)
		{
			stringBuilder.Append("turnorder:");
			for (int num = 0; num < data.turnOrder.Count; num++)
			{
				stringBuilder.Append(data.turnOrder[num]);
				if (num < data.turnOrder.Count - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	public static void UnserializeReplay(ReplayData replay, string encoded)
	{
		encoded = CUtils.Base64Decode(encoded);
		UnserializeBase(replay, encoded);
		string[] array = encoded.Split('\n');
		replay.turnOrder = null;
		foreach (string text in array)
		{
			if (text.StartsWith("parameters:"))
			{
				string[] array2 = text.Substring(11).Split(',');
				for (int j = 0; j < array2.Length; j++)
				{
					ReplayData.DiseaseParameters diseaseParameters = new ReplayData.DiseaseParameters();
					UnserializeBase(diseaseParameters, CUtils.Base64Decode(array2[j]));
					replay.diseases.Add(diseaseParameters);
				}
			}
			else if (text.StartsWith("spawns:"))
			{
				string[] array3 = text.Substring(7).Split('|');
				for (int k = 0; k < array3.Length; k++)
				{
					if (replay.diseases.Count > k)
					{
						replay.diseases[k].initialSpawnPosition = CUtils.UnserializeVector3(array3[k]);
						continue;
					}
					UnityEngine.Debug.LogError("Got spawn position for disease index " + k + " but only " + replay.diseases.Count + " found");
				}
			}
			else if (text.StartsWith("events:"))
			{
				string[] array4 = text.Substring(7).Split(',');
				for (int l = 0; l < array4.Length; l++)
				{
					ReplayData.ReplayEvent replayEvent = new ReplayData.ReplayEvent();
					UnserializeBase(replayEvent, CUtils.Base64Decode(array4[l]));
					replay.replayEvents.Add(replayEvent);
				}
			}
			else if (text.StartsWith("eventseeds:"))
			{
				string[] array5 = text.Substring(11).Split(',');
				for (int m = 0; m < array5.Length; m++)
				{
					if (!string.IsNullOrEmpty(array5[m]))
					{
						replay.eventSeeds.Add(int.Parse(array5[m]));
					}
				}
			}
			else if (text.StartsWith("gameseeds:"))
			{
				string[] array6 = text.Substring(10).Split(',');
				for (int n = 0; n < array6.Length; n++)
				{
					if (!string.IsNullOrEmpty(array6[n]))
					{
						replay.gameSeeds.Add(int.Parse(array6[n]));
					}
				}
			}
			else if (text.StartsWith("genes:"))
			{
				string value = text.Substring(6);
				if (string.IsNullOrEmpty(value))
				{
					replay.genes = new string[0];
					continue;
				}
				string[] array7 = (replay.genes = text.Substring(6).Split(','));
			}
			else
			{
				if (!text.StartsWith("turnorder:"))
				{
					continue;
				}
				string text2 = text.Substring(10);
				if (!string.IsNullOrEmpty(text2))
				{
					string[] array8 = text2.Split(',');
					replay.turnOrder = new List<int>();
					for (int num = 0; num < array8.Length; num++)
					{
						replay.turnOrder.Add(int.Parse(array8[num]));
					}
				}
			}
		}
	}

	private static string SerializeLocalDisease(LocalDisease ld, bool forNetworking)
	{
		StringBuilder stringBuilder = SerializeBase(ld);
		stringBuilder.Append("actions:");
		foreach (string item in ld.actionsTaken)
		{
			stringBuilder.Append(item).Append(",");
		}
		stringBuilder.Append("\n");
		if (ld.castlePosition.HasValue)
		{
			stringBuilder.Append("c:").Append(CUtils.SerializeVector3(ld.castlePosition.Value));
			stringBuilder.Append("\n");
		}
		return CUtils.Base64Encode(stringBuilder.ToString());
	}

	private static void UnserializeLocalDisease(World w, string encoded)
	{
		int num = encoded.IndexOf(':');
		string text = encoded.Substring(0, num);
		string[] array = text.Split('/');
		int diseaseID = int.Parse(array[0]);
		string countryID = array[1];
		Country country = w.countries.Find((Country a) => a.id == countryID);
		Disease disease = w.diseases.Find((Disease a) => a.id == diseaseID);
		if (country != null && disease != null)
		{
			LocalDisease localDisease = disease.GetLocalDisease(country);
			string text2 = CUtils.Base64Decode(encoded.Substring(num + 1));
			UnserializeBase(localDisease, text2);
			string[] array2 = text2.Split('\n');
			foreach (string text3 in array2)
			{
				if (text3.StartsWith("actions:"))
				{
					string[] array3 = text3.Substring(8).Split(',');
					string[] array4 = array3;
					foreach (string item in array4)
					{
						localDisease.actionsTaken.Add(item);
					}
				}
				if (text3.StartsWith("c:"))
				{
					localDisease.castlePosition = CUtils.UnserializeVector3(text3.Substring(2));
				}
			}
		}
		else
		{
			UnityEngine.Debug.LogError("Could not find local Disease '" + text + "'");
		}
	}

	private static void UnserializeBase(object ob, string str)
	{
		//Discarded unreachable code: IL_00e5, IL_022d
		Type type = ob.GetType();
		string[] array = str.Split('\n');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			int num = text.IndexOf(':');
			if (num <= 0)
			{
				continue;
			}
			string text2 = text.Substring(0, num);
			FieldInfo field = type.GetField(text2);
			if (field != null)
			{
				if (field.IsDefined(typeof(NonSerializedAttribute), inherit: true))
				{
					continue;
				}
				if (CanSerializeField(field.FieldType))
				{
					string text3 = null;
					try
					{
						text3 = CUtils.Base64Decode(text.Substring(num + 1));
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.Log("Unable to base64decode value for: " + text2 + " line: '" + text + "'\n" + ex);
						continue;
					}
					try
					{
						if (field.FieldType.IsEnum)
						{
							field.SetValue(ob, Enum.Parse(field.FieldType, text3));
						}
						else
						{
							field.SetValue(ob, Convert.ChangeType(text3, field.FieldType));
						}
					}
					catch
					{
						UnityEngine.Debug.Log(string.Concat(ob, ": set value: '", field.Name, "' to '", text3, "' wasn't able to convert to ", field.FieldType));
					}
				}
			}
			PropertyInfo property = type.GetProperty(text2);
			if (property == null || property.IsDefined(typeof(NonSerializedAttribute), inherit: true) || !property.CanWrite || !property.CanRead || !CanSerializeField(property.PropertyType))
			{
				continue;
			}
			string text4 = null;
			try
			{
				text4 = CUtils.Base64Decode(text.Substring(num + 1));
			}
			catch (Exception ex2)
			{
				UnityEngine.Debug.Log("Unable to base64decode value for: " + text2 + " line: '" + text + "'\n" + ex2);
				continue;
			}
			try
			{
				if (property.PropertyType.IsEnum)
				{
					property.SetValue(ob, Enum.Parse(property.PropertyType, text4), null);
				}
				else
				{
					property.SetValue(ob, Convert.ChangeType(text4, property.PropertyType), null);
				}
			}
			catch
			{
				UnityEngine.Debug.Log(string.Concat(ob, ": set value: '", field.Name, "' to '", text4, "' wasn't able to convert to ", field.FieldType));
			}
		}
	}

	private static StringBuilder SerializeBase(object ob)
	{
		Type type = ob.GetType();
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
		StringBuilder stringBuilder = new StringBuilder();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.IsDefined(typeof(NonSerializedAttribute), inherit: true) || !CanSerializeField(fieldInfo.FieldType))
			{
				continue;
			}
			object value = fieldInfo.GetValue(ob);
			if (value != null)
			{
				stringBuilder.Append(fieldInfo.Name);
				stringBuilder.Append(":");
				if (fieldInfo.FieldType == typeof(float))
				{
					stringBuilder.Append(CUtils.Base64Encode(((float)value).ToString("r")));
				}
				else if (fieldInfo.FieldType == typeof(double))
				{
					stringBuilder.Append(CUtils.Base64Encode(((double)value).ToString("r")));
				}
				else
				{
					stringBuilder.Append(CUtils.Base64Encode(value.ToString()));
				}
				stringBuilder.Append("\n");
			}
			else
			{
				UnityEngine.Debug.LogWarning($"SERIALISATION: Field {fieldInfo.Name} in {type.Name} has null value");
			}
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
		PropertyInfo[] array2 = properties;
		foreach (PropertyInfo propertyInfo in array2)
		{
			if (!propertyInfo.IsDefined(typeof(NonSerializedAttribute), inherit: true) && propertyInfo.CanWrite && propertyInfo.CanRead && CanSerializeField(propertyInfo.PropertyType))
			{
				object value2 = propertyInfo.GetValue(ob, null);
				if (value2 != null)
				{
					stringBuilder.Append(propertyInfo.Name);
					stringBuilder.Append(":");
					stringBuilder.Append(CUtils.Base64Encode(value2.ToString()));
					stringBuilder.Append("\n");
				}
				else
				{
					UnityEngine.Debug.LogWarning($"SERIALISATION: Property {propertyInfo.Name} in {type.Name} has null value");
				}
			}
		}
		return stringBuilder;
	}

	public static bool CanSerializeField(Type t)
	{
		return !t.IsArray && (t.IsPrimitive || t.IsEnum || t == typeof(string));
	}
}
public abstract class IGame : MonoBehaviour
{
