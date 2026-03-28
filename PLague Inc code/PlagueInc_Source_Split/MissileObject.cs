// Extracted from Monolith
public class MissileObject : VehicleObject
{
	public GameObject rotationObject;

	public MeshRenderer[] meshRenderers;

	public ParticleSystem[] particleSystems;

	private Vector3? targetPosition;

	public GameObject shadow;

	private float mfRotation;

	private float mfArcScale;

	private float mfArcFinish;

	private float mfArcHeight;

	private static float mfRadTofDeg = 180f / (float)Math.PI;

	private static float mfArcLength = 0.6f;

	private bool hasSetMax;

	private static float scaleCureVehicle = 1.2f;

	private static float scaleNeuraxVehicle = 1.5f;

	private static float scaleFortVehicle = 1f;

	private static float scaleMiniFortVehicle = 0.6f;

	private static float scaleApeLabVehicle = 1.2f;

	private static float speedModifier = 142f;

	private static float speedNormal = 142f;

	private static float speedCureVehicle = 60f;

	private static float speedNeuraxVehicle = 60f;

	private static float speedFortVehicle = 35f;

	private static float speedApeLabVehicle = 35f;

	private float baseScale = 1f;

	private Disease sender;

	public override void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.Initialise(vehicle, source, destination, color, colorRef);
		Vector3 vector = new Vector3(0f, 0f, -0.2f);
		mStartPos = ((!(source.mpAirport == null)) ? source.mpAirport.transform.position : source.transform.position) + vector;
		mTargetPos = ((!(destination.mpAirport == null)) ? destination.mpAirport.transform.position : destination.transform.position) + vector;
		mTargetPos += Vector3.Normalize(mTargetPos - mStartPos) * 0.03f;
		SetupMissile(vehicle, source, destination, color, colorRef);
	}

	public override void InitialiseTargeted(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef, Vector3? startPos = null, Vector3? endPos = null)
	{
		base.InitialiseTargeted(vehicle, source, destination, color, colorRef, startPos, endPos);
		Vector3 vector = new Vector3(0f, 0f, -0.2f);
		if (startPos.HasValue)
		{
			mStartPos = startPos.Value + vector;
		}
		else
		{
			mStartPos = ((!(source.mpAirport == null)) ? source.mpAirport.transform.position : source.transform.position) + vector;
		}
		if (endPos.HasValue)
		{
			mTargetPos = endPos.Value + vector;
		}
		else
		{
			mTargetPos = ((!(destination.mpAirport == null)) ? destination.mpAirport.transform.position : destination.transform.position) + vector;
		}
		mTargetPos += Vector3.Normalize(mTargetPos - mStartPos) * 0.03f;
		SetupMissile(vehicle, source, destination, color, colorRef);
	}

	private void SetupMissile(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.name = VehicleNameGenerator.Plane.Generate();
		base.enabled = true;
		mfFactor = 0f;
		shadow.SetActive(value: true);
		switch (meSType)
		{
		case Vehicle.EVehicleSubType.Cure:
			baseScale = scaleCureVehicle;
			speedModifier = speedCureVehicle;
			break;
		case Vehicle.EVehicleSubType.Fort:
			baseScale = scaleFortVehicle;
			speedModifier = speedFortVehicle;
			break;
		case Vehicle.EVehicleSubType.MiniFort:
		case Vehicle.EVehicleSubType.FortEscapees:
			baseScale = scaleMiniFortVehicle;
			speedModifier = speedFortVehicle;
			break;
		case Vehicle.EVehicleSubType.ApeLabPlane:
			baseScale = scaleApeLabVehicle;
			speedModifier = speedApeLabVehicle;
			break;
		case Vehicle.EVehicleSubType.Neurax:
			baseScale = scaleNeuraxVehicle;
			speedModifier = speedNeuraxVehicle;
			break;
		default:
			baseScale = UnityEngine.Random.Range(0.8f, 1f);
			speedModifier = speedNormal;
			break;
		}
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			meshRenderers[i].material.SetColor("_Color", color);
			meshRenderers[i].material.SetColor("_SpecColor", colorRef);
		}
		for (int j = 0; j < particleSystems.Length; j++)
		{
			particleSystems[j].Clear();
			particleSystems[j].enableEmission = true;
			Color startColor = diseaseColor;
			startColor.a = particleSystems[j].startColor.a;
			particleSystems[j].startColor = startColor;
		}
		mfDistance = Vector3.Distance(mStartPos, mTargetPos);
		mfArcFinish = mfDistance - mfArcLength;
		mfFactorSpeed = CUtils.FloatRand(0.9f, 1.1f) * speedModifier * VehicleObject.BASE_SPEED_MULTIPLIER / (mfDistance + 5f);
		mfArcHeight = Mathf.Clamp(mfDistance * 0.1f, 0.05f, 0.7f);
		mfArcScale = Mathf.Clamp(mfDistance / 3f, 0.65f, 1f);
		hasSetMax = false;
		Vector3 vector = mTargetPos - mStartPos;
		mfRotation = Mathf.Atan2(vector.y, vector.x) * mfRadTofDeg - 90f;
		base.transform.localEulerAngles = new Vector3(0f, 0f, mfRotation);
		base.transform.position = mStartPos;
		InitialiseDiseaseTrail();
		rotationObject.transform.localScale = Vector3.zero;
		bool flag = true;
		if (vehicle.type == Vehicle.EVehicleType.Airplane && vehicle.subType == Vehicle.EVehicleSubType.Cure && vehicle.actingDisease != CInterfaceManager.instance.localPlayerDisease)
		{
			flag = false;
		}
		for (int k = 0; k < meshRenderers.Length; k++)
		{
			meshRenderers[k].enabled = true;
		}
		base.gameObject.SetActive(value: true);
		sender = vehicle.actingDisease;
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
		if (arrived)
		{
			if (!CGameManager.game.IsReplayActive && (CNetworkManager.network.IsServer || CGameManager.IsAIGame) && meSType == Vehicle.EVehicleSubType.Nuke)
			{
				CGameManager.game.CreateNukeStrike(destination.id, mTargetPos, CNetworkManager.network.PlayerInfos.Find((IPlayerInfo p) => p.disease == sender));
			}
			arrived = false;
			CGameManager.game.VehicleArrived(mpVehicle, mTargetPos);
			Recycle();
			return;
		}
		Vector3 position = base.transform.position;
		position.z = -0.15f;
		shadow.transform.position = position;
		float num = mfFactorSpeed * CGameManager.game.DeltaGameTime;
		mfFactor += num;
		if (mfFactor >= 1f)
		{
			mfFactor = 1f;
			arrived = true;
		}
		float num2 = mfFactor * mfDistance;
		Vector3 vector = Vector3.Lerp(mStartPos, mTargetPos, mfFactor);
		vector.z -= Mathf.Sin(mfFactor * (float)Math.PI) * mfArcHeight;
		if (num2 < mfArcLength)
		{
			float num3 = num2 / mfArcLength;
			float num4 = Mathf.Max(num3 * mfArcScale * baseScale, 0.3f);
			rotationObject.transform.localScale = Vector3.one * num4;
		}
		else if (num2 > mfArcFinish)
		{
			float num5 = 1f - (num2 - mfArcFinish) / mfArcLength;
			float num6 = Mathf.Max(num5 * mfArcScale * baseScale, 0.3f);
			rotationObject.transform.localScale = Vector3.one * num6 * baseScale;
		}
		else if (!hasSetMax)
		{
			hasSetMax = true;
			rotationObject.transform.localScale = Vector3.one * mfArcScale * baseScale;
		}
		Vector3 vector2 = vector - base.transform.position;
		float num7 = Mathf.Atan2(vector2.z, Mathf.Pow(Mathf.Pow(vector2.x, 2f) + Mathf.Pow(vector2.y, 2f), 0.5f));
		rotationObject.transform.localEulerAngles = new Vector3(num7 * mfRadTofDeg, 0f, 0f);
		base.transform.position = vector;
		UpdateDiseaseTrail();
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
}
