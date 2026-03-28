// Extracted from Monolith
public static class XMLManager
{
	public static T LoadXMLData<T>(string tutorialData)
	{
		if (string.IsNullOrEmpty(tutorialData))
		{
			return default(T);
		}
		byte[] bytes = Encoding.UTF8.GetBytes(tutorialData);
		MemoryStream memoryStream = new MemoryStream(bytes);
		XmlReader xmlReader = XmlReader.Create(memoryStream);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		T result = (T)xmlSerializer.Deserialize(xmlReader);
		memoryStream.Close();
		return result;
	}
}
