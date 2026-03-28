// Extracted from Monolith
public class CameraSnapshot : MonoBehaviour
{
	private int ssn;

	public RenderTexture source;

	private void Awake()
	{
		ssn = 0;
	}

	private void Update()
	{
		if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.S) && !(source == null))
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = source;
			Texture2D texture2D = new Texture2D(source.width, source.height, TextureFormat.ARGB32, mipmap: false);
			texture2D.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
			texture2D.Apply();
			byte[] bytes = texture2D.EncodeToPNG();
			File.WriteAllBytes(Application.dataPath + "/screenshots/screenshot_" + ssn + ".png", bytes);
			UnityEngine.Debug.Log("snapshot sucess: " + Application.dataPath + "/screenshots/screenshot_" + UnityEngine.Random.Range(0, 1024) + ssn.ToString() + ".png");
			RenderTexture.active = active;
			UnityEngine.Object.Destroy(texture2D);
		}
	}
}
