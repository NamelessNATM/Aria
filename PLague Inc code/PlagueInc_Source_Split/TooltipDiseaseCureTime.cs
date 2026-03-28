// Extracted from Monolith
public class TooltipDiseaseCureTime : TooltipBase
{
	public bool localPlayer;

	public override string Text
	{
		get
		{
			Disease disease;
			if (CGameManager.IsMultiplayerGame && !CGameManager.IsAIGame)
			{
				INetwork network = CNetworkManager.network;
				disease = ((!localPlayer) ? network.OpponentPlayerInfo.disease : network.LocalPlayerInfo.disease);
			}
			else
			{
				disease = World.instance.diseases.Find((Disease _d) => _d.id == ((!localPlayer) ? 1 : 0));
			}
			if (disease != null)
			{
				if (disease.cureFlag)
				{
					return CLocalisationManager.GetText("IG_MouseOver_Help_Time_To_Cure_Completed");
				}
				if (disease.CureDaysRemaining <= 0)
				{
					return CLocalisationManager.GetText("IG_MouseOver_Help_Time_To_Cure_Not_Started");
				}
				return CLocalisationManager.GetText("IG_MouseOver_Help_Time_To_Cure").Replace("%s", disease.CureDaysRemaining.ToString());
			}
			return string.Empty;
		}
	}
}
