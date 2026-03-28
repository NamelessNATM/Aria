// Extracted from Monolith
public class CMainSubScreen : IGameSubScreen
{
	public UIButton buttonBack;

	public override void Initialise()
	{
		base.Initialise();
		if (buttonBack != null)
		{
			EventDelegate.Set(buttonBack.onClick, Back);
		}
	}
}
