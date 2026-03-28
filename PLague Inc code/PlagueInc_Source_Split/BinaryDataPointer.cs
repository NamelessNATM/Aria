// Extracted from Monolith
	public class BinaryDataPointer
	{
		public IntPtr pointer;

		public int length;

		public GCHandle handle;

		public BinaryDataPointer(byte[] bytes)
		{
			handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
			pointer = handle.AddrOfPinnedObject();
			length = bytes.Length;
		}

		~BinaryDataPointer()
		{
			handle.Free();
		}
	}

	private static float[] triangleAreas = new float[10000];

	public static string LoadData(string name)
	{
		TextAsset textAsset = EncodedResources.Load("Data/" + name, typeof(TextAsset));
		if (!textAsset)
		{
			UnityEngine.Debug.LogError("Could not load: Resources/Data/" + name + " as text asset");
			return null;
		}
		return textAsset.text.Replace("\r\n", "\n");
	}

	public static string GetFriendlyTypeName(Type t)
	{
		if (t.IsArray)
		{
			return GetFriendlyTypeName(t.GetElementType()) + "[]";
		}
		if (t == typeof(int))
		{
			return "int";
		}
		if (t == typeof(float))
		{
			return "float";
		}
		if (t == typeof(long))
		{
			return "long";
		}
		if (t == typeof(double))
		{
			return "double";
		}
		if (t == typeof(string))
		{
			return "string";
		}
		return t.Name;
	}

	public static Vector3 GetRandomMeshPoint(int[] tris, Vector3[] verts)
	{
		if (tris.Length < 3)
		{
			UnityEngine.Debug.LogError("Invalid mesh For GetRandomMeshPoint, no triangles: " + tris);
			return Vector3.zero;
		}
		float num = 0f;
		for (int i = 0; i < tris.Length / 3; i++)
		{
			Vector3 vector = verts[tris[i * 3]];
			Vector3 vector2 = verts[tris[i * 3 + 1]];
			Vector3 vector3 = verts[tris[i * 3 + 2]];
			Vector3 lhs = vector2 - vector;
			Vector3 rhs = vector2 - vector3;
			triangleAreas[i] = Vector3.Cross(lhs, rhs).magnitude / 2f;
			num += triangleAreas[i];
		}
		int num2 = 0;
		float num3 = UnityEngine.Random.value * num;
		for (int j = 0; j < tris.Length / 3; j++)
		{
			num3 -= triangleAreas[j];
			if (num3 <= 0f)
			{
				num2 = j;
				break;
			}
		}
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		float num4 = UnityEngine.Random.value;
		if (value == 0f && value2 == 0f)
		{
			num4 = 1f;
		}
		return (verts[tris[num2 * 3]] * value + verts[tris[num2 * 3 + 1]] * value2 + verts[tris[num2 * 3 + 2]] * num4) / (value + value2 + num4);
	}

	public static string Base64Encode(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(str));
	}

	public static string Base64Encode(byte[] bytes)
	{
		return Convert.ToBase64String(bytes);
	}

	public static string Base64Decode(string str)
	{
		return Encoding.UTF8.GetString(Convert.FromBase64String(str));
	}

	public static byte[] Base64DecodeBytes(string str)
	{
		return Convert.FromBase64String(str);
	}

	public static byte[] Zip(string str)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(str);
		return CLZF2.Compress(bytes);
	}

	public static string Unzip(byte[] bytes)
	{
		return Encoding.UTF8.GetString(CLZF2.Decompress(bytes));
	}

	public static int IntRand(int min, int max)
	{
		return UnityEngine.Random.Range(min, max + 1);
	}

	public static float FloatRand(float min, float max)
	{
		return min + UnityEngine.Random.value * (max - min);
	}

	public static string SerializeVector3(Vector3 pos)
	{
		return "(" + pos.x + "," + pos.y + "," + pos.z + ")";
	}

	public static string SerializeVector3(Vector3? pos)
	{
		if (pos.HasValue)
		{
			return "(" + pos.Value.x + "," + pos.Value.y + "," + pos.Value.z + ")";
		}
		return string.Empty;
	}

	public static Vector3? UnserializeNullableVector3(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.TrimStart('(').TrimEnd(')').Split(',');
			if (array.Length != 3)
			{
				UnityEngine.Debug.LogError("Invalid vector format: '" + str + "'");
				return Vector3.zero;
			}
			if (!float.TryParse(array[0], out var result) || !float.TryParse(array[1], out var result2) || !float.TryParse(array[2], out var result3))
			{
				UnityEngine.Debug.LogError("Invalid vector format: '" + str + "'");
				return Vector3.zero;
			}
			return new Vector3(result, result2, result3);
		}
		return null;
	}

	public static Vector3 UnserializeVector3(string str)
	{
		string[] array = str.TrimStart('(').TrimEnd(')').Split(',');
		if (array.Length != 3)
		{
			UnityEngine.Debug.LogError("Invalid vector format: '" + str + "'");
			return Vector3.zero;
		}
		if (!float.TryParse(array[0], out var result) || !float.TryParse(array[1], out var result2) || !float.TryParse(array[2], out var result3))
		{
			UnityEngine.Debug.LogError("Invalid vector format: '" + str + "'");
			return Vector3.zero;
		}
		return new Vector3(result, result2, result3);
	}

	public static string FormatDate(DateTime date)
	{
		return date.ToString(CLocalisationManager.systemCulture);
	}

	public static string FormatDateShort(DateTime date)
	{
		return date.Day + "-" + date.Month + "-" + date.Year;
	}

	public static BinaryDataPointer GetDataPointer(byte[] bytes)
	{
		return new BinaryDataPointer(bytes);
	}

	public static bool IsValidScenarioText(string text)
	{
		return !string.IsNullOrEmpty(text) && text != "0";
	}

	public static string ReplaceTokens(string value, string token, string[] replacements)
	{
		int[] array = new int[replacements.Length];
		int num = -1;
		for (int i = 0; i < replacements.Length; i++)
		{
			array[i] = value.IndexOf(token, num + 1);
			num = array[i];
			if (num < 0)
			{
				break;
			}
		}
		string text = string.Empty;
		num = 0;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] >= 0)
			{
				text = text + value.Substring(num, array[j] - num) + replacements[j];
				num = array[j] + token.Length;
			}
		}
		return text + value.Substring(num);
	}

	public static List<T> GetEnumList<T>()
	{
		List<T> list = new List<T>();
		foreach (T value in Enum.GetValues(typeof(T)))
		{
			list.Add(value);
		}
		return list;
	}

	public static string SanitiseString(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		txt = txt.Replace("\r\n", "\n");
		txt = txt.Replace("\r", "\n");
		txt = txt.Replace("\n", "\\n");
		txt = txt.Replace("\"", "\\\"");
		return txt;
	}

	public static string DesanitiseString(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		txt = txt.Replace("*ret*", "\n");
		txt = txt.Replace("\\n", "\n");
		txt = txt.Replace("\\\"", "\"");
		return txt;
	}

	public static string CharacterLimit(string original, int limit, string ending)
	{
		if (original.Length > limit)
		{
			return original.Substring(0, limit - ending.Length) + ending;
		}
		return original;
	}
}
