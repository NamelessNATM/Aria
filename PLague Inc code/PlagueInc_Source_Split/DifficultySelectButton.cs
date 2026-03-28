// Extracted from Monolith
public class DifficultySelectButton : MonoBehaviour
{
	public UIImageButton button;

	internal CGSDifficultySubScreen subScreen;

	public int difficulty;

	private bool _isSelected;

	public bool isSelected
	{
		get
		{
			return _isSelected;
		}
		private set
		{
			_isSelected = value;
		}
	}

	private void Awake()
	{
		button = GetComponent<UIImageButton>();
	}

	public void SetSelected(bool isActive)
	{
		if (!button)
		{
			button = GetComponent<UIImageButton>();
		}
		button.OnSelected(isActive);
		isSelected = isActive;
	}

	public void OnButtonClick()
	{
		subScreen.ChooseDifficulty(this, CSteamControllerManager.instance.controllerNavActive);
	}

	public void SetEnabled(bool isActive)
	{
		base.gameObject.SetActive(isActive);
	}
}
