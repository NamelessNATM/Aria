// Extracted from Monolith
public class UIDropdownPopupHeader : MonoBehaviour
{
	public UILabel nameLabel;

	public UILabelAutotranslate autoTranslateLabel;

	public void SetTitle(string str, bool autoTranslate = false)
	{
		if (autoTranslateLabel != null)
		{
			autoTranslateLabel.enabled = autoTranslate;
		}
		if (autoTranslateLabel == null || !autoTranslate)
		{
			nameLabel.text = str;
		}
		else
		{
			autoTranslateLabel.SetInitialText(str);
		}
	}
}
