// Extracted from Monolith
	public class NewsItem
	{
		public ParameterisedString news;

		public Disease[] diseases;

		public Country[] countries;

		public int turn;

		public int priority;

		public Disease disease
		{
			get
			{
				if (diseases != null && diseases.Length > 0)
				{
					return diseases[0];
				}
				return null;
			}
		}

		public Country country
		{
			get
			{
				if (countries != null && countries.Length > 0)
				{
					return countries[0];
				}
				return null;
			}
		}

		public NewsItem()
		{
		}

		public NewsItem(ParameterisedString n, Disease d, Country c, int p)
		{
			news = n;
			diseases = new Disease[1] { d };
			countries = new Country[1] { c };
			priority = p;
		}

		public NewsItem(ParameterisedString n, Disease[] diseases, Country[] countries, int p)
		{
			news = n;
			this.diseases = diseases;
			this.countries = countries;
			priority = p;
		}
	}

