// Extracted from Monolith
public class MPLoadingPlayerSlotUI : MonoBehaviour
{
	public UILabel playerName;

	public UILabel plagueName;

	public UILabel plagueType;

	public UISprite diseaseColor;

	public UITexture playerAvatar;

	public void Set(string playerName, string plagueName, string plagueType, Color diseaseColor, Texture playerAvatar)
	{
		this.playerName.text = playerName;
		this.plagueName.text = plagueName;
		this.plagueType.text = plagueType;
		this.diseaseColor.color = diseaseColor;
		this.playerAvatar.mainTexture = playerAvatar;
		if (!this.playerName && !this.plagueName && !this.plagueType && !this.diseaseColor && !this.playerAvatar)
		{
			UnityEngine.Debug.LogError("PlayerSlotUI elements not linked in editor");
		}
	}
}
