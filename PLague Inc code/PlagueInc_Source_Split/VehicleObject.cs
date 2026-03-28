// Extracted from Monolith
public class VehicleObject : ScaleObject
{
	public Vehicle mpVehicle;

	public Country source;

	public Country destination;

	public Vehicle.EVehicleType meType;

	public Vehicle.EVehicleSubType meSType;

	protected bool arrived;

	protected Vector3 mStartPos;

	protected Vector3 mTargetPos;

	protected float mfFactor;

	protected float mfFactorSpeed;

	protected float mfDistance;

	public float diseaseDotDistance = 3f;

	protected float diseaseDotCounter;

	protected bool diseased;

	private bool trailInitialised;

	private bool isVehicleInitialised;

	private Vector3 lastTrail;

	public Color diseaseColor;

	private int maxDotsPerFrame = 30;

	private bool isTrailVisible;

	protected static Dictionary<Vehicle.EVehicleType, Dictionary<Vehicle.EVehicleSubType, List<VehicleObject>>> recycledVehicles = new Dictionary<Vehicle.EVehicleType, Dictionary<Vehicle.EVehicleSubType, List<VehicleObject>>>();

	public static float BASE_SPEED_MULTIPLIER => 0.07042254f;

	protected void InitialiseDiseaseTrail()
	{
		trailInitialised = true;
		if ((meSType == Vehicle.EVehicleSubType.Normal || meSType == Vehicle.EVehicleSubType.Unscheduled || meSType == Vehicle.EVehicleSubType.Neurax || meSType == Vehicle.EVehicleSubType.VampireHordeSlow) && (diseased || mpVehicle.infectedTotal > 0 || mpVehicle.zombieTotal > 0))
		{
			isTrailVisible = CGameManager.game.CanSeeDots(source);
		}
		lastTrail = base.transform.position;
	}

	protected void UpdateDiseaseTrail()
	{
		if (!isVehicleInitialised || !isTrailVisible)
		{
			return;
		}
		if (!trailInitialised)
		{
			InitialiseDiseaseTrail();
			return;
		}
		Vector3 vector = base.transform.position - lastTrail;
		diseaseDotCounter += vector.magnitude;
		vector = vector.normalized;
		if (diseaseDotDistance < 0.01f)
		{
			diseaseDotDistance = 0.01f;
		}
		float num = 0f;
		float num2 = Mathf.Max(diseaseDotDistance, diseaseDotCounter / (float)maxDotsPerFrame);
		while (diseaseDotCounter > num2)
		{
			diseaseDotCounter -= num2;
			num += num2;
			if (mpVehicle.actingDisease != null)
			{
				DiseaseTrailParticles.instance.AddParticle(lastTrail + num * vector, diseaseColor, mpVehicle.actingDisease.id);
				continue;
			}
			HashSet<int> hashSet = new HashSet<int>();
			if (mpVehicle.infected != null)
			{
				for (int i = 0; i < mpVehicle.infected.Length; i++)
				{
					if (mpVehicle.infected[i] > 0)
					{
						hashSet.Add(i);
					}
				}
			}
			if (mpVehicle.zombies != null)
			{
				for (int j = 0; j < mpVehicle.zombies.Length; j++)
				{
					if (mpVehicle.zombies[j] > 0)
					{
						hashSet.Add(j);
					}
				}
			}
			if (mpVehicle.apes != null)
			{
				for (int k = 0; k < mpVehicle.apes.Length; k++)
				{
					if (mpVehicle.apes[k] > 0)
					{
						hashSet.Add(k);
					}
				}
			}
			foreach (int item in hashSet)
			{
				DiseaseTrailParticles.instance.AddParticle(lastTrail + num * vector, diseaseColor, item);
			}
		}
		lastTrail = base.transform.position;
	}

	public virtual void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		diseased = false;
		mpVehicle = vehicle;
		meType = vehicle.type;
		meSType = vehicle.subType;
		trailInitialised = false;
		isVehicleInitialised = true;
		diseaseDotCounter = 0f;
		diseaseColor = Color.white;
		isTrailVisible = false;
		if (CGameManager.game != null && CGameManager.game.IsReplayActive)
		{
			if (mpVehicle.vampireID > 0)
			{
				diseaseColor = CGameManager.game.GetColourSet(mpVehicle.actingDisease.id).deadColour;
			}
			else if (mpVehicle.infectedTotal > 0)
			{
				if (CGameManager.IsCoopMPGame)
				{
					Country country = source.GetCountry();
					LocalDisease localDisease = country.GetLocalDisease(CInterfaceManager.instance.localPlayerDisease);
					LocalDisease localDisease2 = ((localDisease != country.localDiseases[0]) ? country.localDiseases[0] : country.localDiseases[1]);
					if (localDisease.allInfected >= localDisease2.allInfected)
					{
						diseaseColor = CGameManager.game.GetColourSet(localDisease.disease.id).infectedColour;
					}
					else
					{
						diseaseColor = CGameManager.game.GetColourSet(localDisease2.disease.id).infectedColour;
					}
				}
				else
				{
					for (int i = 0; i < mpVehicle.infected.Length; i++)
					{
						if (mpVehicle.infected[i] > 0)
						{
							DiseaseColourSet colourSet = CGameManager.game.GetColourSet(i);
							diseaseColor = colourSet.infectedColour;
							break;
						}
					}
				}
			}
		}
		else if (CGameManager.IsMultiplayerGame)
		{
			if (mpVehicle.infectedTotal > 0 && (CGameManager.game.CanSeeDots(source.GetCountry()) || CGameManager.game.CanSeeDots(destination.GetCountry()) || (meType == Vehicle.EVehicleType.Missile && meSType == Vehicle.EVehicleSubType.Nuke)))
			{
				if (CGameManager.IsCoopMPGame)
				{
					Country country2 = source.GetCountry();
					LocalDisease localDisease3 = country2.GetLocalDisease(CInterfaceManager.instance.localPlayerDisease);
					LocalDisease localDisease4 = ((localDisease3 != country2.localDiseases[0]) ? country2.localDiseases[0] : country2.localDiseases[1]);
					if (localDisease3.allInfected >= localDisease4.allInfected)
					{
						diseaseColor = CGameManager.game.GetColourSet(localDisease3.disease.id).infectedColour;
					}
					else
					{
						diseaseColor = CGameManager.game.GetColourSet(localDisease4.disease.id).infectedColour;
					}
				}
				else
				{
					for (int j = 0; j < mpVehicle.infected.Length; j++)
					{
						if (mpVehicle.infected[j] > 0)
						{
							DiseaseColourSet colourSet2 = CGameManager.game.GetColourSet(j);
							diseaseColor = colourSet2.infectedColour;
							break;
						}
					}
				}
			}
		}
		else
		{
			int num = 0;
			if (mpVehicle.infectedTotal > 0 && mpVehicle.infected[num] > 0)
			{
				DiseaseColourSet colourSet3 = CGameManager.game.GetColourSet(num);
				diseaseColor = colourSet3.infectedColour;
			}
			else if (mpVehicle.vampireID != 0)
			{
				DiseaseColourSet colourSet4 = CGameManager.game.GetColourSet(num);
				diseaseColor = colourSet4.deadColour;
			}
		}
		if (mpVehicle.zombieTotal > 0)
		{
			for (int k = 0; k < mpVehicle.zombies.Length; k++)
			{
				if (mpVehicle.zombies[k] > 0)
				{
					DiseaseColourSet colourSet5 = CGameManager.game.GetColourSet(k);
					diseaseColor = colourSet5.infectedColour;
					break;
				}
			}
		}
		SetScaleFactor(Camera_Zoom.instance.currentZoomFactor);
		this.source = source.GetCountry();
		this.destination = destination.GetCountry();
		base.name = "Generic Vehicle";
	}

	public virtual void InitialiseTargeted(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef, Vector3? startPos = null, Vector3? endPos = null)
	{
		Initialise(vehicle, source, destination, color, colorRef);
	}

	public static VehicleObject CreateVehicle(Vehicle v)
	{
		if (recycledVehicles.ContainsKey(v.type) && recycledVehicles[v.type].ContainsKey(v.subType) && recycledVehicles[v.type][v.subType].Count > 0)
		{
			VehicleObject vehicleObject = recycledVehicles[v.type][v.subType][0];
			vehicleObject.isVehicleInitialised = false;
			vehicleObject.isTrailVisible = false;
			recycledVehicles[v.type][v.subType].RemoveAt(0);
			return vehicleObject;
		}
		return UnityEngine.Object.Instantiate(CInterfaceManager.instance.GetVehiclePrefab(v));
	}

	public static void BufferVehicle(VehicleObject vo)
	{
		if (!recycledVehicles.ContainsKey(vo.meType))
		{
			recycledVehicles[vo.meType] = new Dictionary<Vehicle.EVehicleSubType, List<VehicleObject>>();
		}
		if (!recycledVehicles[vo.meType].ContainsKey(vo.meSType))
		{
			recycledVehicles[vo.meType][vo.meSType] = new List<VehicleObject>();
		}
		recycledVehicles[vo.meType][vo.meSType].Add(vo);
	}

	public virtual void Recycle()
	{
		isTrailVisible = false;
		isVehicleInitialised = false;
		CInterfaceManager.instance.RemoveScaleObject(this);
	}

	protected virtual void FinishRecycle()
	{
		base.gameObject.SetActive(value: false);
		BufferVehicle(this);
	}

	public void OnEnable()
	{
		TooltipVehicleInfo componentInChildren = GetComponentInChildren<TooltipVehicleInfo>();
		if (componentInChildren != null)
		{
			componentInChildren.gameObject.SetActive(value: true);
		}
	}

	public void OnDisable()
	{
		TooltipVehicleInfo componentInChildren = GetComponentInChildren<TooltipVehicleInfo>();
		if (componentInChildren != null)
		{
			componentInChildren.gameObject.SetActive(value: false);
		}
	}
}
