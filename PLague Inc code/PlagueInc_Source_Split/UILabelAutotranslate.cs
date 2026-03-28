// Extracted from Monolith
public class UILabelAutotranslate : MonoBehaviour
{
	internal string originalLabelText;

	internal string currentLanguage;

	internal string currentLocalisedScenario;

	private UILabel label;

	private bool useLocalisation = true;

	private UIStretch[] stretchers;

	public virtual void SetInitialText(string newText, bool useLocalisation = true)
	{
		if (label == null)
		{
			label = GetComponent<UILabel>();
		}
		if (label != null)
		{
			this.useLocalisation = useLocalisation;
			originalLabelText = newText;
			label.text = ((!useLocalisation) ? originalLabelText : CLocalisationManager.GetText(originalLabelText));
			currentLanguage = CLocalisationManager.ActiveLanguage;
		}
		else
		{
			UnityEngine.Debug.Log("GameObject has no UILabel: " + base.gameObject.name);
			UnityEngine.Object.Destroy(this);
		}
	}

	public virtual void AutoTranslate()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (label == null)
		{
			label = GetComponent<UILabel>();
			if (label != null)
			{
				originalLabelText = label.text;
				label.text = ((!useLocalisation) ? originalLabelText : CLocalisationManager.GetText(originalLabelText));
				currentLanguage = CLocalisationManager.ActiveLanguage;
			}
			else
			{
				UnityEngine.Object.Destroy(this);
			}
		}
		else if (currentLanguage != CLocalisationManager.ActiveLanguage || currentLocalisedScenario != CLocalisationManager.CustomLocalisedScenario)
		{
			label.text = ((!useLocalisation) ? originalLabelText : CLocalisationManager.GetText(originalLabelText));
			currentLanguage = CLocalisationManager.ActiveLanguage;
			currentLocalisedScenario = CLocalisationManager.CustomLocalisedScenario;
		}
		if (stretchers != null)
		{
			for (int i = 0; i < stretchers.Length; i++)
			{
				stretchers[i].UpdateStretch();
			}
		}
	}

	protected virtual void Awake()
	{
		stretchers = GetComponentsInChildren<UIStretch>();
	}

	protected virtual void OnEnable()
	{
		AutoTranslate();
		StartCoroutine(RepositionTable(base.transform.parent.GetComponent<UITable>()));
	}

	private IEnumerator RepositionTable(UITable table)
	{
		if (!(table == null))
		{
			table.Reposition();
			yield return null;
			table.Reposition();
		}
	}
}
[Serializable]
