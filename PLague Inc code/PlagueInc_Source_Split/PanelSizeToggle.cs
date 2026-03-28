// Extracted from Monolith
public class PanelSizeToggle : MonoBehaviour
{
	public UIButton[] buttonOpen;

	public UIButton[] buttonClose;

	public UIPanel panelResize;

	public UIGrid grid;

	private Vector4 initialClip;

	private Vector4 openClip;

	public bool IsOpen => panelResize.isActiveAndEnabled;

	private void Awake()
	{
		initialClip = panelResize.clipRange;
		for (int i = 0; i < buttonOpen.Length; i++)
		{
			EventDelegate.Add(buttonOpen[i].onClick, OpenPanel);
		}
		for (int j = 0; j < buttonClose.Length; j++)
		{
			EventDelegate.Add(buttonClose[j].onClick, ClosePanel);
		}
	}

	private void CalculateOpenClip()
	{
		float num = 0f;
		for (int i = 0; i < grid.transform.childCount; i++)
		{
			if (grid.transform.GetChild(i).gameObject.activeSelf)
			{
				num += grid.cellHeight;
			}
		}
		openClip = new Vector4(initialClip.x, initialClip.y - (num - initialClip.w) / 2f, initialClip.z, num);
	}

	private void OpenPanel()
	{
		CalculateOpenClip();
		panelResize.gameObject.SetActive(value: true);
		SpringPanelSize.Begin(panelResize.gameObject, openClip, 10f);
		for (int i = 0; i < buttonOpen.Length; i++)
		{
			NGUITools.SetActive(buttonOpen[i].gameObject, state: false);
		}
		for (int j = 0; j < buttonClose.Length; j++)
		{
			NGUITools.SetActive(buttonClose[j].gameObject, state: true);
		}
	}

	private void ClosePanel()
	{
		SpringPanelSize.Begin(panelResize.gameObject, initialClip, 10f);
		panelResize.GetComponent<SpringPanelSize>().onFinished = delegate
		{
			panelResize.gameObject.SetActive(value: false);
		};
		for (int i = 0; i < buttonOpen.Length; i++)
		{
			NGUITools.SetActive(buttonOpen[i].gameObject, state: true);
		}
		for (int j = 0; j < buttonClose.Length; j++)
		{
			NGUITools.SetActive(buttonClose[j].gameObject, state: false);
		}
	}

	public void SetOpen(bool b)
	{
		if (b)
		{
			panelResize.gameObject.SetActive(value: true);
		}
		if (b)
		{
			CalculateOpenClip();
		}
		for (int i = 0; i < buttonOpen.Length; i++)
		{
			NGUITools.SetActive(buttonOpen[i].gameObject, !b);
		}
		for (int j = 0; j < buttonClose.Length; j++)
		{
			NGUITools.SetActive(buttonClose[j].gameObject, b);
		}
		SpringPanelSize.Begin(panelResize.gameObject, (!b) ? initialClip : openClip, 10f);
		panelResize.Refresh();
	}
}
