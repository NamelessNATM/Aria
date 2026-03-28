// Extracted from Monolith
public class JumpToSubScreenButton : MonoBehaviour
{
	public IGameSetupSubScreen subScreen;

	public void OnPress(bool pressed)
	{
		if (pressed)
		{
			subScreen.gameScreen.SendMessage("JumpToSubScreen", subScreen);
		}
	}
}
