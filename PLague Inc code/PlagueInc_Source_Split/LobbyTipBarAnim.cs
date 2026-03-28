// Extracted from Monolith
public class LobbyTipBarAnim : MonoBehaviour
{
	private const int MP_TOTAL_TIPS = 12;

	private const int COOP_TOTAL_TIPS = 14;

	private IGame.GameType gameType;

	public UILabel textLabel;

	private int currentTipId;

	public void Init(IGame.GameType gameType)
	{
		this.gameType = gameType;
		currentTipId = UnityEngine.Random.Range(0, GetTotalTips());
		UpdateTip();
	}

	private int GetTotalTips()
	{
		if (gameType == IGame.GameType.VersusMP)
		{
			return 12;
		}
		if (gameType == IGame.GameType.CoopMP)
		{
			return 14;
		}
		return 0;
	}

	public void UpdateTip()
	{
		currentTipId++;
		if (currentTipId >= GetTotalTips())
		{
			currentTipId = 0;
		}
		if (gameType == IGame.GameType.VersusMP)
		{
			textLabel.text = CLocalisationManager.GetText("MP_Lobby_Tip" + (currentTipId + 1));
		}
		else if (gameType == IGame.GameType.CoopMP)
		{
			textLabel.text = CLocalisationManager.GetText("MP_Coop_Lobby_Tip" + (currentTipId + 1));
		}
		else
		{
			textLabel.text = string.Empty;
		}
	}
}
