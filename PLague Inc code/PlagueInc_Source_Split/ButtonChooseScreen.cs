// Extracted from Monolith
public class ButtonChooseScreen : MonoBehaviour
{
	public bool saveBreadcrumb;

	public string screenName;

	private UIButton button;

	private void Awake()
	{
		button = GetComponent<UIButton>();
	}

	public void OnClick()
	{
		if (!(button != null) || !button.isEnabled)
		{
			return;
		}
		if (CGameManager.gameType == IGame.GameType.Tutorial)
		{
			if ((screenName == "DiseaseScreen" && (TutorialSystem.IsModuleActive("6A") || TutorialSystem.IsModuleActive("11B"))) || (screenName == "HUDScreen" && (TutorialSystem.IsModuleActive("14B") || TutorialSystem.IsModuleActive("18F") || TutorialSystem.IsModuleActive("21D"))) || (screenName == "WorldScreen" && TutorialSystem.IsModuleActive("19B")))
			{
				PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
				StopAllCoroutines();
				StartCoroutine(DelayedScreenLaunch());
				return;
			}
			if (((screenName == "WorldScreen" || screenName == "HUDScreen") && (TutorialSystem.IsModuleActive("12A") || TutorialSystem.IsModuleActive("12B") || TutorialSystem.IsModuleActive("13A") || TutorialSystem.IsModuleActive("13B") || TutorialSystem.IsModuleActive("13C") || TutorialSystem.IsModuleActive("14A"))) || (screenName == "WorldScreen" && TutorialSystem.IsModuleActive("14B")) || ((screenName == "DiseaseScreen" || screenName == "WorldScreen" || screenName == "HUDScreen") && (TutorialSystem.IsModuleActive("18A") || TutorialSystem.IsModuleActive("18B") || TutorialSystem.IsModuleActive("18C") || TutorialSystem.IsModuleActive("18D") || TutorialSystem.IsModuleActive("18E"))) || ((screenName == "DiseaseScreen" || screenName == "WorldScreen") && TutorialSystem.IsModuleActive("18F")) || ((screenName == "DiseaseScreen" || screenName == "CountryScreen" || screenName == "HUDScreen") && (TutorialSystem.IsModuleActive("20A") || TutorialSystem.IsModuleActive("20B") || TutorialSystem.IsModuleActive("21A") || TutorialSystem.IsModuleActive("21B") || TutorialSystem.IsModuleActive("21C"))) || ((screenName == "DiseaseScreen" || screenName == "CountryScreen") && TutorialSystem.IsModuleActive("21D")))
			{
				return;
			}
		}
		else if (screenName == "PauseScreen" && CGameManager.IsMultiplayerGame)
		{
			CUIManager.instance.OpenMultiplayerPauseScreen(saveBreadcrumb);
			return;
		}
		if (saveBreadcrumb)
		{
			CUIManager.instance.SaveBreadcrumbCurrent();
		}
		CUIManager.instance.SetActiveScreen(screenName, 0f, 0f);
	}

	private IEnumerator DelayedScreenLaunch()
	{
		yield return new WaitForEndOfFrame();
		if (saveBreadcrumb)
		{
			CUIManager.instance.SaveBreadcrumbCurrent();
		}
		CUIManager.instance.SetActiveScreen(screenName, 0f, 0f);
	}
}
