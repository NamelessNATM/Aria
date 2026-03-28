// Extracted from Monolith
	public class DataPacket
	{
		public byte[] data;

		public string packetType = string.Empty;

		public ProtocolType networkProtocolType = ProtocolType.Invalid;

		public HashingAlgorithm hashAlgorithm;

		protected string saltedHash;

		[NonSerialized]
		public static readonly string saltString = "com.aurochdigital.ndemic";

		public DataPacket(ProtocolType protocolType, byte[] serializedObjectBuffer, string packetType, string saltedHash, HashingAlgorithm hashAlgorithm)
		{
			networkProtocolType = protocolType;
			data = serializedObjectBuffer;
			this.packetType = packetType;
			this.saltedHash = saltedHash;
			this.hashAlgorithm = hashAlgorithm;
		}

		public static string GenerateHash(byte[] buffer, HashingAlgorithm hashAlgorithm)
		{
			return HashGenerator.GenerateHash(hashAlgorithm, buffer, saltString);
		}

		public static byte[] GenerateAndSerialize(ProtocolType protocolType, object forObject, string packetType, HashingAlgorithm hashAlgorithm = HashingAlgorithm.MD5)
		{
			//Discarded unreachable code: IL_00ce, IL_00e2, IL_00f6, IL_010b
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			SurrogateSelector surrogateSelector = new SurrogateSelector();
			surrogateSelector.AddSurrogate(typeof(Color), new StreamingContext(StreamingContextStates.All), new ColorSerializationSurrogate());
			surrogateSelector.AddSurrogate(typeof(Vector3), new StreamingContext(StreamingContextStates.All), new Vector3SerializationSurrogate());
			surrogateSelector.AddSurrogate(typeof(CSteamID), new StreamingContext(StreamingContextStates.All), new CSteamIDSerializationSurrogate());
			binaryFormatter.SurrogateSelector = surrogateSelector;
			string empty = string.Empty;
			byte[] array = null;
			try
			{
				using MemoryStream memoryStream = new MemoryStream();
				binaryFormatter.Serialize(memoryStream, forObject);
				empty = HashGenerator.GenerateHash(hashAlgorithm, memoryStream.GetBuffer(), saltString);
				array = memoryStream.GetBuffer();
				using MemoryStream memoryStream2 = new MemoryStream();
				DataPacket graph = new DataPacket(protocolType, array, packetType, empty, hashAlgorithm);
				binaryFormatter.Serialize(memoryStream2, graph);
				return memoryStream2.GetBuffer();
			}
			catch (SerializationException ex)
			{
				UnityEngine.Debug.LogError(ex.Message);
				throw;
			}
			finally
			{
			}
		}

		public static object Deserialize(DataPacket packet)
		{
			//Discarded unreachable code: IL_00dd, IL_00ef, IL_0104
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			SurrogateSelector surrogateSelector = new SurrogateSelector();
			surrogateSelector.AddSurrogate(typeof(Color), new StreamingContext(StreamingContextStates.All), new ColorSerializationSurrogate());
			surrogateSelector.AddSurrogate(typeof(Vector3), new StreamingContext(StreamingContextStates.All), new Vector3SerializationSurrogate());
			surrogateSelector.AddSurrogate(typeof(CSteamID), new StreamingContext(StreamingContextStates.All), new CSteamIDSerializationSurrogate());
			binaryFormatter.SurrogateSelector = surrogateSelector;
			try
			{
				using MemoryStream memoryStream = new MemoryStream();
				string value = HashGenerator.GenerateHash(packet.hashAlgorithm, packet.data, saltString);
				if (packet.saltedHash.Equals(value))
				{
					memoryStream.Write(packet.data, 0, packet.data.Length);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					return binaryFormatter.Deserialize(memoryStream);
				}
				UnityEngine.Debug.Log("Data integrity failed");
				return null;
			}
			catch (SerializationException ex)
			{
				UnityEngine.Debug.LogError(ex.Message);
				throw;
			}
			finally
			{
			}
		}

		public static DataPacket RegeneratePacket(byte[] data)
		{
			//Discarded unreachable code: IL_009e, IL_00b0, IL_00c3
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			SurrogateSelector surrogateSelector = new SurrogateSelector();
			surrogateSelector.AddSurrogate(typeof(Color), new StreamingContext(StreamingContextStates.All), new ColorSerializationSurrogate());
			surrogateSelector.AddSurrogate(typeof(Vector3), new StreamingContext(StreamingContextStates.All), new Vector3SerializationSurrogate());
			surrogateSelector.AddSurrogate(typeof(CSteamID), new StreamingContext(StreamingContextStates.All), new CSteamIDSerializationSurrogate());
			binaryFormatter.SurrogateSelector = surrogateSelector;
			try
			{
				using MemoryStream memoryStream = new MemoryStream();
				memoryStream.Write(data, 0, data.Length);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				return (DataPacket)binaryFormatter.Deserialize(memoryStream);
			}
			catch (SerializationException ex)
			{
				UnityEngine.Debug.LogError(ex.Message);
				throw;
			}
			finally
			{
			}
		}
	}
