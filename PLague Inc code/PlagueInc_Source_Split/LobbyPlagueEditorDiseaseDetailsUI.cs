// Extracted from Monolith
public class LobbyPlagueEditorDiseaseDetailsUI : MonoBehaviour
{
	public Action<Disease.EDiseaseType> onDiseaseConfirmed;

	public UISprite iconSpr;

	public UILabel titleLbl;

	public UILabel descriptionLbl;

	public UIButton confirmBtn;

	public UILabel confirmBtnLbl;

	public UILabel unlockLbl;

	private Disease.EDiseaseType diseaseType;

	private LobbyPlagueEditorDiseaseItem.EState state;

	public void Init()
	{
		EventDelegate.Set(confirmBtn.onClick, delegate
		{
			DoConfirm();
		});
	}

	private void DoConfirm()
	{
		if (onDiseaseConfirmed != null)
		{
			onDiseaseConfirmed(diseaseType);
		}
	}

	public void ForceConfirm()
	{
		if (state == LobbyPlagueEditorDiseaseItem.EState.AVAILABLE)
		{
			DoConfirm();
		}
	}

	public void UpdateContent(Disease.EDiseaseType diseaseType, LobbyPlagueEditorDiseaseItem.EState state)
	{
		this.diseaseType = diseaseType;
		this.state = state;
		iconSpr.spriteName = CGameManager.GetDiseaseSprite(diseaseType);
		titleLbl.text = CGameManager.GetDiseaseNameLoc(diseaseType);
		descriptionLbl.text = CGameManager.GetDiseaseDescriptionMPLoc(diseaseType);
		switch (state)
		{
		case LobbyPlagueEditorDiseaseItem.EState.AVAILABLE:
			confirmBtn.isEnabled = true;
			confirmBtnLbl.text = CLocalisationManager.GetText("FE_Options_Controls_Select");
			break;
		case LobbyPlagueEditorDiseaseItem.EState.DISABLED:
			confirmBtn.isEnabled = false;
			confirmBtnLbl.text = CLocalisationManager.GetText("MP_Gene_Locked");
			break;
		case LobbyPlagueEditorDiseaseItem.EState.INSERTED:
			confirmBtn.isEnabled = false;
			confirmBtnLbl.text = CLocalisationManager.GetText("MP_Selected ");
			break;
		}
		string text = CLocalisationManager.GetText("MP_Unlock_Disease_Guide_Message_Text");
		unlockLbl.text = text.Replace("%gamemode", CLocalisationManager.GetText(CGameManager.GetGameModeName(MultiplayerLobbyScreen.instance.gameType)));
		unlockLbl.gameObject.SetActive(state == LobbyPlagueEditorDiseaseItem.EState.DISABLED);
	}
}
