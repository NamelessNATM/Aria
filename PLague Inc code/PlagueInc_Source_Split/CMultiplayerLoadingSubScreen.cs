// Extracted from Monolith
public class CMultiplayerLoadingSubScreen : IGameSubScreen
{
	public MPLoadingPlayerSlotUI[] playerSlots;

	public UILabel counterLabel;

	private INetwork network;

	public override void Initialise()
	{
		base.Initialise();
	}

	public override void SetActive(bool state)
	{
		base.SetActive(state);
		if (!state)
		{
			return;
		}
		network = CNetworkManager.network;
		if (playerSlots != null && playerSlots.Length > 0 && playerSlots.Length == network.NumberOfConnectedPlayers)
		{
			int num = 0;
			MPLoadingPlayerSlotUI[] array = playerSlots;
			foreach (MPLoadingPlayerSlotUI mPLoadingPlayerSlotUI in array)
			{
				IPlayerInfo playerInfo = network.PlayerInfos[num];
				string playerName = playerInfo.name;
				string plagueName = playerInfo.disease.name;
				string plagueType = playerInfo.disease.diseaseType.ToString();
				Color diseaseColor = playerInfo.diseaseColor;
				Texture2D avatar = playerInfo.avatar;
				mPLoadingPlayerSlotUI.Set(playerName, plagueName, plagueType, diseaseColor, avatar);
				num++;
			}
			if (counterLabel != null)
			{
				counterLabel.text = "0";
			}
			StartCoroutine(LoadGame());
		}
		else
		{
			UnityEngine.Debug.LogError("Player slots mismatch or invalid. Therefore unable to setup playerslots and load game");
		}
	}

	private IEnumerator LoadGame()
	{
		yield return null;
	}
}
