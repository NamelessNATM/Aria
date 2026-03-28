// Extracted from Monolith
public class TooltipNexusDead : TooltipBase
{
	public bool isPlayerNexus;

	public override string Text
	{
		get
		{
			if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				return CLocalisationManager.GetText((!isPlayerNexus) ? "MP_Tooltip_Partner_Discovered" : "MP_Tooltip_Own_Disease_Discovered");
			}
			return CLocalisationManager.GetText((!isPlayerNexus) ? "MP_Tooltip_Enemy_Discovered" : "MP_Tooltip_Disease_Discovered");
		}
	}
}
