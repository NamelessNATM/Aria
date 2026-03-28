// Extracted from Monolith
public class Camera_Zoom : MonoBehaviour, ITutorial
{
	public static Camera_Zoom instance;

	public float CameraZoomIn = -5f;

	public float CameraZoomDefault = -15f;

	public float CameraZoomOut = -20f;

	public float CameraZoomSpeed = 0.5f;

	public float CameraZoomSpring = 7f;

	public float CameraSpringTime = 0.5f;

	public float CameraPanSpeed = 0.2f;

	public float CameraPanDelay = 0.2f;

	public float CameraTiltIn = -25f;

	public float CameraTiltOut;

	public float CameraKeySpeed = 20f;

	public float CameraKeyZoom = 30f;

	public Vector2 lowMin;

	public Vector2 lowMax;

	public Vector2 highMin;

	public Vector2 highMax;

	private Vector3 mOldMouse;

	public Vector3 mTargetPos;

	public Vector3 mCameraPos;

	private float mOffsetX;

	private float mOffsetY;

	private float mTargetFactor;

	private float mfScrollTimer;

	private bool mbIsScrolling;

	private bool mbCanMove;

	private float mfScrollSpringTime;

	public float currentZoomFactor;

	private List<UIScrollBar> CameraScrollBars = new List<UIScrollBar>();

	public bool IsScrolling => mbIsScrolling;

	public float ZoomFactor => mTargetFactor;

	private void Awake()
	{
		mbIsScrolling = false;
		mbCanMove = false;
		mfScrollTimer = 0f;
		SetCameraToDefault();
		if (Application.isPlaying)
		{
			instance = this;
		}
	}

	private void Start()
	{
		TutorialSystem.RegisterInterface(this);
	}

	private void LateUpdate()
	{
		UpdateCameraPosition();
	}

	private void UpdateCameraPosition()
	{
		float value = Time.deltaTime * CameraZoomSpring;
		value = Mathf.Clamp(value, 0f, 1f);
		bool flag = false;
		if (!CUIManager.instance.GetOpenOverlay(out var overlay) || overlay.GetType() != typeof(MultiplayerResultOverlay))
		{
			if (CActionManager.instance.ActionContinue("INPUT_IN"))
			{
				mTargetPos.z += CameraKeyZoom * COptionsManager.instance.KeySensivityConverted * Time.deltaTime;
				flag = true;
			}
			if (CActionManager.instance.ActionContinue("INPUT_OUT"))
			{
				mTargetPos.z -= CameraKeyZoom * COptionsManager.instance.KeySensivityConverted * Time.deltaTime;
				flag = true;
			}
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (!CUIManager.instance.IsHovering() && (flag || axis != 0f))
		{
			if (!Input.GetKey(KeyCode.LeftControl))
			{
				mfScrollSpringTime = CameraSpringTime;
				SetZoom(mTargetPos.z + axis * CameraZoomSpeed * COptionsManager.instance.MouseSensivityConverted);
			}
		}
		else
		{
			mfScrollSpringTime -= Time.deltaTime;
			if (mfScrollSpringTime < 0f && mTargetPos.z < CameraZoomDefault)
			{
				mTargetPos.z = CameraZoomDefault;
			}
		}
		mCameraPos.z += (mTargetPos.z - mCameraPos.z) * value;
		currentZoomFactor = Mathf.Clamp((mCameraPos.z - CameraZoomIn) / (CameraZoomDefault - CameraZoomIn), 0f, 1f);
		bool flag2 = false;
		if (!CHUDScreen.instance.newsHistory.gameObject.activeInHierarchy || !CSteamControllerManager.instance.controllerActive)
		{
			if (CActionManager.instance.ActionContinue("INPUT_LEFT"))
			{
				mTargetPos.x -= CameraKeySpeed * COptionsManager.instance.KeySensivityConverted * Time.deltaTime;
				flag2 = true;
			}
			if (CActionManager.instance.ActionContinue("INPUT_RIGHT"))
			{
				mTargetPos.x += CameraKeySpeed * COptionsManager.instance.KeySensivityConverted * Time.deltaTime;
				flag2 = true;
			}
			if (CActionManager.instance.ActionContinue("INPUT_UP"))
			{
				mTargetPos.y += CameraKeySpeed * COptionsManager.instance.KeySensivityConverted * Time.deltaTime;
				flag2 = true;
			}
			if (CActionManager.instance.ActionContinue("INPUT_DOWN"))
			{
				mTargetPos.y -= CameraKeySpeed * COptionsManager.instance.KeySensivityConverted * Time.deltaTime;
				flag2 = true;
			}
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial && flag2 && TutorialSystem.IsModuleActive("23A"))
		{
			PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
			pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
		}
		if ((Input.GetMouseButtonDown(0) || CSteamControllerManager.instance.GetActionDown(ESteamControllerDigitalAction.main_select)) && !CUIManager.instance.IsHovering())
		{
			mOldMouse = Input.mousePosition;
			mOldMouse.z = base.transform.position.z;
			mbCanMove = true;
		}
		else if ((Input.GetMouseButton(0) || CSteamControllerManager.instance.GetAction(ESteamControllerDigitalAction.main_select)) && mbCanMove)
		{
			mfScrollSpringTime = CameraSpringTime;
			Vector3 vector = GetComponent<Camera>().ScreenToWorldPoint(mOldMouse);
			mOldMouse = Input.mousePosition;
			mOldMouse.z = base.transform.position.z;
			Vector3 vector2 = GetComponent<Camera>().ScreenToWorldPoint(mOldMouse);
			if ((vector2 - vector).sqrMagnitude > 0.01f)
			{
				mbIsScrolling = true;
			}
			mTargetPos.x += vector2.x - vector.x;
			mTargetPos.y += vector2.y - vector.y;
		}
		else
		{
			float num = 0f;
			float num2 = 0f;
			bool flag3 = false;
			Vector3 mousePosition = Input.mousePosition;
			if (mousePosition.x > (float)Screen.width * 0.99f)
			{
				flag3 = true;
				num = 1f;
			}
			else if (mousePosition.x < (float)Screen.width * 0.01f)
			{
				flag3 = true;
				num = -1f;
			}
			if (mousePosition.y < (float)Screen.height * 0.01f)
			{
				flag3 = true;
				num2 = -1f;
			}
			else if (mousePosition.y > (float)Screen.height * 0.99f)
			{
				flag3 = true;
				num2 = 1f;
			}
			if (flag3)
			{
				mfScrollTimer += Time.deltaTime;
				if (mfScrollTimer > CameraPanDelay)
				{
					mTargetPos += new Vector3(CameraPanSpeed * num * COptionsManager.instance.MouseSensivityConverted, CameraPanSpeed * num2 * COptionsManager.instance.MouseSensivityConverted);
					mbIsScrolling = true;
					mbCanMove = true;
				}
			}
			else
			{
				mfScrollTimer = 0f;
				mbIsScrolling = false;
				mbCanMove = false;
			}
		}
		ClampTarget(currentZoomFactor);
		mCameraPos.x += (mTargetPos.x - mCameraPos.x) * value;
		mCameraPos.y += (mTargetPos.y - mCameraPos.y) * value;
		float num3 = CameraTiltIn + currentZoomFactor * (CameraTiltOut - CameraTiltIn);
		float f = num3 * ((float)Math.PI / 180f);
		float num4 = (0f - mCameraPos.z) * Mathf.Sin(f);
		if (Application.isPlaying && !mTargetPos.z.Equals(mCameraPos.z))
		{
			CInterfaceManager.instance.SetScaleFactor(currentZoomFactor);
		}
		GetComponent<Camera>().transform.rotation = Quaternion.Euler(new Vector3(num3, 0f, 0f));
		GetComponent<Camera>().transform.position = new Vector3(mCameraPos.x, mCameraPos.y + num4, mCameraPos.z);
	}

	public void SetZoom(float zoom)
	{
		mTargetPos.z = Mathf.Clamp(zoom, CameraZoomOut, CameraZoomIn);
		mTargetFactor = Mathf.Clamp((mTargetPos.z - CameraZoomIn) / (CameraZoomDefault - CameraZoomIn), 0f, 1f);
		for (int i = 0; i < CameraScrollBars.Count; i++)
		{
			CameraScrollBars[i].value = mTargetFactor;
		}
	}

	public void SetZoomFactor(float factor)
	{
		if (!base.enabled)
		{
			return;
		}
		mTargetFactor = Mathf.Clamp(factor, 0f, 1f);
		mTargetPos.z = CameraZoomIn + factor * (CameraZoomDefault - CameraZoomIn);
		for (int i = 0; i < CameraScrollBars.Count; i++)
		{
			CameraScrollBars[i].value = mTargetFactor;
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if (TutorialSystem.IsModuleActive("22A") && ZoomFactor < 0.5f)
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StopAllCoroutines();
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
			}
			else if (TutorialSystem.IsModuleActive("24A") && ZoomFactor > 0.5f)
			{
				PIETutorialSystem pIETutorialSystem2 = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem2.StopAllCoroutines();
				pIETutorialSystem2.StartCoroutine(pIETutorialSystem2.UpdateTutorial());
			}
		}
	}

	private void ClampTarget(float zoomFactor)
	{
		Vector2 vector = lowMin + zoomFactor * (highMin - lowMin);
		Vector2 vector2 = lowMax + zoomFactor * (highMax - lowMax);
		if (mTargetPos.x < vector.x)
		{
			mTargetPos.x = vector.x;
		}
		else if (mTargetPos.x > vector2.x)
		{
			mTargetPos.x = vector2.x;
		}
		if (mTargetPos.y < vector.y)
		{
			mTargetPos.y = vector.y;
		}
		else if (mTargetPos.y > vector2.y)
		{
			mTargetPos.y = vector2.y;
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(mCameraPos, 0.1f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(mTargetPos, 0.1f);
	}

	public void SetCameraToDefault()
	{
		mCameraPos.z = (mTargetPos.z = CameraZoomDefault);
		mCameraPos.x = (mTargetPos.x = 0f);
		mCameraPos.y = (mTargetPos.y = 0f);
		currentZoomFactor = (mTargetFactor = 1f);
		base.transform.position = mCameraPos;
		GetComponent<Camera>().transform.rotation = Quaternion.Euler(Vector3.zero);
		for (int i = 0; i < CameraScrollBars.Count; i++)
		{
			CameraScrollBars[i].value = 1f;
		}
	}

	public void DeltaCameraToDefault()
	{
		mTargetPos.z = CameraZoomDefault;
	}

	public void RegisterScrollBar(UIScrollBar scroll)
	{
		CameraScrollBars.Add(scroll);
		scroll.value = 1f;
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
[ExecuteInEditMode]
