// Extracted from Monolith
public class TooltipActionKeyObject : TooltipObject
{
	[Tooltip("Name of the relevant action in the Action Manager")]
	public string actionName;

	private string format = "{0} [{1}]";

	public override string Text
	{
		get
		{
			KeyCode keyCode = CActionManager.instance.ActionGetKey(actionName);
			string text = base.Text;
			if (keyCode == KeyCode.None)
			{
				return text;
			}
			return string.Format(format, text, CActionManager.FriendlyName(keyCode));
		}
	}
}
public abstract class TooltipBase : MonoBehaviour
{
	public bool ignoreOptionsSettings;

	[Tooltip("Controls how quickly a tooltip is displayed when the element is hovered over.")]
	public UITooltip.DisplaySpeed displaySpeed;

	public virtual string Text
	{
		get
		{
			if (Refresh())
			{
				return CLocalisationManager.GetLocalisedText(LocalisationTag, Variables);
			}
			return string.Empty;
		}
	}

	public virtual string LocalisationTag { get; set; }

	public virtual Dictionary<string, string> Variables { get; set; }

	public virtual void Awake()
	{
		Variables = new Dictionary<string, string>();
		COptionsManager.instance.RegisterTooltip(this);
	}

	private void OnDestroy()
	{
		COptionsManager.instance.UnregisterTooltip(this);
	}

	public virtual bool Refresh()
	{
		return true;
	}

	protected string Localised(string tag)
	{
		return CLocalisationManager.GetText(tag);
	}

	protected string LocalisedParameters(string tag, Dictionary<string, string> variables)
	{
		return CLocalisationManager.GetLocalisedText(tag, variables);
	}
}
