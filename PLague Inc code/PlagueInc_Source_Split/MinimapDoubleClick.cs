// Extracted from Monolith
public class MinimapDoubleClick : MonoBehaviour
{
	public RenderTexSlice minimapRender;

	public TooltipMinimapObject minimapTooltip;

	private Camera MinimapCamera { get; set; }

	private MiniMapController Minimap { get; set; }

	private void Start()
	{
		MinimapCamera = GameObject.Find("/RenderCameras/MiniMapCamera").GetComponent<Camera>();
		Minimap = GameObject.Find("/RenderCameras/MiniMapCamera/MiniMap").GetComponent<MiniMapController>();
		UIEventListener component = GetComponent<UIEventListener>();
		component.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(component.onDoubleClick, new UIEventListener.VoidDelegate(DoubleClicked));
	}

	private void DoubleClicked(GameObject object_)
	{
		if (CGameManager.gameType != IGame.GameType.Tutorial || !TutorialSystem.IsModuleSectionActive("World/Cure"))
		{
			Vector3 vector = minimapTooltip.TraceHit();
			Vector4 aspectRatios = minimapRender.AspectRatios;
			float num = MinimapCamera.pixelWidth;
			float num2 = MinimapCamera.pixelHeight;
			Vector3 point = new Vector3(vector.x * num * aspectRatios.x + num * aspectRatios.z, vector.y * num2 * aspectRatios.y + num2 * aspectRatios.w);
			if (Minimap.CountryUnderPoint(point, out var country))
			{
				CUIManager.instance.OpenCountryScreen(country);
			}
		}
	}
}
