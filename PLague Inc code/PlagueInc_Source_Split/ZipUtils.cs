// Extracted from Monolith
public static class ZipUtils
{
	public static byte[] ZipFiles(Dictionary<string, byte[]> data, int compressionLevel = 6)
	{
		MemoryStream memoryStream = new MemoryStream();
		using (ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream))
		{
			ZipConstants.DefaultCodePage = Encoding.UTF8.CodePage;
			zipOutputStream.IsStreamOwner = false;
			zipOutputStream.SetLevel(compressionLevel);
			foreach (KeyValuePair<string, byte[]> datum in data)
			{
				ZipEntry zipEntry = new ZipEntry(datum.Key);
				zipEntry.DateTime = DateTime.Now;
				zipOutputStream.PutNextEntry(zipEntry);
				zipOutputStream.Write(datum.Value, 0, datum.Value.Length);
				zipOutputStream.CloseEntry();
			}
		}
		return memoryStream.ToArray();
	}

	public static Dictionary<string, byte[]> UnzipFiles(byte[] zippedData)
	{
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		using ZipInputStream zipInputStream = new ZipInputStream(new MemoryStream(zippedData));
		ZipConstants.DefaultCodePage = Encoding.UTF8.CodePage;
		for (ZipEntry nextEntry = zipInputStream.GetNextEntry(); nextEntry != null; nextEntry = zipInputStream.GetNextEntry())
		{
			dictionary.Add(nextEntry.Name, DecompressZipEntry(zipInputStream));
		}
		return dictionary;
	}

	public static byte[] TarFiles(Dictionary<string, byte[]> data)
	{
		MemoryStream memoryStream = new MemoryStream();
		using (TarOutputStream tarOutputStream = new TarOutputStream(memoryStream))
		{
			tarOutputStream.IsStreamOwner = false;
			foreach (KeyValuePair<string, byte[]> datum in data)
			{
				TarEntry tarEntry = TarEntry.CreateTarEntry(datum.Key);
				tarEntry.Size = datum.Value.LongLength;
				tarEntry.ModTime = DateTime.Now;
				tarOutputStream.PutNextEntry(tarEntry);
				tarOutputStream.Write(datum.Value, 0, datum.Value.Length);
				tarOutputStream.CloseEntry();
			}
		}
		return memoryStream.ToArray();
	}

	public static Dictionary<string, byte[]> UntarFiles(byte[] tarredData)
	{
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		using TarInputStream tarInputStream = new TarInputStream(new MemoryStream(tarredData));
		for (TarEntry nextEntry = tarInputStream.GetNextEntry(); nextEntry != null; nextEntry = tarInputStream.GetNextEntry())
		{
			byte[] array = new byte[nextEntry.Size];
			tarInputStream.Read(array, 0, array.Length);
			dictionary.Add(nextEntry.Name, array);
		}
		return dictionary;
	}

	public static Dictionary<string, byte[]> BreakIntoChunks(byte[] data, int maxChunkSize)
	{
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		if (data.Length <= maxChunkSize)
		{
			dictionary.Add("Data.zip", data);
		}
		else
		{
			int num = 0;
			byte[] array = new byte[maxChunkSize];
			int num2 = data.Length / maxChunkSize + 1;
			for (int i = 1; i < num2; i++)
			{
				Array.Copy(data, num, array, 0, Math.Min(maxChunkSize, data.Length - num));
				dictionary.Add("Data" + i + ".zip", array);
				num += maxChunkSize;
			}
			array = new byte[data.Length - num];
			Array.Copy(data, num, array, 0, array.Length);
			dictionary.Add("Data" + num2 + ".zip", array);
		}
		return dictionary;
	}

	public static byte[] RecombineChunks(Dictionary<string, byte[]> data, int zipSize, int maxChunkSize)
	{
		if (zipSize <= maxChunkSize)
		{
			return data["Data.zip"];
		}
		int num = 0;
		byte[] array = new byte[zipSize];
		int num2 = zipSize / maxChunkSize + 1;
		for (int i = 1; i <= num2; i++)
		{
			byte[] array2 = data["Data" + i + ".zip"];
			Array.Copy(array2, 0, array, num, array2.Length);
			num += array2.Length;
		}
		return array;
	}

	private static byte[] DecompressZipEntry(ZipInputStream zipStream)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] array = new byte[4096];
		int num;
		do
		{
			num = zipStream.Read(array, 0, array.Length);
			memoryStream.Write(array, 0, num);
		}
		while (num > 0);
		return memoryStream.ToArray();
	}
}
[AddComponentMenu("SuperSplines/Animation/Regular Animator")]
