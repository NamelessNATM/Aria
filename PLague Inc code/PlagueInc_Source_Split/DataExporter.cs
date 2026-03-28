// Extracted from Monolith
public class DataExporter
{
	public static string SerializeData<T>(T obj, string sectionName, string seperator = ":") where T : class, new()
	{
		Type type = obj.GetType();
		FieldInfo[] fields = type.GetFields();
		string text = "\n";
		string text2 = " ";
		string value = "_";
		string text3 = sectionName + seperator + text;
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			string name = fieldInfo.Name;
			char[] source = name.ToCharArray();
			char c = source.First((char o) => char.IsUpper(o));
			int startIndex = name.IndexOf(c);
			name = name.Replace(c, char.ToLower(c));
			name = name.Insert(startIndex, value);
			string text4 = text3;
			text3 = text4 + text2 + name + seperator + fieldInfo.GetValue(obj).ToString() + text;
		}
		return text3;
	}

	public static string SerializeDataHash<T>(Dictionary<string, T> hash, string sectionName, string idVar = "id", string seperator = ":") where T : class, new()
	{
		Type typeFromHandle = typeof(T);
		FieldInfo[] fields = typeFromHandle.GetFields();
		PropertyInfo[] properties = typeFromHandle.GetProperties();
		int num = properties.Length;
		int num2 = fields.Length;
		string text = "\n";
		string text2 = " ";
		string value = "_";
		string text3 = sectionName + seperator + text;
		foreach (T value2 in hash.Values)
		{
			FieldInfo field = typeFromHandle.GetField(idVar);
			if (field != null)
			{
				string text4 = text3;
				text3 = text4 + text + text2 + field.GetValue(value2).ToString() + seperator + text;
			}
			FieldInfo[] array = fields;
			foreach (FieldInfo fieldInfo in array)
			{
				string text5 = fieldInfo.Name;
				char[] source = text5.ToCharArray();
				char c = source.FirstOrDefault((char o) => char.IsUpper(o));
				if (c != 0)
				{
					int startIndex = text5.IndexOf(c);
					text5 = text5.Replace(c, char.ToLower(c));
					text5 = text5.Insert(startIndex, value);
				}
				string text4 = text3;
				text3 = text4 + text2 + text2 + text5 + seperator + fieldInfo.GetValue(value2).ToString() + text;
			}
		}
		return text3;
	}
}
[XmlRoot("GameEvent")]
