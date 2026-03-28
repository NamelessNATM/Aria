// Extracted from Monolith
public class UILabelAutotranslateContext : UILabelAutotranslate
{
	public List<AutotranslateContext> contexts;

	private IGame.GameType currentGameType;

	private Dictionary<IGame.GameType, string> contextMappings;

	private UILabelAutoupper autoUpper;

	protected override void Awake()
	{
		base.Awake();
		contextMappings = new Dictionary<IGame.GameType, string>();
		foreach (AutotranslateContext context in contexts)
		{
			foreach (object value in Enum.GetValues(typeof(IGame.GameType)))
			{
				int binary = context.binary;
				int num = (int)Mathf.Pow(2f, (int)value);
				if ((binary & num) > 0)
				{
					contextMappings.Add((IGame.GameType)(int)value, context.tag);
				}
			}
		}
	}

	protected override void OnEnable()
	{
		autoUpper = base.gameObject.GetComponent<UILabelAutoupper>();
		currentGameType = CGameManager.gameType;
		if (contextMappings.ContainsKey(currentGameType))
		{
			SetInitialText(contextMappings[currentGameType]);
		}
		if ((bool)autoUpper)
		{
			autoUpper.AutoUpper();
		}
		base.OnEnable();
	}
}
