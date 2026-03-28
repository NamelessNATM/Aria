// Extracted from Monolith
public class DroneObject : VehicleObject
{
	public GameObject pivotObject;

	public GameObject scaleObject;

	public GameObject innerScaleObject;

	public GameObject inactiveRadiusObject;

	public GameObject attackRadiusObject;

	public MeshRenderer[] meshRenderers;

	public ParticleSystem[] particleSystems;

	public GameObject shadow;

	private float mfRotation;

	private float timeLeft;

	private float time;

	private float maxDist;

	private float maxTime;

	private float rotationSpeed = -100f;

	private float baseScale = 1f;

	private bool isAttacking;

	private float lastAttackCheck;

	public override void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.Initialise(vehicle, source, destination, color, colorRef);
		if (!vehicle.sourcePosition.HasValue)
		{
			Country country = source.GetCountry();
			if (country == null)
			{
				country = vehicle.source;
			}
			if (country.hasApeColony && country.apeColonyPosition.HasValue)
			{
				vehicle.sourcePosition = country.apeColonyPosition;
			}
			else if (country.HasFort() && country.fortPosition.HasValue)
			{
				vehicle.sourcePosition = country.fortPosition;
			}
			else
			{
				vehicle.sourcePosition = source.GetRandomPositionInsideCountry();
			}
		}
		vehicle.currentPosition = vehicle.sourcePosition;
		base.transform.position = vehicle.sourcePosition.Value;
		CSoundManager.instance.PlaySFX("drone_fly");
		base.enabled = true;
		mfFactor = 0f;
		shadow.SetActive(value: true);
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			meshRenderers[i].material.SetColor("_Color", color);
			meshRenderers[i].material.SetColor("_ReflectColor", colorRef);
		}
		for (int j = 0; j < particleSystems.Length; j++)
		{
			particleSystems[j].Clear();
			particleSystems[j].enableEmission = true;
			Color startColor = diseaseColor;
			startColor.a = particleSystems[j].startColor.a;
			particleSystems[j].startColor = startColor;
		}
		timeLeft = vehicle.droneAttackTimer;
		time = 0f;
		maxTime = 1f;
		maxDist = mpVehicle.circleRadius * VehicleObject.BASE_SPEED_MULTIPLIER;
		Vector3 localScale = new Vector3(maxDist, maxDist, 1f);
		rotationSpeed = -40f;
		attackRadiusObject.transform.localScale = localScale;
		inactiveRadiusObject.transform.localScale = localScale;
		inactiveRadiusObject.SetActive(value: true);
		attackRadiusObject.SetActive(value: false);
		InitialiseDiseaseTrail();
		for (int k = 0; k < meshRenderers.Length; k++)
		{
			meshRenderers[k].enabled = true;
		}
		base.gameObject.SetActive(value: true);
		Update();
	}

	public bool AnyTargetInRange()
	{
		LocalDisease localDisease = mpVehicle.currentCountry.GetLocalDisease(mpVehicle.actingDisease);
		if (localDisease.apeTotalAlivePopulation > 0f && mpVehicle.CheckHordeInRange(mpVehicle.currentCountry, out var horde))
		{
			return true;
		}
		if (localDisease.apeTotalAlivePopulation > 0f && mpVehicle.CheckColonyInRange(mpVehicle.currentCountry))
		{
			return true;
		}
		foreach (Country country in World.instance.countries)
		{
			if (country != mpVehicle.source)
			{
				LocalDisease localDisease2 = country.GetLocalDisease(mpVehicle.actingDisease);
				if (localDisease2.apeTotalAlivePopulation > 0f && mpVehicle.CheckHordeInRange(country, out horde))
				{
					return true;
				}
				if (localDisease2.apeTotalAlivePopulation > 0f && mpVehicle.CheckColonyInRange(country))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Update()
	{
		if (!CGameManager.game || CGameManager.game.CurrentGameState == IGame.GameState.EndGame)
		{
			return;
		}
		for (int i = 0; i < particleSystems.Length; i++)
		{
			particleSystems[i].playbackSpeed = CGameManager.game.ActualSpeed;
		}
		if (CGameManager.game.ActualSpeed == 0)
		{
			return;
		}
		if (arrived)
		{
			arrived = false;
			CGameManager.game.VehicleArrived(mpVehicle);
			Recycle();
			return;
		}
		bool flag = isAttacking;
		if (mpVehicle.type == Vehicle.EVehicleType.TargetingDrone)
		{
			flag = false;
		}
		else
		{
			if (Time.time - lastAttackCheck > 0.5f)
			{
				lastAttackCheck = Time.time;
				flag = AnyTargetInRange();
			}
			if (flag != isAttacking)
			{
				isAttacking = flag;
				attackRadiusObject.SetActive(isAttacking);
				inactiveRadiusObject.SetActive(!isAttacking);
			}
		}
		if (CGameManager.game.ActualSpeed != 0)
		{
			timeLeft -= CGameManager.game.DeltaGameTime;
			time += CGameManager.game.DeltaGameTime;
			pivotObject.transform.localRotation = Quaternion.Euler(0f, 0f, rotationSpeed * time);
			if (timeLeft <= 0f)
			{
				arrived = true;
			}
			if (time < maxTime)
			{
				float num = time / maxTime;
				innerScaleObject.transform.localScale = new Vector3(num * baseScale, num * baseScale, num * baseScale);
			}
			else if (timeLeft < maxTime)
			{
				float num2 = timeLeft / maxTime;
				innerScaleObject.transform.localScale = new Vector3(num2 * baseScale, num2 * baseScale, num2 * baseScale);
			}
			UpdateDiseaseTrail();
		}
	}

	public override void Recycle()
	{
		base.Recycle();
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			meshRenderers[i].enabled = false;
		}
		for (int j = 0; j < particleSystems.Length; j++)
		{
			particleSystems[j].enableEmission = false;
		}
		shadow.SetActive(value: false);
		base.enabled = false;
		StartCoroutine(DoRecycle());
	}

	protected virtual IEnumerator DoRecycle()
	{
		yield return new WaitForSeconds(2f);
		FinishRecycle();
	}

	public override void SetScaleFactor(float factor)
	{
		float num = min + factor * (max - min);
		scaleObject.transform.localScale = Vector3.one * num;
		scaleObject.transform.localPosition = new Vector3((0f - maxDist) / 2f, 0f, (1.5f - factor) * -0.5f);
	}

	public void SetCirclePath()
	{
	}
}
