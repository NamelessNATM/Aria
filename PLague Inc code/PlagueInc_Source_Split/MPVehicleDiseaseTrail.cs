// Extracted from Monolith
public class MPVehicleDiseaseTrail : MonoBehaviour
{
	private const float FADE_SPEED = 0.2f;

	public string source;

	public string destination;

	private CountryView sourceView;

	private CountryView destinationView;

	public Vehicle.EVehicleType type;

	public GameObject rendered;

	public LineRenderer lineRenderer;

	public Spline spline;

	private bool straightLine;

	private float straightLineDistance;

	private bool visible;

	private float alpha;

	private bool fadingIn;

	private bool fadingOut;

	private DiseaseColourSet colourSet;

	public void SetupStraightLine(Country source, Country destination, Vehicle.EVehicleType type)
	{
		if (type == Vehicle.EVehicleType.Airplane)
		{
			this.source = source.id;
			this.destination = destination.id;
			Vector3 vector = spline.SplineNodes[1].Position - spline.SplineNodes[0].Position;
			straightLine = true;
			straightLineDistance = vector.magnitude;
			sourceView = CInterfaceManager.instance.GetCountryView(source.id);
			destinationView = CInterfaceManager.instance.GetCountryView(destination.id);
			base.transform.position = sourceView.mpAirport.transform.position + vector / 2f;
			spline.SplineNodes[0].Position = sourceView.mpAirport.transform.position;
			spline.SplineNodes[1].Position = destinationView.mpAirport.transform.position;
			Initialise();
		}
		else
		{
			UnityEngine.Debug.LogError("Cannot set up a straight line disease trail for non-aircraft.");
		}
	}

	private void Start()
	{
		if (!sourceView)
		{
			sourceView = CInterfaceManager.instance.GetCountryView(source);
		}
		if (!sourceView)
		{
			UnityEngine.Debug.LogError("Could not find destination: '" + destination + "'");
		}
		sourceView.mpVehicleDiseaseTrails.Add(this);
		if (!destinationView)
		{
			destinationView = CInterfaceManager.instance.GetCountryView(destination);
		}
		if (!destinationView)
		{
			UnityEngine.Debug.LogError("Could not find destination: '" + destination + "'");
		}
		destinationView.mpVehicleDiseaseTrails.Add(this);
		SetSplinePoints();
	}

	public void Initialise()
	{
		visible = false;
		rendered.SetActive(value: false);
		fadingOut = (fadingIn = false);
	}

	private void Update()
	{
		if (fadingIn)
		{
			alpha += Time.deltaTime * 0.2f;
			if (alpha > 1f)
			{
				alpha = 1f;
				fadingIn = false;
			}
			Color infectedColour = colourSet.infectedColour;
			infectedColour.a = alpha;
			UpdateColour(infectedColour);
		}
		else if (fadingOut)
		{
			alpha -= Time.deltaTime;
			if (alpha < 0f)
			{
				alpha = 0f;
				fadingOut = false;
				rendered.SetActive(value: false);
			}
			Color infectedColour2 = colourSet.infectedColour;
			infectedColour2.a = alpha;
			UpdateColour(infectedColour2);
		}
	}

	private void UpdateColour(Color c)
	{
		lineRenderer.SetColors(c, c);
	}

	private void SetSplinePoints()
	{
		int num = Mathf.CeilToInt(Mathf.Clamp(spline.Length / 0.4f, 2f, 100f));
		if (straightLine)
		{
			num = 2;
		}
		float num2 = 1f / (float)(num - 1);
		float num3 = 0f;
		lineRenderer.SetVertexCount(num);
		for (int i = 0; i < num; i++)
		{
			lineRenderer.SetPosition(i, spline.GetPositionOnSpline(num3));
			num3 += num2;
		}
		Vector2 mainTextureScale = lineRenderer.material.mainTextureScale;
		mainTextureScale.x = num * 2;
		if (straightLine)
		{
			mainTextureScale.x = straightLineDistance * 8f;
		}
		lineRenderer.material.mainTextureScale = mainTextureScale;
		base.gameObject.SetActive(value: true);
	}

	public void TrailUpdate()
	{
		MultiplayerGame multiplayerGame = CGameManager.game as MultiplayerGame;
		if (!multiplayerGame)
		{
			return;
		}
		if (multiplayerGame.IsSPContinue || multiplayerGame.IsReplayActive)
		{
			if (alpha > 0f)
			{
				alpha = 0f;
				fadingOut = false;
				fadingIn = false;
				rendered.SetActive(value: false);
			}
		}
		else
		{
			if (!destinationView || !sourceView)
			{
				return;
			}
			int diseaseID = 0;
			if (CInterfaceManager.instance != null && CInterfaceManager.instance.localPlayerDisease != null && CInterfaceManager.instance.localPlayerDisease.id == 0)
			{
				diseaseID = 1;
			}
			Country country = sourceView.GetCountry();
			Country country2 = destinationView.GetCountry();
			bool flag = false;
			if (DiseaseTrailParticles.instance.HasDiseaseOnRoute(diseaseID, country, country2, type))
			{
				flag = CGameManager.game.CanSeeDots(country) || CGameManager.game.CanSeeDots(country2);
			}
			if (visible != flag)
			{
				visible = flag;
				if (flag)
				{
					colourSet = CGameManager.game.GetColourSet(diseaseID);
					fadingIn = true;
					Color infectedColour = colourSet.infectedColour;
					infectedColour.a = 0f;
					UpdateColour(infectedColour);
					rendered.SetActive(value: true);
				}
				else
				{
					fadingOut = true;
				}
			}
		}
	}
}
