// Extracted from Monolith
public class CGSNameSubScreen : IGameSetupSubScreen
{
	public UILabelAutotranslate nameTitleLabel;

	public UIInput input;

	public UILabel selectedDiseaseName;

	public UIButton randomButton;

	private string initialValue;

	private CGSScreen cgsScreen;

	public override void Initialise()
	{
		base.Initialise();
		cgsScreen = gameScreen as CGSScreen;
		input.onValidate = ValidateName;
		EventDelegate.Add(input.onSubmit, OnSubmit);
		EventDelegate.Add(randomButton.onClick, OnClickRandomName);
	}

	public override void Setup()
	{
		base.Setup();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			if (!CSteamControllerManager.instance.controllerActive)
			{
				UICamera.selectedObject = input.gameObject;
			}
			if (!string.IsNullOrEmpty(CGameManager.game.SetupParameters.defaultName))
			{
				input.value = CGameManager.game.SetupParameters.defaultName;
				input.defaultText = string.Empty;
			}
			else
			{
				if (!PlayerPrefs.HasKey("CGSName-last" + cgsScreen.DiseaseType))
				{
					if (cgsScreen.DiseaseType == Disease.EDiseaseType.SIMIAN_FLU)
					{
						initialValue = "ALZ-113";
					}
					else if (cgsScreen.DiseaseType == Disease.EDiseaseType.VAMPIRE)
					{
						initialValue = "Nox Eternis";
					}
					else
					{
						initialValue = CLocalisationManager.GetText("FE_Plagues_Default_Name");
					}
				}
				else if (cgsScreen.DiseaseType == Disease.EDiseaseType.TUTORIAL)
				{
					initialValue = CLocalisationManager.GetText("FE_Plagues_Default_Name");
				}
				else
				{
					initialValue = PlayerPrefs.GetString("CGSName-last" + ((CGSScreen)gameScreen).DiseaseType);
				}
				UIInput.selection = null;
				input.value = initialValue;
				input.defaultText = string.Empty;
				UIInput.selection = input;
			}
			nameTitleLabel.SetInitialText("FE_Plagues_Name_Title");
		}
		else
		{
			cgsScreen.SetCanContinue(enabled: true);
		}
	}

	public void OnClickRandomName()
	{
		UIInput.selection = null;
		input.value = RandomNameGenerator.instance.GenerateName();
		input.defaultText = string.Empty;
		UIInput.selection = input;
	}

	public void Update()
	{
		if ((bool)gameScreen)
		{
			(gameScreen as CGSScreen).SetCanContinue(!string.IsNullOrEmpty(input.value));
		}
	}

	private void OnSubmit()
	{
		cgsScreen.OnClickNext();
	}

	private char ValidateName(string text, int index, char added)
	{
		if (text.Length >= 20)
		{
			return '\0';
		}
		return added;
	}

	public override bool ChooseOption()
	{
		if (!string.IsNullOrEmpty(input.value))
		{
			SaveName();
			(gameScreen as CGSScreen).DiseaseName = input.value;
			selectedDiseaseName.text = input.value;
			nameTitleLabel.SetInitialText("IG_Loading_Title");
			return base.ChooseOption();
		}
		return false;
	}

	public void SaveName()
	{
		Scenario currentLoadedScenario = CGameManager.game.CurrentLoadedScenario;
		if (currentLoadedScenario == null || string.IsNullOrEmpty(currentLoadedScenario.scenarioInformation.scenName))
		{
			PlayerPrefs.SetString("CGSName-last" + ((CGSScreen)gameScreen).DiseaseType, input.value);
		}
	}
}
