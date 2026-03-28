// Extracted from Monolith
public class CMultiplayerScreen : IGameScreen
{
	public override void Initialise()
	{
		base.Initialise();
	}

	public override void SetActive(bool state)
	{
		base.SetActive(state);
		if (state)
		{
			SetActiveSubScreen(GetSubScreen("Multi_Prototype"));
		}
	}
}
