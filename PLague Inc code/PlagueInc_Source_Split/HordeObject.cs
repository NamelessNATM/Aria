// Extracted from Monolith
public class HordeObject : VehicleObject
{
	public ParticleSystem particleSystem;

	public ParticleSystem smokeSystem;

	private float baseEmissionRate;

	private float baseSmokeEmissionRate;

	private LayerMask groundMask;

	private float randSpeed = 1f;

	public ParticleSystem[] particleSystemInitial;

	private float lastRate;

	private int lastPopCheckTurn = -1;

	public CountryView hordeContainer;

	private bool moving;

	private Vector3 mExtended;

	private long totalZombies;

	private long totalApes;

	private IGame game;

	private void Awake()
	{
		baseEmissionRate = particleSystem.emissionRate;
		baseSmokeEmissionRate = smokeSystem.emissionRate;
	}

	public override void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.Initialise(vehicle, source, destination, color, colorRef);
		Vector3 vector = new Vector3(0f, 0f, -0.05f);
		mStartPos = source.transform.position + vector;
		mTargetPos = destination.transform.position + vector;
		SetupHorde(vehicle, source, destination, color, colorRef);
		game = CGameManager.game;
	}

	public override void InitialiseTargeted(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef, Vector3? startPos = null, Vector3? endPos = null)
	{
		base.InitialiseTargeted(vehicle, source, destination, color, colorRef, startPos, endPos);
		Vector3 vector = new Vector3(0f, 0f, -0.1f);
		mStartPos = (startPos.HasValue ? startPos.Value : source.transform.position) + vector;
		mTargetPos = (endPos.HasValue ? endPos.Value : destination.transform.position) + vector;
		game = CGameManager.game;
		SetupHorde(vehicle, source, destination, color, colorRef);
	}

	private void SetupHorde(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		groundMask = CInterfaceManager.instance.countryLayer;
		moving = false;
		mfFactor = 0f;
		diseaseDotCounter = 0f;
		diseased = true;
		Vector3 vector = mStartPos;
		Vector3 vector2 = mTargetPos;
		Vector3 vector3 = (vector2 - vector).normalized * 0.1f;
		vector.z -= 0.2f;
		vector2.z -= 0.7f;
		float num = (vector2 - vector).magnitude;
		if (vehicle.subType != Vehicle.EVehicleSubType.ApeHorde && vehicle.subType != Vehicle.EVehicleSubType.ApeHordeNoColony && vehicle.subType != Vehicle.EVehicleSubType.VampireHordeFast && vehicle.subType != Vehicle.EVehicleSubType.VampireHordeSlow)
		{
			RaycastHit[] array = Physics.CapsuleCastAll(vector - Vector3.forward * 2f, vector2 - Vector3.forward * 2f, 0.01f, Vector3.forward, (int)groundMask);
			for (int i = 0; i < array.Length; i++)
			{
				CountryView component = array[i].collider.GetComponent<CountryView>();
				if ((bool)component && component.countryID == destination.countryID)
				{
					float num2 = Vector3.Distance(array[i].point, vector);
					if (num < 0f || num2 < num)
					{
						num = num2;
						mTargetPos = array[i].point;
					}
				}
			}
			mExtended = mTargetPos + vector3;
			if (Physics.Raycast(mExtended + Vector3.back * 2f, Vector3.forward, 4f))
			{
				mTargetPos = mExtended;
			}
		}
		mfDistance = Vector3.Distance(mStartPos, mTargetPos);
		Vector3 localPosition = (mTargetPos - mStartPos).normalized * 0.23f;
		localPosition.z = 0.1f;
		particleSystem.transform.localPosition = localPosition;
		smokeSystem.transform.localPosition = localPosition;
		base.transform.position = mStartPos;
		InitialiseDiseaseTrail();
		randSpeed = CUtils.FloatRand(0.9f, 1.1f);
		mfFactorSpeed = mpVehicle.hordeSpeed * randSpeed;
		totalZombies = 0L;
		if (mpVehicle.zombies != null)
		{
			for (int j = 0; j < mpVehicle.zombies.Length; j++)
			{
				totalZombies += mpVehicle.zombies[j];
			}
		}
		totalApes = 0L;
		if (mpVehicle.apes != null)
		{
			for (int k = 0; k < mpVehicle.apes.Length; k++)
			{
				totalApes += mpVehicle.apes[k];
			}
		}
		float num3 = Mathf.Clamp(Mathf.Log10(totalZombies) / 2.5f, 0.1f, 10f);
		particleSystem.emissionRate = num3 * baseEmissionRate;
		smokeSystem.emissionRate = num3 * baseSmokeEmissionRate;
		float num4 = Mathf.Clamp(num3 / 2f, 0.25f, 1f);
		particleSystem.transform.localScale = num4 * new Vector3(1f, 1f, 0.001f);
		lastRate = num3;
		if (num3 > 0f)
		{
			StartCoroutine(InitialEmission(num3));
		}
		particleSystem.enableEmission = false;
		smokeSystem.enableEmission = false;
		base.gameObject.SetActive(value: true);
		base.enabled = true;
		StartCoroutine(EnableMovement());
	}

	private IEnumerator InitialEmission(float rate)
	{
		yield return null;
		for (int i = 0; i < particleSystemInitial.Length; i++)
		{
			particleSystemInitial[i].Emit(Mathf.FloorToInt(rate * 0.5f * particleSystemInitial[i].emissionRate));
		}
	}

	private IEnumerator EnableMovement()
	{
		yield return new WaitForSeconds(0.1f);
		moving = true;
	}

	private void UpdateContainerCountry(Country c)
	{
		if (mpVehicle.currentCountry != c)
		{
			if (mpVehicle.subType == Vehicle.EVehicleSubType.ApeHorde && mpVehicle.currentCountry != null && !mpVehicle.currentCountry.hasApeColony)
			{
				mpVehicle.currentCountry.apeColonyPosition = null;
			}
			game.HordeCountryChange(this, c);
			if (c != null)
			{
				mpVehicle.currentCountry = c;
			}
			else
			{
				if (mpVehicle.currentCountry != null)
				{
					mpVehicle.lastHordeCountry = mpVehicle.currentCountry;
				}
				mpVehicle.currentCountry = null;
			}
		}
		if (mpVehicle.subType == Vehicle.EVehicleSubType.ApeHorde && mpVehicle.currentCountry != null && !mpVehicle.currentCountry.hasApeColony)
		{
			mpVehicle.currentCountry.apeColonyPosition = base.transform.position;
		}
	}

	private void CheckApeHordePopulation()
	{
		if (mpVehicle.currentCountry == null)
		{
			return;
		}
		totalApes = 0L;
		Country currentCountry = mpVehicle.currentCountry;
		for (int i = 0; i < mpVehicle.apes.Length; i++)
		{
			if (mpVehicle.apes[i] > 0)
			{
				Disease disease = World.instance.GetDisease(i);
				totalApes += Mathf.Max((int)mpVehicle.apes[i], (int)disease.GetLocalDisease(currentCountry).apeInfectedPopulation);
			}
		}
		if (totalApes != 0L)
		{
			return;
		}
		UnityEngine.Debug.Log("APES: " + mpVehicle.apes.Length);
		for (int j = 0; j < mpVehicle.apes.Length; j++)
		{
			Disease disease2 = World.instance.GetDisease(j);
			UnityEngine.Debug.Log("COUNTRY: " + currentCountry.id + " APES: " + disease2.GetLocalDisease(currentCountry).apeInfectedPopulation);
		}
		if (!game.IsReplayActive)
		{
			if ((bool)game)
			{
				game.VehicleDisappeared(mpVehicle);
			}
			Recycle();
		}
	}

	private void Update()
	{
		if (!moving || game == null || game.CurrentGameState == IGame.GameState.EndGame)
		{
			return;
		}
		particleSystem.playbackSpeed = game.ActualSpeed;
		smokeSystem.playbackSpeed = game.ActualSpeed;
		if (game.ActualSpeed == 0)
		{
			return;
		}
		mpVehicle.travelProgress = mfFactor;
		Ray ray = new Ray(base.transform.position - base.transform.forward * 0.5f, base.transform.forward);
		if (Physics.Raycast(ray, out var hitInfo, 10f, groundMask))
		{
			mfFactorSpeed = randSpeed * mpVehicle.hordeSpeed;
			if (!game.IsReplayActive)
			{
				CountryView component = hitInfo.collider.GetComponent<CountryView>();
				if (mpVehicle.subType == Vehicle.EVehicleSubType.ApeHorde || mpVehicle.subType == Vehicle.EVehicleSubType.ApeHordeNoColony)
				{
					UpdateContainerCountry(component.GetCountry());
				}
			}
		}
		else
		{
			mfFactorSpeed = randSpeed * mpVehicle.hordeSpeed * mpVehicle.hordeWaterSpeed;
			if (!game.IsReplayActive && (mpVehicle.subType == Vehicle.EVehicleSubType.ApeHorde || mpVehicle.subType == Vehicle.EVehicleSubType.ApeHordeNoColony))
			{
				UpdateContainerCountry(null);
			}
		}
		if ((mpVehicle.subType == Vehicle.EVehicleSubType.ApeHorde || mpVehicle.subType == Vehicle.EVehicleSubType.ApeHordeNoColony) && World.instance.DiseaseTurn != lastPopCheckTurn)
		{
			lastPopCheckTurn = World.instance.DiseaseTurn;
			CheckApeHordePopulation();
		}
		mpVehicle.currentPosition = base.transform.position;
		if (game.ActualSpeed == 0)
		{
			return;
		}
		if (arrived)
		{
			arrived = false;
			game.VehicleArrived(mpVehicle, mTargetPos);
			Recycle();
			return;
		}
		long num = totalZombies + totalApes;
		if (mpVehicle.subType == Vehicle.EVehicleSubType.Normal)
		{
			if (num > mpVehicle.currentCountry.totalZombie)
			{
				num = mpVehicle.currentCountry.totalZombie;
			}
			if (num < 1)
			{
				num = 1L;
			}
		}
		float num2 = Mathf.Clamp(Mathf.Log10(num) / 2.5f, 0.1f, 10f);
		if (num2 != lastRate)
		{
			lastRate = num2;
			particleSystem.emissionRate = num2 * baseEmissionRate;
			smokeSystem.emissionRate = num2 * baseSmokeEmissionRate;
			float num3 = Mathf.Clamp(num2 / 2f, 0.25f, 1f);
			particleSystem.transform.localScale = num3 * new Vector3(1f, 1f, 0.001f);
		}
		float num4 = mfFactorSpeed * VehicleObject.BASE_SPEED_MULTIPLIER * game.DeltaGameTime;
		mfFactor += num4 / (mfDistance + 0.01f);
		base.transform.position = Vector3.Lerp(mStartPos, mTargetPos, mfFactor);
		base.transform.localRotation = Camera_Zoom.instance.transform.localRotation;
		float num5 = (1f - mfFactor) * mfDistance;
		if (num5 < mfFactorSpeed * VehicleObject.BASE_SPEED_MULTIPLIER * (float)game.ActualSpeed * particleSystem.startLifetime / 6f)
		{
			particleSystem.enableEmission = false;
			smokeSystem.enableEmission = false;
		}
		else if (!particleSystem.enableEmission)
		{
			particleSystem.enableEmission = true;
			smokeSystem.enableEmission = true;
		}
		if (mfFactor >= 1f)
		{
			mfFactor = 1f;
			arrived = true;
		}
		else
		{
			UpdateDiseaseTrail();
		}
	}

	public override void Recycle()
	{
		base.Recycle();
		UnityEngine.Debug.Log("RECYCLING HORDE OBJECT");
		base.enabled = false;
		particleSystem.playbackSpeed = 1f;
		smokeSystem.playbackSpeed = 1f;
		particleSystem.enableEmission = false;
		smokeSystem.enableEmission = false;
		Invoke("FinishRecycle", 4f);
	}

	protected override void FinishRecycle()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawLine(mStartPos, mTargetPos);
		Gizmos.DrawLine(mExtended - Vector3.forward * 2f, mExtended + Vector3.forward * 2f);
		Gizmos.DrawSphere(mExtended - Vector3.forward * 2f, 1f);
	}
}
