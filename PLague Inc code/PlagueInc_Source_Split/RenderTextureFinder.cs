// Extracted from Monolith
public class RenderTextureFinder : MonoBehaviour
{
	public Material renderTextureMaterial;

	private void Awake()
	{
		UITexture component = GetComponent<UITexture>();
		component.material = renderTextureMaterial;
	}
}
[RequireComponent(typeof(UIPanel))]
