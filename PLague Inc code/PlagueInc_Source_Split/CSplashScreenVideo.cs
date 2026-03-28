// Extracted from Monolith
public class CSplashScreenVideo : MonoBehaviour
{
	public MoviePlayer moviePlayer;

	public GameObject scaleObject;

	private bool playbackStarted;

	private bool skipping;

	private void Start()
	{
		if (COptionsManager.instance.videoSettings.playVideo == EState.On)
		{
			moviePlayer.Initialise();
			StartCoroutine(BeginPlayback());
			Screen.lockCursor = true;
			Cursor.visible = false;
			CSteamControllerManager.instance.LockAndHideCursor(lockedHidden: true);
		}
		else
		{
			EscapeScreen();
		}
	}

	private IEnumerator BeginPlayback()
	{
		yield return new WaitForSeconds(1f);
		CUIManager.instance.ClearAllCameras();
		CUIManager.instance.hexGrid.GetComponent<UIPanel>().SetAlphaRecursive(0f, rebuildList: true);
		while (!moviePlayer.movieTexture.isReadyToPlay)
		{
			yield return null;
		}
		CUIManager.instance.IntroSplashReadyToPlay();
		moviePlayer.Play();
	}

	public void EscapeScreen()
	{
		if (!skipping)
		{
			skipping = true;
			StartCoroutine(CoLoadGame());
		}
	}

	private IEnumerator CoLoadGame()
	{
		if ((bool)moviePlayer)
		{
			moviePlayer.Stop();
		}
		yield return new WaitForSeconds(0.5f);
		Screen.lockCursor = false;
		Cursor.visible = true;
		CSteamControllerManager.instance.LockAndHideCursor(lockedHidden: false);
		CUIManager.instance.hexGrid.GetComponent<UIPanel>().SetAlphaRecursive(1f, rebuildList: true);
		if (!CUIManager.instance.canSkipVideo)
		{
			if ((bool)moviePlayer.gameObject)
			{
				moviePlayer.gameObject.SetActive(value: false);
			}
			CUIManager.instance.SetActiveScreen("SplashLoadingScreen", 0f, 0f);
			while (!CUIManager.instance.canSkipVideo)
			{
				yield return null;
			}
		}
		DynamicMusic.instance.startMusic();
		CUIManager.instance.ShowInitialScreen();
		if (moviePlayer.gameObject.activeSelf)
		{
			moviePlayer.gameObject.SetActive(value: false);
		}
		if (Application.isPlaying)
		{
			UnityEngine.Object.DestroyImmediate(moviePlayer.movieTexture);
			UnityEngine.Object.Destroy(moviePlayer.gameObject);
		}
		yield return new WaitForSeconds(0.5f);
		Resources.UnloadUnusedAssets();
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		if (!moviePlayer || !moviePlayer.movieTexture)
		{
			return;
		}
		if (playbackStarted)
		{
			if (Input.anyKeyDown)
			{
				EscapeScreen();
			}
			if (!moviePlayer.movieTexture.isPlaying)
			{
				EscapeScreen();
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				if (Input.GetMouseButton(i))
				{
					EscapeScreen();
					return;
				}
			}
			CSteamControllerManager instance = CSteamControllerManager.instance;
			if (instance.GetAction(instance.currentSelectAction))
			{
				EscapeScreen();
			}
		}
		else if (moviePlayer.movieTexture.isPlaying)
		{
			playbackStarted = true;
		}
	}
}
