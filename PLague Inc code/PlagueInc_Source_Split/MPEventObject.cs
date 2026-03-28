// Extracted from Monolith
public class MPEventObject : MonoBehaviour
{
	public MPPopupMessage data;

	public GameObject root;

	public Animator animator;

	public UIButton button;

	public GameObject highlightText;

	public UISprite icon;

	public UILabel titleLabel;

	public UILabel warningTitleLabel;

	public bool read;

	public void SetMessage(MPPopupMessage message, bool hasRead = false, bool showing = false)
	{
		data = message;
		if (data == null)
		{
			read = false;
			root.SetActive(value: false);
			return;
		}
		read = hasRead;
		root.SetActive(value: true);
		icon.spriteName = data.icon;
		titleLabel.text = data.title;
		warningTitleLabel.text = data.title;
		if (data.popupType == PopupMessage.PopupType.Default)
		{
			SetDefault();
		}
		else
		{
			SetWarning();
		}
		SetDisplayText(showing);
	}

	public void SetDisplayText(bool showing)
	{
		highlightText.SetActive(!read && showing);
		titleLabel.gameObject.SetActive(!read && showing);
	}

	public void FlashHighlight()
	{
		animator.SetTrigger("Warning");
	}

	public void SetDefault()
	{
		animator.SetTrigger("Default");
	}

	public void SetWarning()
	{
		animator.SetTrigger("WarningStop");
	}
}
