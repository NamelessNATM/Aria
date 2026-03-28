// Extracted from Monolith
public class MPFriendTableCell : MonoBehaviour
{
	public UIButton button;

	public UILabel buttonLabel;

	public UITexture avatar;

	public UISprite invitedIcon;

	public GameObject[] statusIcons;

	private static List<MPFriendTableCell> objectPool = new List<MPFriendTableCell>();

	private CSteamID steamID = CSteamID.Nil;

	public void Populate(CSteamID friendSteamID, string friendName, Texture friendAvatar, bool isOnline, Action<CSteamID> onButtonClick)
	{
		steamID = friendSteamID;
		avatar.mainTexture = friendAvatar;
		buttonLabel.text = friendName;
		EventDelegate.Set(button.onClick, delegate
		{
			onButtonClick(steamID);
		});
		if (isOnline)
		{
			statusIcons[0].SetActive(!isOnline);
			statusIcons[1].SetActive(isOnline);
		}
	}

	public static void PoolObject(MPFriendTableCell ob)
	{
		ob.gameObject.SetActive(value: false);
		objectPool.Add(ob);
		ob.button.onClick.Clear();
	}

	public static MPFriendTableCell CreateObject(Component prefab)
	{
		MPFriendTableCell mPFriendTableCell;
		if (objectPool.Count > 0)
		{
			mPFriendTableCell = objectPool[0];
			objectPool.RemoveAt(0);
			mPFriendTableCell.gameObject.SetActive(value: true);
		}
		else
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab.gameObject);
			mPFriendTableCell = gameObject.GetComponent<MPFriendTableCell>();
		}
		return mPFriendTableCell;
	}
}
