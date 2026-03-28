// Extracted from Monolith
public class BoatObject : VehicleObject
{
	private float boatSpeed = 45f;

	protected float factorStart;

	protected float factorEnd;

	protected float scaleDist = 1.2f;

	protected float currentScaleDist;

	protected float currentScale;

	protected float scaleOffset = 0.5f;

	protected float scaleDelta = 0.5f;

	protected bool mbIsReverseRoute;

	protected RouteBoat mpRoute;

	public MeshRenderer[] meshRenderers;

	public GameObject scaleObject;

	public ParticleSystem[] particleSystems;

	private float randValue = 1f;

	private int currentSegment = -1;

	public bool debugScale;

	public override void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.Initialise(vehicle, source, destination, color, colorRef);
		base.name = VehicleNameGenerator.Boat.Generate();
		base.enabled = true;
		mfFactor = 0f;
		currentScale = 0.5f;
		for (int i = 0; i < particleSystems.Length; i++)
		{
			particleSystems[i].Clear();
			particleSystems[i].enableEmission = true;
		}
		mpRoute = CInterfaceManager.instance.GetRoute(vehicle.source.id, vehicle.destination.id);
		for (int j = 0; j < meshRenderers.Length; j++)
		{
			meshRenderers[j].material.SetColor("_Color", color);
			meshRenderers[j].material.SetColor("_SpecColor", colorRef);
		}
		if (mpRoute != null)
		{
			mbIsReverseRoute = false;
		}
		else
		{
			mpRoute = CInterfaceManager.instance.GetRoute(vehicle.destination.id, vehicle.source.id);
			mbIsReverseRoute = true;
		}
		if (mpRoute == null)
		{
			FinishRecycle();
			return;
		}
		base.transform.position = mpRoute.GetPositionFromSpline(0f, mbIsReverseRoute);
		base.transform.rotation = mpRoute.GetOrientationFromSpline(0f, mbIsReverseRoute);
		InitialiseDiseaseTrail();
		mStartPos = base.transform.position;
		mfDistance = mpRoute.Distance;
		mfFactorSpeed = boatSpeed * VehicleObject.BASE_SPEED_MULTIPLIER * mpRoute.DistanceFactor;
		randValue = CUtils.FloatRand(0.9f, 1.1f);
		if (mfDistance < 2f * scaleDist)
		{
			currentScaleDist = mfDistance * 0.5f;
		}
		else
		{
			currentScaleDist = scaleDist;
		}
		for (int k = 0; k < meshRenderers.Length; k++)
		{
			meshRenderers[k].enabled = true;
		}
		base.gameObject.SetActive(value: true);
		Update();
	}

	private void Update()
	{
		if (CGameManager.game == null || CGameManager.game.CurrentGameState == IGame.GameState.EndGame)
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
		mfFactor += mfFactorSpeed * randValue * CGameManager.game.DeltaGameTime;
		if (mpRoute == null)
		{
			Recycle();
			return;
		}
		float num = mfFactor * mfDistance;
		if (mfFactor >= 1f)
		{
			mfFactor = 1f;
			arrived = true;
		}
		else if (num < currentScaleDist)
		{
			currentScale = scaleOffset + num / currentScaleDist * scaleDelta;
		}
		else if (num > mfDistance - currentScaleDist)
		{
			currentScale = scaleOffset + (mfDistance - num) / currentScaleDist * scaleDelta;
		}
		else
		{
			currentScale = 1f;
		}
		int num2 = mpRoute.GetCurrentSegment(mfFactor, mbIsReverseRoute);
		if (num2 != currentSegment)
		{
			randValue = CUtils.FloatRand(0.9f, 1.1f);
			currentSegment = num2;
		}
		scaleObject.transform.localScale = Vector3.one * currentScale;
		base.transform.position = mpRoute.GetPositionFromSpline(mfFactor, mbIsReverseRoute);
		base.transform.rotation = mpRoute.GetOrientationFromSpline(mfFactor, mbIsReverseRoute);
		UpdateDiseaseTrail();
	}

	public override void Recycle()
	{
		base.Recycle();
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			meshRenderers[i].enabled = false;
		}
		base.enabled = false;
		for (int j = 0; j < particleSystems.Length; j++)
		{
			particleSystems[j].enableEmission = false;
		}
		StartCoroutine(DoRecycle());
	}

	private IEnumerator DoRecycle()
	{
		yield return new WaitForSeconds(3f);
		FinishRecycle();
	}
}
