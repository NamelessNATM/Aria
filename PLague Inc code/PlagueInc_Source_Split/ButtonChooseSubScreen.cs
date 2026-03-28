// Extracted from Monolith
public class ButtonChooseSubScreen : MonoBehaviour
{
	public bool saveBreadcrumb;

	public IGameSubScreen[] subScreens;

	public Action<bool> onClickCallback;

	public void OnClick()
	{
		StartCoroutine(DoClick());
	}

	private IEnumerator DoClick()
	{
		yield return new WaitForEndOfFrame();
		if (base.enabled)
		{
			if (saveBreadcrumb)
			{
				CUIManager.instance.SaveBreadcrumbCurrent();
			}
			for (int i = 0; i < subScreens.Length; i++)
			{
				CUIManager.instance.SetSubScreen(subScreens[i]);
			}
		}
		if (onClickCallback != null)
		{
			onClickCallback(base.enabled);
		}
	}
}
