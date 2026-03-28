// Extracted from Monolith
public class PNGLoader : MonoBehaviour
{
	public delegate void TextureLoaded(string name, Texture2D tex);

	public static PNGLoader instance;

	public static int iconsLoading;

	private void Awake()
	{
		instance = this;
	}

	public void LocalLoadPNG(string filename, string path, TextureLoaded callback, int maxWidth = 184, int maxHeight = 184, TextureFormat format = TextureFormat.ARGB32)
	{
		StartCoroutine(CoLocalLoadPNG(filename, path, callback, maxWidth, maxHeight, format));
	}

	private IEnumerator CoLocalLoadPNG(string filename, string path, TextureLoaded callback, int maxWidth = 184, int maxHeight = 184, TextureFormat format = TextureFormat.ARGB32)
	{
		iconsLoading++;
		string filepath = Path.Combine(path, filename);
		yield return null;
		try
		{
			if (!File.Exists(filepath) && !filepath.EndsWith(".png"))
			{
				filepath += ".png";
			}
			if (File.Exists(filepath))
			{
				byte[] bytes = File.ReadAllBytes(filepath);
				iconsLoading--;
				Texture2D tex = new Texture2D(1, 1);
				tex.LoadImage(bytes);
				if ((maxWidth != -1 && tex.width > maxWidth) || (maxHeight != -1 && tex.height > maxHeight) || tex.format != format)
				{
					UnityEngine.Debug.Log("Error loading Image - Not correct format " + maxWidth + "x" + maxHeight + " " + format);
					UnityEngine.Debug.Log("Values: " + tex.width.ToString() + "x" + tex.height.ToString() + " " + tex.format);
					callback?.Invoke(filename, null);
				}
				else
				{
					callback?.Invoke(filename, tex);
				}
			}
			else
			{
				UnityEngine.Debug.Log("Error loading Image - file not found: '" + filepath + "'");
				callback?.Invoke(filename, null);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.Log("Error loading Image " + ex);
			callback?.Invoke(filename, null);
		}
	}
}
[Serializable]
