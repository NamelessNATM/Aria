// Extracted from Monolith
public class TargetingDroneObject : VehicleObject
{
	public GameObject pivotObject;

	public GameObject scaleObject;

	public GameObject innerScaleObject;

	public GameObject explosion;

	public GameObject rotationObject;

	public MeshRenderer[] meshRenderers;

	public ParticleSystem[] particleSystems;

	public GameObject shadow;

	private float mfRotation;

	private float timeLeft;

	private float time;

	private float maxDist;

	private float maxTime;

	private float rotationSpeed = -100f;

	private float mfArcScale;

	private float mfArcFinish;

	private float mfArcHeight;

	private static float speedModifier = 25f;

	private static float mfArcLength = 0.6f;

	private bool hasSetMax;

	private float baseScale = 1.25f;

	private bool destroyed;

	private float lastAttackCheck;

	public override void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.Initialise(vehicle, source, destination, color, colorRef);
		destroyed = false;
		if (!vehicle.sourcePosition.HasValue)
		{
			Country country = source.GetCountry();
			if (country == null)
			{
				country = vehicle.source;
			}
			if (country.HasFort() && country.fortPosition.HasValue)
			{
				vehicle.sourcePosition = country.fortPosition;
			}
			else
			{
				vehicle.sourcePosition = source.GetRandomPositionInsideCountry();
			}
		}
		vehicle.currentPosition = vehicle.sourcePosition;
		mStartPos = vehicle.currentPosition.Value;
		base.transform.position = vehicle.sourcePosition.Value;
		innerScaleObject.gameObject.SetActive(value: true);
		CSoundManager.instance.PlaySFX("drone_fly");
		base.enabled = true;
		mfFactor = 0f;
		mTargetPos = vehicle.destinationPosition.Value;
		mfDistance = Vector3.Distance(mStartPos, mTargetPos);
		mfFactorSpeed = CUtils.FloatRand(0.9f, 1.1f) * speedModifier * VehicleObject.BASE_SPEED_MULTIPLIER / (mfDistance + 5f);
		mfArcHeight = Mathf.Clamp(mfDistance * 0.1f, 0.05f, 0.7f);
		mfArcScale = Mathf.Clamp(mfDistance / 3f, 0.65f, 1f);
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
		Vector3 vector = new Vector3(maxDist, maxDist, 1f);
		rotationSpeed = -40f;
		scaleObject.transform.localPosition = new Vector3(0f, -1f, 0f);
		InitialiseDiseaseTrail();
		for (int k = 0; k < meshRenderers.Length; k++)
		{
			meshRenderers[k].enabled = true;
		}
		base.gameObject.SetActive(value: true);
		base.name = "Targeting Drone";
		Update();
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
		if (destroyed)
		{
			innerScaleObject.gameObject.SetActive(value: false);
			explosion.gameObject.SetActive(value: true);
			Recycle();
			return;
		}
		if (arrived)
		{
			arrived = false;
			CGameManager.game.VehicleArrived(mpVehicle);
			Recycle();
			return;
		}
		if (mpVehicle.subType == Vehicle.EVehicleSubType.TargetingDrone_Linear)
		{
			float num = mfFactorSpeed * CGameManager.game.DeltaGameTime;
			mfFactor += num;
			if (mfFactor >= 1f)
			{
				mfFactor = 1f;
			}
			float num2 = mfFactor * mfDistance;
			Vector3 position = Vector3.Lerp(mStartPos, mTargetPos, mfFactor);
			position.z -= Mathf.Sin(mfFactor * (float)Math.PI) * mfArcHeight;
			base.transform.position = position;
			if (num2 < mfArcLength)
			{
				float num3 = num2 / mfArcLength;
				float num4 = Mathf.Max(num3 * baseScale, 0.3f);
				innerScaleObject.transform.localScale = new Vector3(num4, num4, num4);
			}
			else if (!hasSetMax)
			{
				hasSetMax = true;
				innerScaleObject.transform.localScale = new Vector3(baseScale, baseScale, baseScale);
			}
			if (mfFactor >= 1f)
			{
				LocalDisease localDisease = mpVehicle.destination.GetLocalDisease(mpVehicle.actingDisease);
				World.instance.DroneStartCircling(mpVehicle);
				mpVehicle.subType = Vehicle.EVehicleSubType.TargetingDrone_Circular;
			}
			scaleObject.transform.localPosition = Vector3.Lerp(scaleObject.transform.localPosition, new Vector3(-1.4f, 0f, -1f), CGameManager.game.DeltaGameTime);
			Vector3 forward = mTargetPos - mStartPos;
			forward.z = forward.y;
			forward.y = 0f;
			Vector3 eulerAngles = Quaternion.LookRotation(forward, Vector3.up).eulerAngles;
			pivotObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f - eulerAngles.y);
			return;
		}
		Vector3 position2 = mTargetPos;
		position2.z -= Mathf.Sin(mfFactor * (float)Math.PI) * mfArcHeight;
		base.transform.position = position2;
		LocalDisease localDisease2 = mpVehicle.destination.GetLocalDisease(mpVehicle.actingDisease);
		if (localDisease2.consumeFlag > 0)
		{
			CGameManager.game.DroneDestroyed(mpVehicle);
			Explode();
		}
		else
		{
			timeLeft -= CGameManager.game.DeltaGameTime;
			time += CGameManager.game.DeltaGameTime;
			float num5 = 1.4f * (1f - Mathf.Clamp01((2f - timeLeft) / 2f));
			scaleObject.transform.localPosition = Vector3.Lerp(scaleObject.transform.localPosition, new Vector3(0f - num5, 0f, -1f), CGameManager.game.DeltaGameTime);
			pivotObject.transform.Rotate(Vector3.forward, rotationSpeed * CGameManager.game.DeltaGameTime);
			if (timeLeft <= 0f)
			{
				arrived = true;
			}
			if (time < maxTime)
			{
				innerScaleObject.transform.localScale = new Vector3(baseScale, baseScale, baseScale);
			}
			else if (timeLeft < maxTime)
			{
				float num6 = timeLeft / maxTime;
				innerScaleObject.transform.localScale = new Vector3(num6 * baseScale, num6 * baseScale, num6 * baseScale);
			}
		}
		UpdateDiseaseTrail();
	}

	public void Explode()
	{
		UnityEngine.Debug.Log("EXPLIDING: " + mpVehicle.id);
		CSoundManager.instance.PlaySFX("vampire_drone_destroyed");
		destroyed = true;
	}

	public override void Recycle()
	{
		base.Recycle();
		base.enabled = false;
		StartCoroutine(DoRecycle());
	}

	protected virtual IEnumerator DoRecycle()
	{
		yield return new WaitForSeconds(4f);
		for (int j = 0; j < particleSystems.Length; j++)
		{
			particleSystems[j].enableEmission = false;
			particleSystems[j].Simulate(0f, withChildren: true, restart: true);
		}
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			meshRenderers[i].enabled = false;
		}
		shadow.SetActive(value: false);
		explosion.SetActive(value: false);
		FinishRecycle();
	}

	public override void SetScaleFactor(float factor)
	{
		float num = min + factor * (max - min);
		scaleObject.transform.localScale = Vector3.one * num;
	}

	public void SetCirclePath()
	{
	}
}
