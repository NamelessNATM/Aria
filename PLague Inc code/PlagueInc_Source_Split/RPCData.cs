// Extracted from Monolith
	public class RPCData
	{
		private const byte ENUM_VALUE = 0;

		private const byte INT_VALUE = 1;

		private const byte FLOAT_VALUE = 2;

		private const byte STRING_VALUE = 3;

		private const byte BOOL_VALUE = 4;

		private const byte PLAYER_VALUE = 5;

		private const byte LONG_VALUE = 6;

		private const byte DOUBLE_VALUE = 7;

		private const byte ARRAY_VALUE = 8;

		private const byte VECTOR_VALUE = 9;

		private const byte COLOR_VALUE = 10;

		private const byte ENUM_INT_VALUE = 11;

		private const byte BYTE_VALUE = 12;

		public byte viewID;

		public string method = string.Empty;

		public RPCTarget target = RPCTarget.Invalid;

		public object[] parameters;

		public NetworkChannel channel = NetworkChannel.Invalid;

		public IPlayerInfo owner;

		[NonSerialized]
		private static List<RPCData> cache = new List<RPCData>();

		private RPCData()
		{
		}

		public static RPCData Create()
		{
			if (cache.Count > 0)
			{
				RPCData rPCData = cache[0];
				rPCData.viewID = 0;
				rPCData.method = string.Empty;
				rPCData.target = RPCTarget.Invalid;
				rPCData.parameters = null;
				rPCData.channel = NetworkChannel.Invalid;
				cache.RemoveAt(0);
				return rPCData;
			}
			return new RPCData();
		}

		public void Recycle()
		{
			cache.Add(this);
		}

		public static void TrimMethodParameters(ref RPCData rpcData)
		{
			if (rpcData == null)
			{
				return;
			}
			for (int i = 0; i < rpcData.parameters.Length; i++)
			{
				object obj = rpcData.parameters[i];
				if (obj is IPlayerInfo)
				{
					RPCPlayerInfoStub rPCPlayerInfoStub = new RPCPlayerInfoStub();
					rPCPlayerInfoStub.playerID = ((IPlayerInfo)obj).PlayerID;
					rpcData.parameters[i] = rPCPlayerInfoStub;
				}
			}
		}

		public static void ExpandMethodParameters(ref RPCData rpcData, INetwork network)
		{
			if (rpcData == null || !(network != null))
			{
				return;
			}
			for (int i = 0; i < rpcData.parameters.Length; i++)
			{
				object obj = rpcData.parameters[i];
				if (obj is RPCPlayerInfoStub)
				{
					string playerID = ((RPCPlayerInfoStub)obj).playerID;
					IPlayerInfo playerInfo = network.GetPlayerInfo(playerID);
					rpcData.parameters[i] = playerInfo;
				}
			}
		}

		public override string ToString()
		{
			string text = string.Empty;
			for (int i = 0; i < parameters.Length; i++)
			{
				if (i > 0)
				{
					text += ", ";
				}
				if (parameters[i] == null)
				{
					text += "null";
					continue;
				}
				string text2 = text;
				text = text2 + CUtils.GetFriendlyTypeName(parameters[i].GetType()) + " " + parameters[i];
			}
			return "INetworkView[" + viewID + "]." + method + "(" + text + ") C" + channel;
		}

		public byte[] Serialize()
		{
			byte[] array = new byte[4096];
			int offset = 0;
			offset = Encode(viewID, array, offset);
			offset = EncodeEnum((byte)channel, array, offset);
			offset = EncodeEnum((byte)target, array, offset);
			offset = Encode((byte)NetworkRPCCache.instance.GetMethodID(method), array, offset);
			offset = Encode(parameters, array, offset);
			byte[] array2 = new byte[offset];
			Buffer.BlockCopy(array, 0, array2, 0, offset);
			string text = DataPacket.GenerateHash(array2, HashingAlgorithm.RIPEMD160);
			text = text.Substring(0, 4);
			int num = Encode(text, array, 0);
			byte[] array3 = new byte[offset + num];
			Buffer.BlockCopy(array, 0, array3, 0, num);
			Buffer.BlockCopy(array2, 0, array3, num, array2.Length);
			return array3;
		}

		public static RPCData Unserialize(byte[] hashedData)
		{
			int num = 0;
			num = Decode(out string str, hashedData, 0);
			byte[] array = new byte[hashedData.Length - num];
			Buffer.BlockCopy(hashedData, num, array, 0, array.Length);
			string text = DataPacket.GenerateHash(array, HashingAlgorithm.RIPEMD160);
			text = text.Substring(0, 4);
			if (text != str)
			{
				UnityEngine.Debug.LogError("Hash mismatch: '" + text + "' from bytes, '" + str + "' in packet");
				return null;
			}
			int offset = 0;
			RPCData rPCData = Create();
			offset = Decode(out rPCData.viewID, array, offset);
			offset = DecodeEnum(out byte i, array, offset);
			rPCData.channel = (NetworkChannel)i;
			offset = DecodeEnum(out byte i2, array, offset);
			rPCData.target = (RPCTarget)i2;
			offset = Decode(out byte i3, array, offset);
			rPCData.method = NetworkRPCCache.instance.GetMethodName(i3);
			try
			{
				offset = Decode(out rPCData.parameters, array, offset);
				return rPCData;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(string.Concat("Error ", ex, " decoding RPC PARAMETERS: METHOD: ", rPCData.method));
				return rPCData;
			}
		}

		private static int EncodeEnum(byte e, byte[] buffer, int offset)
		{
			buffer[offset++] = 0;
			byte[] array = new byte[1] { e };
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			Buffer.BlockCopy(array, 0, buffer, offset, array.Length);
			offset += array.Length;
			return offset;
		}

		private static int DecodeEnum(out byte i, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 0)
			{
				UnityEngine.Debug.LogError("Expected ENUM_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 1;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			i = array[0];
			return offset;
		}

		private static int EncodeEnum(int e, byte[] buffer, int offset)
		{
			buffer[offset++] = 11;
			byte[] bytes = BitConverter.GetBytes(e);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			return offset;
		}

		private static int DecodeEnum(out int i, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 11)
			{
				UnityEngine.Debug.LogError("Expected ENUM_INT_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 1;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			i = BitConverter.ToInt32(array, 0);
			return offset;
		}

		private static int Encode(byte i, byte[] buffer, int offset)
		{
			buffer[offset++] = 12;
			byte[] array = new byte[1] { i };
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			Buffer.BlockCopy(array, 0, buffer, offset, array.Length);
			offset += array.Length;
			return offset;
		}

		private static int Decode(out byte i, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 12)
			{
				UnityEngine.Debug.LogError("Expected BYTE_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 1;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			i = array[0];
			return offset;
		}

		private static int Encode(int i, byte[] buffer, int offset)
		{
			buffer[offset++] = 1;
			byte[] bytes = BitConverter.GetBytes(i);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			return offset;
		}

		private static int Decode(out int i, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 1)
			{
				UnityEngine.Debug.LogError("Expected INT_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 4;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			i = BitConverter.ToInt32(array, 0);
			return offset;
		}

		private static int Encode(long l, byte[] buffer, int offset)
		{
			buffer[offset++] = 6;
			byte[] bytes = BitConverter.GetBytes(l);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			return offset;
		}

		private static int Decode(out long l, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 6)
			{
				UnityEngine.Debug.LogError("Expected LONG_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 8;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			l = BitConverter.ToInt64(array, 0);
			return offset;
		}

		private static int Encode(float f, byte[] buffer, int offset)
		{
			buffer[offset++] = 2;
			byte[] bytes = BitConverter.GetBytes(f);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			return offset;
		}

		private static int Decode(out float f, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 2)
			{
				UnityEngine.Debug.LogError("Expected FLOAT_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 4;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			f = BitConverter.ToSingle(array, 0);
			return offset;
		}

		private static int Encode(double d, byte[] buffer, int offset)
		{
			buffer[offset++] = 7;
			byte[] bytes = BitConverter.GetBytes(d);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			return offset;
		}

		private static int Decode(out double d, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 7)
			{
				UnityEngine.Debug.LogError("Expected DOUBLE_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 8;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			d = BitConverter.ToDouble(array, 0);
			return offset;
		}

		private static int Encode(bool b, byte[] buffer, int offset)
		{
			buffer[offset++] = 4;
			byte[] bytes = BitConverter.GetBytes(b);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			return offset;
		}

		private static int Decode(out bool b, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 4)
			{
				UnityEngine.Debug.LogError("Expected BOOL_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 1;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			b = BitConverter.ToBoolean(array, 0);
			return offset;
		}

		private static int Encode(Vector3 vec, byte[] buffer, int offset)
		{
			buffer[offset++] = 9;
			byte[] bytes = BitConverter.GetBytes(vec.x);
			byte[] bytes2 = BitConverter.GetBytes(vec.y);
			byte[] bytes3 = BitConverter.GetBytes(vec.z);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes2);
			}
			Buffer.BlockCopy(bytes2, 0, buffer, offset, bytes2.Length);
			offset += bytes2.Length;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes3);
			}
			Buffer.BlockCopy(bytes3, 0, buffer, offset, bytes3.Length);
			offset += bytes3.Length;
			return offset;
		}

		private static int Decode(out Vector3 vec, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 9)
			{
				UnityEngine.Debug.LogError("Expected VECTOR_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			vec = Vector3.zero;
			int num = 4;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			vec.x = BitConverter.ToSingle(array, 0);
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			vec.y = BitConverter.ToSingle(array, 0);
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			vec.z = BitConverter.ToSingle(array, 0);
			return offset;
		}

		private static int Encode(Color col, byte[] buffer, int offset)
		{
			buffer[offset++] = 10;
			byte[] bytes = BitConverter.GetBytes(col.r);
			byte[] bytes2 = BitConverter.GetBytes(col.g);
			byte[] bytes3 = BitConverter.GetBytes(col.b);
			byte[] bytes4 = BitConverter.GetBytes(col.a);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes2);
			}
			Buffer.BlockCopy(bytes2, 0, buffer, offset, bytes2.Length);
			offset += bytes2.Length;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes3);
			}
			Buffer.BlockCopy(bytes3, 0, buffer, offset, bytes3.Length);
			offset += bytes3.Length;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes4);
			}
			Buffer.BlockCopy(bytes4, 0, buffer, offset, bytes4.Length);
			offset += bytes4.Length;
			return offset;
		}

		private static int Decode(out Color col, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 10)
			{
				UnityEngine.Debug.LogError("Expected VECTOR_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			col = new Color(0f, 0f, 0f, 0f);
			int num = 4;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			col.r = BitConverter.ToSingle(array, 0);
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			col.g = BitConverter.ToSingle(array, 0);
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			col.b = BitConverter.ToSingle(array, 0);
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			col.a = BitConverter.ToSingle(array, 0);
			return offset;
		}

		private static int Encode(RPCPlayerInfoStub player, byte[] buffer, int offset)
		{
			buffer[offset++] = 5;
			string s = "-1";
			if (player != null)
			{
				s = player.playerID;
			}
			int byteCount = Encoding.UTF8.GetByteCount(s);
			byte[] bytes = BitConverter.GetBytes(byteCount);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			byte[] bytes2 = Encoding.UTF8.GetBytes(s);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes2);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			Buffer.BlockCopy(bytes2, 0, buffer, offset, bytes2.Length);
			offset += bytes2.Length;
			return offset;
		}

		private static int Decode(out RPCPlayerInfoStub player, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 5)
			{
				UnityEngine.Debug.LogError("Expected PLAYER_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 4;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			int num2 = BitConverter.ToInt32(array, 0);
			string @string = Encoding.UTF8.GetString(buffer, offset, num2);
			offset += num2;
			player = new RPCPlayerInfoStub();
			player.playerID = @string;
			return offset;
		}

		private static int Encode(string str, byte[] buffer, int offset)
		{
			buffer[offset++] = 3;
			byte[] bytes = BitConverter.GetBytes(Encoding.UTF8.GetByteCount(str));
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			byte[] bytes2 = Encoding.UTF8.GetBytes(str);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes2);
			}
			Buffer.BlockCopy(bytes, 0, buffer, offset, bytes.Length);
			offset += bytes.Length;
			Buffer.BlockCopy(bytes2, 0, buffer, offset, bytes2.Length);
			offset += bytes2.Length;
			return offset;
		}

		private static int Decode(out string str, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 3)
			{
				UnityEngine.Debug.LogError("Expected STRING_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int num = 4;
			byte[] array = new byte[num];
			Buffer.BlockCopy(buffer, offset, array, 0, num);
			offset += num;
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			int num2 = BitConverter.ToInt32(array, 0);
			str = Encoding.UTF8.GetString(buffer, offset, num2);
			offset += num2;
			return offset;
		}

		private static int Encode(object[] arr, byte[] buffer, int offset)
		{
			buffer[offset++] = 8;
			offset = Encode(arr.Length, buffer, offset);
			for (int i = 0; i < arr.Length; i++)
			{
				Type type = arr[i].GetType();
				if (type.IsEnum)
				{
					offset = EncodeEnum((byte)arr[i], buffer, offset);
				}
				else if (type.IsArray)
				{
					Array array = (Array)arr[i];
					object[] array2 = new object[array.Length];
					Array.Copy(array, array2, array.Length);
					offset = Encode(array2, buffer, offset);
				}
				else if (type == typeof(float))
				{
					offset = Encode((float)arr[i], buffer, offset);
				}
				else if (type == typeof(int))
				{
					offset = Encode((int)arr[i], buffer, offset);
				}
				else if (type == typeof(bool))
				{
					offset = Encode((bool)arr[i], buffer, offset);
				}
				else if (type == typeof(long))
				{
					offset = Encode((long)arr[i], buffer, offset);
				}
				else if (type == typeof(double))
				{
					offset = Encode((double)arr[i], buffer, offset);
				}
				else if (type == typeof(RPCPlayerInfoStub))
				{
					offset = Encode((RPCPlayerInfoStub)arr[i], buffer, offset);
				}
				else if (type == typeof(string))
				{
					offset = Encode((string)arr[i], buffer, offset);
				}
				else if (type == typeof(Vector3))
				{
					offset = Encode((Vector3)arr[i], buffer, offset);
				}
				else if (type == typeof(Color))
				{
					offset = Encode((Color)arr[i], buffer, offset);
				}
				else
				{
					UnityEngine.Debug.LogError("Unable to encode: " + type);
				}
			}
			return offset;
		}

		private static int Decode(out object[] arr, byte[] buffer, int offset)
		{
			if (buffer[offset++] != 8)
			{
				UnityEngine.Debug.LogError("Expected ARRAY_VALUE at " + (offset - 1) + " got '" + buffer[offset - 1] + "'");
			}
			int i = 0;
			offset = Decode(out i, buffer, offset);
			arr = new object[i];
			for (int j = 0; j < i; j++)
			{
				byte b = buffer[offset];
				switch (b)
				{
				case 0:
				{
					offset = DecodeEnum(out byte i4, buffer, offset);
					arr[j] = i4;
					break;
				}
				case 11:
				{
					offset = DecodeEnum(out int i3, buffer, offset);
					arr[j] = i3;
					break;
				}
				case 8:
				{
					offset = Decode(out object[] arr2, buffer, offset);
					arr[j] = arr2;
					break;
				}
				case 2:
				{
					offset = Decode(out float f, buffer, offset);
					arr[j] = f;
					break;
				}
				case 1:
				{
					offset = Decode(out int i2, buffer, offset);
					arr[j] = i2;
					break;
				}
				case 4:
				{
					offset = Decode(out bool b2, buffer, offset);
					arr[j] = b2;
					break;
				}
				case 6:
				{
					offset = Decode(out long l, buffer, offset);
					arr[j] = l;
					break;
				}
				case 7:
				{
					offset = Decode(out double d, buffer, offset);
					arr[j] = d;
					break;
				}
				case 5:
				{
					offset = Decode(out RPCPlayerInfoStub player, buffer, offset);
					arr[j] = player;
					break;
				}
				case 3:
				{
					offset = Decode(out string str, buffer, offset);
					arr[j] = str;
					break;
				}
				case 9:
				{
					offset = Decode(out Vector3 vec, buffer, offset);
					arr[j] = vec;
					break;
				}
				case 10:
				{
					offset = Decode(out Color col, buffer, offset);
					arr[j] = col;
					break;
				}
				default:
					UnityEngine.Debug.LogError("Unable to decode: " + b);
					return offset;
				}
			}
			return offset;
		}
	}
}
[Serializable]
