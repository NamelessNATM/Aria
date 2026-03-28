// Extracted from Monolith
	public static class HashGenerator
	{
		public static string GenerateHash(HashingAlgorithm algorithmType, byte[] originalDataBuffer, string salt)
		{
			HashAlgorithm hashAlgorithm = algorithmType switch
			{
				HashingAlgorithm.MD5 => MD5.Create(), 
				HashingAlgorithm.SHA1 => SHA1.Create(), 
				HashingAlgorithm.SHA256 => SHA256.Create(), 
				HashingAlgorithm.SHA384 => SHA384.Create(), 
				HashingAlgorithm.SHA512 => SHA512.Create(), 
				HashingAlgorithm.RIPEMD160 => RIPEMD160.Create(), 
				_ => MD5.Create(), 
			};
			byte[] bytes = GetBytes(salt);
			byte[] array = new byte[originalDataBuffer.Length + bytes.Length];
			Buffer.BlockCopy(originalDataBuffer, 0, array, 0, originalDataBuffer.Length);
			Buffer.BlockCopy(bytes, 0, array, originalDataBuffer.Length, bytes.Length);
			byte[] inArray = hashAlgorithm.ComputeHash(array);
			return Convert.ToBase64String(inArray);
		}

		private static byte[] GetBytes(string str)
		{
			byte[] array = new byte[str.Length * 2];
			Buffer.BlockCopy(str.ToCharArray(), 0, array, 0, array.Length);
			return array;
		}
	}
}
public abstract class INetwork : MonoBehaviour
{
