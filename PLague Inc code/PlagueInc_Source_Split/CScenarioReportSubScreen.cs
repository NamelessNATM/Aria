// Extracted from Monolith
public class CScenarioReportSubScreen : CMainSubScreen
{
	public UIButton ReportButton;

	public UIInput ReasonField;

	public UILabel scenarioName;

	private string ReportedScenario;

	private string ReportedText;

	private void Initalise()
	{
	}

	public void SetInformation(ScenarioInformation selectedScenario)
	{
		scenarioName.text = selectedScenario.scenTitle;
	}
}
