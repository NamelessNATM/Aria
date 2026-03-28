// Extracted from Monolith
	public enum VAlignment
	{
		MIDDLE,
		TOP,
		BOTTOM
	}

	public Vector2 border;

	public bool fitAll;

	public HAlignment horizontalAlignment;

	public VAlignment verticalAlignment;

	private UITexture tex;

	private Vector2 size = Vector2.zero;

	private HAlignment lastHorizontalAlignment;

	private VAlignment lastVerticalAlignment;

	public Vector4 AspectRatios
	{
		get
		{
			Texture texture = tex.material.GetTexture("_MaskTex");
			float num = (float)texture.width / (float)texture.height * ((float)tex.height / (float)tex.width);
			Vector4 result = new Vector4(1f, 1f);
			if (num >= 1f)
			{
				if (fitAll)
				{
					result.y = num;
				}
				else
				{
					result.x = 1f / num;
				}
			}
			else if (fitAll)
			{
				result.x = 1f / num;
			}
			else
			{
				result.y = num;
			}
			switch (horizontalAlignment)
			{
			case HAlignment.MIDDLE:
				result.z = (1f - result.x) / 2f;
				break;
			case HAlignment.LEFT:
				result.z = 0f;
				break;
			case HAlignment.RIGHT:
				result.z = 1f - result.x;
				break;
			}
			switch (verticalAlignment)
			{
			case VAlignment.MIDDLE:
				result.w = (1f - result.y) / 2f;
				break;
			case VAlignment.BOTTOM:
				result.w = 0f;
				break;
			case VAlignment.TOP:
				result.w = 1f - result.y;
				break;
			}
			return result;
		}
	}

	private void Awake()
	{
		tex = GetComponent<UITexture>();
	}

	private void OnEnable()
	{
		UpdateTexture();
	}

	private void UpdateTexture()
	{
		Material material = tex.material;
		Texture texture = material.GetTexture("_MaskTex");
		size = tex.localSize;
		Vector4 one = Vector4.one;
		if (size.x > border.x && size.y > border.y)
		{
			one.x = ((float)texture.width - border.x * 2f) / (size.x - border.x * 2f);
			one.y = ((float)texture.height - border.y * 2f) / (size.y - border.y * 2f);
		}
		material.SetVector("_Ratios", one);
		material.SetVector("_Aspect", AspectRatios);
		material.SetVector("_Border", new Vector4(border.x, border.y));
		material.SetVector("_Corners", new Vector4((float)texture.width - border.x, (float)texture.height - border.y, size.x - border.x, size.y - border.y));
		material.SetVector("_Sizes", new Vector4(texture.width, texture.height, size.x, size.y));
		tex.panel.Refresh();
	}
}
