// Extracted from Monolith
public class IGameSetupSubScreen : IGameSubScreen
{
	public string title;

	public bool showTitle;

	public GameObject[] backgroundMode;

	public GameObject[] activeMode;

	public GameObject additionalInfoBox;

	public int screenIndex;

	public bool setupComplete;

	public bool progressBar;

	public string progressTitle;

	public override void Setup()
	{
		base.Setup();
		setupComplete = false;
		if ((bool)additionalInfoBox)
		{
			additionalInfoBox.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < backgroundMode.Length; i++)
		{
			NGUITools.SetActive(backgroundMode[i], state: false);
		}
	}

	public virtual bool CheckScreenLocked()
	{
		return false;
	}

	public virtual bool ChooseOption()
	{
		setupComplete = true;
		return true;
	}

	public virtual bool CheckClickPrevious()
	{
		return true;
	}

	public virtual float GetProgress()
	{
		return 0f;
	}
}
