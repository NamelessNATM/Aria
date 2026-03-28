// Extracted from Monolith
	public static class ArrayUtil
	{
		public static string ToString<T>(T[] array, string format = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "{0" + format + "}";
			for (int i = 0; i < array.Length; i++)
			{
				if (i < array.Length - 1)
				{
					stringBuilder.AppendFormat(text + ", ", array[i]);
				}
				else
				{
					stringBuilder.AppendFormat(text, array[i]);
				}
			}
			return stringBuilder.ToString();
		}
	}
