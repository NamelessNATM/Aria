// Extracted from Monolith
public class HighlightCustomDismiss : MonoBehaviour, ITutorial
{
	public string moduleName = string.Empty;

	public TutorialDismissAction dismissAction;

	public TutorialModuleObject tutorialModuleObject;

	private PIETutorialSystem tutorialSystem;

	private void Awake()
	{
		tutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
		if (tutorialModuleObject == null)
		{
			tutorialModuleObject = GetComponentInParent<TutorialModuleObject>();
		}
		TutorialSystem.RegisterInterface(this);
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
		if (!(tutorialSystem == null) && !(tutorialModuleObject == null) && dismissAction == TutorialDismissAction.Begin)
		{
			if (withModule.Name == moduleName)
			{
				base.gameObject.SetActive(value: false);
			}
			if (tutorialModuleObject.tutorialHighlightTransforms.All((Transform h) => !h.gameObject.activeSelf))
			{
				tutorialModuleObject.gameObject.SetActive(value: false);
			}
		}
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
		if (!(tutorialSystem == null) && !(tutorialModuleObject == null) && dismissAction == TutorialDismissAction.Complete)
		{
			if (completedModule.Name == moduleName)
			{
				base.gameObject.SetActive(value: false);
			}
			if (tutorialModuleObject.tutorialHighlightTransforms.All((Transform h) => !h.gameObject.activeSelf))
			{
				tutorialModuleObject.gameObject.SetActive(value: false);
			}
		}
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
		base.gameObject.SetActive(value: false);
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
		base.gameObject.SetActive(value: true);
	}
}
namespace AurochDigital
{
	public interface ITutorial
	{
		void OnTutorialBegin(AurochDigital.Tutorial.Module withModule);

		void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule);

		void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule);

		void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule);

		void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule);

		void OnTutorialResume(AurochDigital.Tutorial.Module currentModule);
	}
}
namespace AurochDigital.Tutorial
{
