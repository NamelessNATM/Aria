// Extracted from Monolith
public class TooltipMinimapObject : TooltipBase
{
	public LayerMask tooltipLayer;

	public RenderTexSlice minimapRender;

	private Camera uiCamera;

	private Camera minimapCamera;

	private string format = "{0}: {1}";

	[Range(0f, 3f)]
	public int decimalPlaces = 1;

	[Header("Localisation Tags")]
	public string standardTag = "IG_MouseOver_Help_World_Screen_Country_Status";

	public string zombiesTag = "IG_MouseOver_Help_World_Screen_Country_Status_Necroa";

	public string simianTag = "IG_MouseOver_Help_World_Screen_Country_Status_Simian";

	private MiniMapController Minimap { get; set; }

	public bool Apes { get; set; }

	public override string Text
	{
		get
		{
			Vector3 vector = TraceHit();
			Vector4 aspectRatios = minimapRender.AspectRatios;
			float num = Minimap.camera.pixelWidth;
			float num2 = Minimap.camera.pixelHeight;
			Vector3 point = new Vector3(vector.x * num * aspectRatios.x + num * aspectRatios.z, vector.y * num2 * aspectRatios.y + num2 * aspectRatios.w);
			if (Minimap.CountryUnderPoint(point, out var country))
			{
				string text = CLocalisationManager.GetText(country.name);
				Variables = TooltipCountryStatusObject.CountryStatus(country, decimalPlaces);
				return string.Format(format, text, base.Text);
			}
			return string.Empty;
		}
	}

	public void Start()
	{
		Minimap = GameObject.Find("/RenderCameras/MiniMapCamera/MiniMap").GetComponent<MiniMapController>();
	}

	public Vector3 TraceHit()
	{
		Vector3 vector = base.transform.position - GetComponent<Collider>().bounds.extents;
		Ray ray = CUIManager.instance.NGUICamera.ScreenPointToRay(Input.mousePosition);
		if (Physics.Raycast(ray, out var hitInfo, float.PositiveInfinity, tooltipLayer))
		{
			Vector3 vector2 = hitInfo.point - vector;
			Vector3 result = new Vector3(vector2.x / GetComponent<Collider>().bounds.size.x, vector2.y / GetComponent<Collider>().bounds.size.y);
			return result;
		}
		return Vector3.zero;
	}

	public override bool Refresh()
	{
		if (CInterfaceManager.ZombiesActive)
		{
			LocalisationTag = zombiesTag;
		}
		else if (Apes)
		{
			LocalisationTag = simianTag;
		}
		else
		{
			LocalisationTag = standardTag;
		}
		return true;
	}
}
