// Extracted from Monolith
public class IGameSubScreen : MonoBehaviour
{
	internal IGameScreen gameScreen;

	public string category;

	public UIPanel panel;

	public virtual bool isActive => base.gameObject.activeInHierarchy;

	public virtual void Initialise()
	{
		if (!panel)
		{
			panel = GetComponent<UIPanel>();
		}
		CActionManager.instance.AddListener("INPUT_ACCEPT", Forward, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", Forward, base.gameObject);
		CActionManager.instance.AddListener("INPUT_GOBACK", Back, base.gameObject, -1);
		CActionManager.instance.AddListener("INPUT_EXIT", Back, base.gameObject, -1);
	}

	protected virtual void Back(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && !CUIManager.instance.IsActiveOverlay("Red_Confirm_Overlay") && !CUIManager.instance.IsActiveOverlay("Red_Settings_Overlay"))
		{
			Back();
		}
	}

	protected virtual void Back()
	{
		CUIManager.instance.GoBack();
	}

	protected virtual void Forward(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && !CUIManager.instance.IsActiveOverlay("Red_Confirm_Overlay") && !CUIManager.instance.IsActiveOverlay("Red_Settings_Overlay"))
		{
			Forward();
		}
	}

	protected virtual void Forward()
	{
	}

	public virtual void Setup()
	{
	}

	public virtual void SetActive(bool b)
	{
		NGUITools.SetActive(base.gameObject, b);
	}

	public virtual void Refresh()
	{
	}

	public virtual void FadeOut()
	{
		SetActive(b: false);
	}

	public virtual void FadeIn()
	{
		SetActive(b: true);
		Refresh();
	}

	public virtual void SetAlpha(float f)
	{
		if ((bool)panel)
		{
			panel.SetAlphaRecursive(f, rebuildList: false);
		}
	}
}
