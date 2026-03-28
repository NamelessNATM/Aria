// Extracted from Monolith
public class UIDropdownPopupElement : MonoBehaviour
{
	internal UIDropdownPopupList list;

	public UILabel nameLabel;

	public UILabelAutotranslate autoTranslateLabel;

	internal bool isActive;

	internal string value;

	public string elementText;

	private UIButton _button;

	private UIButton button
	{
		get
		{
			if (_button == null)
			{
				_button = GetComponent<UIButton>();
			}
			return _button;
		}
	}

	public void SetName(string name, bool autoTranslate = false)
	{
		elementText = name;
		if (autoTranslateLabel != null)
		{
			autoTranslateLabel.enabled = autoTranslate;
		}
		if (autoTranslateLabel != null && autoTranslate)
		{
			autoTranslateLabel.SetInitialText(elementText);
		}
		else
		{
			nameLabel.text = elementText;
		}
	}

	public void SetValue(string val)
	{
		value = val;
	}

	public void SetActive(bool b)
	{
		isActive = b;
		button.enabled = b;
	}

	public void OnClick()
	{
		if (isActive)
		{
			list.OnSelectElement(this);
		}
	}
}
