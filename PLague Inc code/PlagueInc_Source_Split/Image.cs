// Extracted from Monolith
		private class Image
		{
			public int imgId;

			public int w;

			public int h;

			public int x;

			public int y;

			public Image(int id, int tw, int th, int padding)
			{
				imgId = id;
				w = tw + padding * 2;
				h = th + padding * 2;
			}
		}

