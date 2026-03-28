// Extracted from Monolith
public class NetworkDebugOverlay : CGameOverlay
{
	public UIButton hideButton;

	public UILabel connectedPeersLabel;

	public UILabel networkStateLabel;

	public UILabel isServerLabel;

	public UILabel latencyLabel;

	public UILabel pollDurationLabel;

	public UILabel receivedRPCLogLabel;

	public UILabel sentRPCLogLabel;

	public UILabel lobbyIDLabel;

	public UILabel hostNameLabel;

	public UILabel friendModeLabel;

	public UILabel diseaseModeLabel;

	public UILabel countryStartChoiceLabel;

	public UILabel winConditionLabel;

	public UILabel numberOfPlayersLabel;

	private CUIManager uiManager;

	private CNetworkSteam network;

	private TaskHandler taskHandler;

	public override void Initialise()
	{
		base.Initialise();
		uiManager = CUIManager.instance;
		network = CNetworkManager.network as CNetworkSteam;
		taskHandler = TaskHandler.Instance;
		EventDelegate.Set(hideButton.onClick, delegate
		{
			uiManager.HideOverlay(this, -1f);
		});
	}

	public override void Setup()
	{
		base.Setup();
	}

	public override void SetActive(bool state)
	{
		base.SetActive(state);
		if (state)
		{
			taskHandler.AddTask(delegate
			{
				List<IPlayerInfo> playerInfos = network.PlayerInfos;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (IPlayerInfo item in playerInfos)
				{
					stringBuilder.Append(item.name);
					stringBuilder.Append(' ');
					stringBuilder.Append("Speed:");
					stringBuilder.Append(item.gameSpeed);
					stringBuilder.AppendLine();
				}
				connectedPeersLabel.text = stringBuilder.ToString();
				networkStateLabel.text = network.NetworkState.ToString();
				isServerLabel.text = network.IsServer.ToString();
			}, "networkDebugLabelUpdates", 0f, repeating: true);
		}
		else
		{
			taskHandler.CancelTask("networkDebugLabelUpdates");
		}
	}
}
