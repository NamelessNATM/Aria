// Extracted from Monolith
public class HudTextObject : MonoBehaviour
{
	public UISprite infectedSprite;

	public UISprite deadSprite;

	public UILabel infectedNum;

	public UILabel deadNum;

	public UILabelAutotranslate infectedText;

	public UILabelAutotranslate deadText;

	public void SetInfectedSprite(string s)
	{
		infectedSprite.spriteName = s;
	}

	public void SetDeadSprite(string s)
	{
		deadSprite.spriteName = s;
	}

	public void SetInfectedText(string s)
	{
		infectedText.SetInitialText(s);
	}

	public void SetDeadText(string s)
	{
		deadText.SetInitialText(s);
	}

	public void SetInfectedNumber(string s)
	{
		infectedNum.text = s;
	}

	public void SetDeadNumber(string s)
	{
		deadNum.text = s;
	}
}
