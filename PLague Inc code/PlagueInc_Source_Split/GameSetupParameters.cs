// Extracted from Monolith
	public class GameSetupParameters
	{
		public bool lockDiseaseType;

		public Disease.EDiseaseType defaultDiseaseType;

		public HashSet<Disease.EDiseaseType> allowedDiseaseTypes;

		public bool lockAllGenes;

		public List<Gene> defaultGenes = new List<Gene>();

		public IDictionary<Gene.EGeneCategory, bool> lockedCategories = new Dictionary<Gene.EGeneCategory, bool>();

		public bool lockAllCheats;

		public bool fixedStartCountry;

		public string startCountryID = string.Empty;

		public bool lockDifficulty;

		public string difficulty = string.Empty;

		public bool lockName;

		public string defaultName = string.Empty;

		public long startDate;
	}

