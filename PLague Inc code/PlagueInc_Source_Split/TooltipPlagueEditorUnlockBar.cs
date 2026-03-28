// Extracted from Monolith
public class TooltipPlagueEditorUnlockBar : TooltipBase
{
	public LobbyPlagueEditorUI plagueEditorUI;

	public override string Text
	{
		get
		{
			string empty = string.Empty;
			empty = ((plagueEditorUI.state != LobbyPlagueEditorUI.EState.DISEASE) ? CLocalisationManager.GetText("MP_Unlock_Gene_Guide_Message_Text") : CLocalisationManager.GetText("MP_Unlock_Disease_Guide_Message_Text"));
			return empty.Replace("%gamemode", CLocalisationManager.GetText(CGameManager.GetGameModeName(MultiplayerLobbyScreen.instance.gameType)));
		}
	}
}
