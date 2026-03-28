// Extracted from Monolith
public class VampireTravelObject : VehicleObject
{
	private IGame game;

	private bool moving;

	private float randSpeed = 1f;

	public GameObject landingEffect;

	public GameObject flyingEffect;

	public SpriteRenderer spriteRenderer;

	public Animator animator;

	public override void Initialise(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		base.Initialise(vehicle, source, destination, color, colorRef);
		Vector3 vector = new Vector3(0f, 0f, -0.05f);
		mStartPos = source.transform.position + vector;
		mTargetPos = destination.transform.position + vector;
		SetupVampire(vehicle, source, destination, color, colorRef);
		game = CGameManager.game;
		base.name = "Vampire Flying";
	}

	public override void InitialiseTargeted(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef, Vector3? startPos = null, Vector3? endPos = null)
	{
		base.InitialiseTargeted(vehicle, source, destination, color, colorRef, startPos, endPos);
		Vector3 vector = new Vector3(0f, 0f, -0.1f);
		mStartPos = (startPos.HasValue ? startPos.Value : source.transform.position) + vector;
		mTargetPos = (endPos.HasValue ? endPos.Value : destination.transform.position) + vector;
		game = CGameManager.game;
		SetupVampire(vehicle, source, destination, color, colorRef);
	}

	private void SetupVampire(Vehicle vehicle, CountryView source, CountryView destination, Color color, Color colorRef)
	{
		moving = false;
		mfFactor = 0f;
		diseaseDotCounter = 0f;
		diseased = true;
		Vector3 vector = mStartPos;
		Vector3 vector2 = mTargetPos;
		Vector3 normalized = (vector2 - vector).normalized;
		vector.z -= 0.2f;
		vector2.z -= 0.7f;
		float magnitude = (vector2 - vector).magnitude;
		mfDistance = Vector3.Distance(mStartPos, mTargetPos);
		float num = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
		float num2 = 0f;
		float num3 = 40f;
		if (normalized.x >= 0f)
		{
			if (num > 180f)
			{
				num -= 360f;
			}
			num2 = Mathf.Clamp(num, 0f - num3, num3);
		}
		else
		{
			if (num < 0f)
			{
				num += 360f;
			}
			num2 = Mathf.Clamp(num, 180f - num3, 180f + num3);
		}
		if (normalized.x > 0f)
		{
			spriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, num2);
			spriteRenderer.flipX = true;
		}
		else
		{
			spriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, num2 - 180f);
			spriteRenderer.flipX = false;
		}
		base.transform.position = mStartPos;
		InitialiseDiseaseTrail();
		randSpeed = CUtils.FloatRand(0.9f, 1.1f);
		mfFactorSpeed = mpVehicle.hordeSpeed * randSpeed;
		flyingEffect.SetActive(value: true);
		landingEffect.SetActive(value: false);
		base.gameObject.SetActive(value: true);
		base.enabled = true;
		moving = true;
	}

	private void Update()
	{
		if (!moving || game == null || game.CurrentGameState == IGame.GameState.EndGame)
		{
			return;
		}
		if ((float)game.ActualSpeed > 0.5f)
		{
			animator.speed = game.ActualSpeed;
		}
		else
		{
			animator.speed = 0f;
		}
		if (game.ActualSpeed == 0)
		{
			return;
		}
		mpVehicle.travelProgress = mfFactor;
		mfFactorSpeed = randSpeed * mpVehicle.hordeSpeed;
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
			CInterfaceManager.instance.UpdateVampires();
			return;
		}
		float num = mfFactorSpeed * VehicleObject.BASE_SPEED_MULTIPLIER * game.DeltaGameTime;
		mfFactor += num / (mfDistance + 0.01f);
		base.transform.position = Vector3.Lerp(mStartPos, mTargetPos, mfFactor);
		base.transform.localRotation = Camera_Zoom.instance.transform.localRotation;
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
		StartCoroutine(DoRecycle());
	}

	private IEnumerator DoRecycle()
	{
		landingEffect.SetActive(value: true);
		yield return null;
		flyingEffect.SetActive(value: false);
		yield return new WaitForSeconds(1f);
		FinishRecycle();
	}

	protected override void FinishRecycle()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
[XmlRoot("Generator")]
