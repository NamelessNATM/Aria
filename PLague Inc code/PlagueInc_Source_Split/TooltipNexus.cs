// Extracted from Monolith
public class TooltipNexus : TooltipBase
{
	public bool isPlayerNexus;

	public override string Text
	{
		get
		{
			if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				return CLocalisationManager.GetText((!isPlayerNexus) ? "MP_Tooltip_Partner_Nexus" : "MP_Tooltip_Own_Nexus");
			}
			return CLocalisationManager.GetText((!isPlayerNexus) ? "MP_Tooltip_Start_DNA_Nexus" : "MP_Tooltip_Start_DNA_Nexus");
		}
	}
}
