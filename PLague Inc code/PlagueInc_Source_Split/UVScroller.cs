// Extracted from Monolith
public class UVScroller : MonoBehaviour
{
	public float scrollSpeed = 0.1f;

	private float offset;

	private bool doneDepth;

	private Camera camera;

	private Material material;

	private void Awake()
	{
		camera = Camera.main;
		material = GetComponent<Renderer>().material;
	}

	private void Update()
	{
		if (material.shader.isSupported && !doneDepth && (bool)camera)
		{
			doneDepth = true;
			camera.depthTextureMode |= DepthTextureMode.Depth;
		}
		offset = Time.time * scrollSpeed;
		material.SetTextureOffset("_MainTex", new Vector2(offset / 10f, offset));
	}
}
