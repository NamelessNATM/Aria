// Extracted from Monolith
public class GameParameters
{
	public string hostPlayerID = string.Empty;

	public int multiplayerGameVersion;

	public INetwork.FriendMode friendMode;

	public int numberOfPlayers = 2;

	public int playerRating;

	public string lobbyID = string.Empty;

	public int gameDifficulty;

	public IGame.GameType gameType = IGame.GameType.VersusMP;

	[NonSerialized]
	public int gameSearchTimeout = 5;

	public static IDictionary<string, string> GetEmptyLobbyData()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["hostPlayerID"] = string.Empty;
		dictionary["friendMode"] = INetwork.FriendMode.Private.ToString();
		dictionary["multiplayerGameVersion"] = "-1";
		dictionary["numberOfPlayers"] = "-1";
		dictionary["multiplayerGameType"] = 6.ToString();
		dictionary["gameDifficulty"] = "0";
		return dictionary;
	}

	public IDictionary<string, string> GetLobbyData()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["hostPlayerID"] = hostPlayerID;
		dictionary["friendMode"] = friendMode.ToString();
		dictionary["multiplayerGameVersion"] = multiplayerGameVersion.ToString();
		dictionary["numberOfPlayers"] = numberOfPlayers.ToString();
		dictionary["playerRating"] = playerRating.ToString();
		int num = (int)gameType;
		dictionary["multiplayerGameType"] = num.ToString();
		dictionary["gameDifficulty"] = gameDifficulty.ToString();
		return dictionary;
	}
}
namespace AurochDigital
{
