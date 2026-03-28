// Extracted from Monolith
public class CSplashScreen : CGameOverlay
{
	private void Update()
	{
		if (!CUIManager.instance.canSkipVideo)
		{
			return;
		}
		if (Input.anyKey)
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

	public virtual void EscapeScreen()
	{
		StopAllCoroutines();
		CUIManager.instance.HideOverlay(this, -1f);
	}
}
