// Extracted from Monolith
public class LobbyGameModeStatusUI : MonoBehaviour
{
	public UILabel VSLabel;

	public UILabel COOPLabel;

	public UISprite gameModeIcon_A;

	public UISprite gameModeIcon_B;

	public UIToggle p1StatusToggle;

	public GameObject startingGameRoot;

	public UILabel startingGameLbl;

	public GameObject gameStatusRoot;

	public UILabel gameStatusLabel;

	public UILabel gameStatusTimerLabel;

	public GameObject gameStatusPlaceholder;

	public UIButton cancelSearchButton;

	public UIButton quitGameButton;

	public UILabel cancelSearchLabel;

	public UIButton quickMatchButton;

	public UIButton practiceMatchButton;

	public UIButton inviteFriendButton;

	public UIButton backToMenuButton;

	public UIButton sendInviteButton;

	public UIButton startPracticeGameButton;

	public GameObject sendInviteLoadingWidget;

	public UILabel debugLabel;

	[Header("Difficulty")]
	public GameObject difficultyPresetRoot;

	public UISprite difficultyPresetIcon;

	public UILabel difficultyPresetLabel;

	public GameObject difficultyTogglesRoot;

	public LobbyDifficultyToggle[] difficultyToggles;

	public UILabel difficultyStatusLabel;
}
