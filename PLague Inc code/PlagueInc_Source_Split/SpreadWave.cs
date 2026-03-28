// Extracted from Monolith
	public class SpreadWave
	{
		public Vector3 position;

		public int diseaseID = -1;

		public int dots;

		public static List<SpreadWave> recycle = new List<SpreadWave>();

		private SpreadWave()
		{
		}

		public void Clone(SpreadWave wave)
		{
			position = wave.position;
			diseaseID = wave.diseaseID;
		}

		public static SpreadWave Create()
		{
			if (recycle.Count > 0)
			{
				SpreadWave spreadWave = recycle[0];
				recycle.RemoveAt(0);
				spreadWave.diseaseID = -1;
				spreadWave.position = Vector3.zero;
				spreadWave.dots = 0;
				return spreadWave;
			}
			return new SpreadWave();
		}

		public void Destroy()
		{
			recycle.Add(this);
		}
	}

