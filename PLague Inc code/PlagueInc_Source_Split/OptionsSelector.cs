// Extracted from Monolith
public class OptionsSelector : MonoBehaviour
{
	public UIButton optionNext;

	public UIButton optionPrev;

	public UILabelAutotranslate optionCurrent;

	public List<string> optionEnum;

	public List<string> optionLoc;

	public string enumName;

	private Dictionary<string, string> mLocalisationMap;

	private int mnCurrent;

	private Action<bool> callback;

	public void OnEnable()
	{
		if (mLocalisationMap == null)
		{
			mLocalisationMap = new Dictionary<string, string>();
			for (int i = 0; i < optionEnum.Count; i++)
			{
				mLocalisationMap.Add(optionEnum[i], optionLoc[i]);
			}
		}
		if (mnCurrent > 0 && mnCurrent < optionEnum.Count)
		{
			Set(mnCurrent);
		}
	}

	public string Move(bool isNext)
	{
		int num = (mnCurrent += (isNext ? 1 : (-1)));
		if (num >= optionEnum.Count)
		{
			num = 0;
		}
		else if (num < 0)
		{
			num = optionEnum.Count - 1;
		}
		return Set(num);
	}

	public string Set(int i)
	{
		if (i < 0)
		{
			return "Error";
		}
		mnCurrent = i;
		optionCurrent.SetInitialText(optionLoc[i]);
		return optionEnum[i];
	}

	public string SetByName(string optionName)
	{
		return Set(optionEnum.IndexOf(optionName));
	}

	public void AddCallbackDelegate(Action<bool> callback)
	{
		this.callback = callback;
		EventDelegate.Set(optionPrev.onClick, OnClickNext);
		EventDelegate.Set(optionNext.onClick, OnClickPrev);
	}

	public void RemoveCallbackDelegate()
	{
		EventDelegate.Remove(optionPrev.onClick, OnClickNext);
		EventDelegate.Remove(optionNext.onClick, OnClickPrev);
	}

	protected void OnClickNext()
	{
		if (callback != null)
		{
			callback(obj: true);
		}
	}

	protected void OnClickPrev()
	{
		if (callback != null)
		{
			callback(obj: false);
		}
	}
}
