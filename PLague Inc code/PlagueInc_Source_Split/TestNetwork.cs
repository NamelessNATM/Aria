// Extracted from Monolith
public class TestNetwork : MonoBehaviour
{
	private List<ISaves.SaveMetaData> saves = new List<ISaves.SaveMetaData>();

	public string disconnectedGame;

	private bool multiplayer;

	private bool chosen;

	private Rect inviteWindow = new Rect(100f, 100f, 200f, 200f);

	private bool invites;

	private Vector2 friendScroll;

	private string sendMessage = string.Empty;

	private Vector2 messageScroll;

	private List<IPlayerInfo> friendList;

	private int highScoreMode;

	private string inviteID;

	private IPlayerInfo inviteSender;

	public List<IScores.Score> highScores;

	public List<string> lobbyChat = new List<string>();

	private void Start()
	{
		disconnectedGame = PlayerPrefs.GetString("disconnectedGame");
		saves = CGameManager.saves.GetSavedGames();
		CNetworkManager.network.chatMessageReceived += LobbyChatReceived;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length - 1; i++)
		{
			if (commandLineArgs[i] == "+connect_lobby")
			{
				StartCoroutine(TriggerInvite(commandLineArgs[i + 1]));
			}
		}
	}

	private IEnumerator TriggerInvite(string inviteID)
	{
		UnityEngine.Debug.LogError("Unimplemented");
		yield return null;
	}

	public void OnGUI()
	{
	}

	public void DrawInviteWindow(int window)
	{
		GUILayout.BeginVertical();
		if (inviteSender != null)
		{
			GUILayout.Label(inviteSender.avatar);
			GUILayout.Label(inviteSender.name);
			GUILayout.Label("Has invited you to a game.");
		}
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("ACCEPT"))
		{
			chosen = true;
			multiplayer = true;
			CNetworkManager.network.Initialize();
			inviteID = null;
		}
		if (GUILayout.Button("IGNORE"))
		{
			inviteID = null;
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
	}

	public void ScoresLoaded(List<IScores.Score> scores)
	{
		highScores = scores;
	}

	public void LobbyChatReceived(string msg, IPlayerInfo player)
	{
		if (player != CNetworkManager.network.LocalPlayerInfo)
		{
			lobbyChat.Add(player.name + ": " + msg);
		}
	}

	public void LobbyInviteReceived(string id, IPlayerInfo sender)
	{
		if (CNetworkManager.network.NetworkState != CNetworkManager.ENetworkState.InGame && CNetworkManager.network.NetworkState != CNetworkManager.ENetworkState.WaitingForReconnect)
		{
			inviteID = id;
			inviteSender = sender;
		}
	}

	private IEnumerator QuickStart()
	{
		yield return null;
		yield return null;
		uint casualDifficulty = 0u;
		StandardGame game = CGameManager.game as StandardGame;
		game.Difficulty = casualDifficulty;
		game.ChooseDisease("Test", Disease.EDiseaseType.BACTERIA);
		game.ChooseGenes(new Gene[0]);
		yield return null;
		game.ChooseCountry("usa");
	}
}
