// Extracted from Monolith
		private class ProbeResult
		{
			public int w;

			public int h;

			public Node root;

			public bool fitsInMaxSize;

			public float efficiency;

			public float squareness;

			public void Set(int ww, int hh, Node r, bool fits, float e, float sq)
			{
				w = ww;
				h = hh;
				root = r;
				fitsInMaxSize = fits;
				efficiency = e;
				squareness = sq;
			}

			public float GetScore()
			{
				float num = ((!fitsInMaxSize) ? 0f : 1f);
				return squareness + 2f * efficiency + num;
			}
		}

