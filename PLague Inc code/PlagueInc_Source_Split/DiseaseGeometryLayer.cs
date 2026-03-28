// Extracted from Monolith
public class DiseaseGeometryLayer : MonoBehaviour
{
	private Renderer[] renderers;

	private List<Renderer> colorRenderers = new List<Renderer>();

	public List<Renderer> excludeRenderers = new List<Renderer>();

	private int direction;

	private float alpha;

	private void Awake()
	{
		renderers = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < renderers.Length; i++)
		{
			if (!excludeRenderers.Contains(renderers[i]))
			{
				colorRenderers.Add(renderers[i]);
			}
			renderers[i].material.SetFloat("_AlphaOutput", 0f);
		}
	}

	public void Show()
	{
		base.gameObject.SetActive(value: true);
		if (alpha < 1f)
		{
			direction = 1;
		}
	}

	public void Hide()
	{
		if (alpha > 0f)
		{
			direction = -1;
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void HideNow()
	{
		if (renderers != null)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				if ((bool)renderers[i])
				{
					renderers[i].material.SetFloat("_AlphaOutput", 0f);
				}
			}
		}
		base.gameObject.SetActive(value: false);
	}

	public void SetColors(Color c, Color rim)
	{
		for (int i = 0; i < colorRenderers.Count; i++)
		{
			colorRenderers[i].material.SetColor("_Color", c);
			colorRenderers[i].material.SetColor("_RimColor", rim);
		}
	}

	private void Update()
	{
		if (direction != 0)
		{
			alpha += (float)direction * Time.deltaTime;
			if (direction > 0 && alpha >= 1f)
			{
				direction = 0;
				alpha = 1f;
			}
			if (direction < 0 && alpha <= 0f)
			{
				direction = 0;
				alpha = 0f;
				base.gameObject.SetActive(value: false);
			}
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].material.SetFloat("_AlphaOutput", alpha);
			}
		}
	}
}
