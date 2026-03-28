// Extracted from Monolith
public class DefconObject : MonoBehaviour
{
	public UISprite background;

	public UISprite icon;

	public UILabel label;

	private int currentState;

	public int State
	{
		get
		{
			return currentState;
		}
		set
		{
			SetDefconState(value);
		}
	}

	public int Max => 6;

	private void Start()
	{
		label.text = currentState.ToString();
		icon.spriteName = "Icon_Defcon_0";
		background.spriteName = "Icon_Defcon_Base_0";
	}

	public void SetDefconState(int state)
	{
		if (state != currentState)
		{
			if (currentState < state && state <= 6)
			{
				CSoundManager.instance.PlaySFX("defconchange_up");
			}
			else if (currentState > state && state >= 0)
			{
				CSoundManager.instance.PlaySFX("defconchange_down");
			}
			currentState = state;
			label.text = currentState.ToString();
			icon.spriteName = "Icon_Defcon_" + currentState;
			background.spriteName = "Icon_Defcon_Base_" + currentState;
		}
	}
}
