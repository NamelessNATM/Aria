// Extracted from Monolith
public class LobbyPlagueEditorGeneDetailsUI : MonoBehaviour
{
	public Action<int, Gene> onGeneConfirmed;

	public UISprite bgSpr;

	public UISprite iconSpr;

	public UILabel titleLbl;

	public UILabel descriptionLbl;

	public UIButton confirmBtn;

	public UILabel confirmBtnLbl;

	public UILabel unlockLbl;

	private LobbyPlagueEditorGeneItem.EState state;

	private int slotId;

	private Gene gene;

	public void Init()
	{
		EventDelegate.Set(confirmBtn.onClick, delegate
		{
			DoConfirm();
		});
	}

	private void DoConfirm()
	{
		if (onGeneConfirmed != null)
		{
			onGeneConfirmed(slotId, gene);
		}
	}

	public void ForceConfirm()
	{
		if (state == LobbyPlagueEditorGeneItem.EState.AVAILABLE)
		{
			DoConfirm();
		}
	}

	public void UpdateContent(int slotId, Gene gene, LobbyPlagueEditorGeneItem.EState state)
	{
		this.slotId = slotId;
		this.gene = gene;
		this.state = state;
		titleLbl.text = CLocalisationManager.GetText(gene.geneName);
		descriptionLbl.text = CLocalisationManager.GetText(gene.geneDescription);
		bgSpr.spriteName = CGameManager.GetGeneBackgroundSprite(gene.id, state == LobbyPlagueEditorGeneItem.EState.DISABLED);
		confirmBtn.gameObject.SetActive(value: true);
		string text = CLocalisationManager.GetText("MP_Unlock_Gene_Guide_Message_Text");
		unlockLbl.text = text.Replace("%gamemode", CLocalisationManager.GetText(CGameManager.GetGameModeName(MultiplayerLobbyScreen.instance.gameType)));
		unlockLbl.gameObject.SetActive(state == LobbyPlagueEditorGeneItem.EState.DISABLED);
		switch (state)
		{
		case LobbyPlagueEditorGeneItem.EState.AVAILABLE:
			confirmBtn.isEnabled = true;
			confirmBtnLbl.text = CLocalisationManager.GetText("MP_Insert_Gene");
			break;
		case LobbyPlagueEditorGeneItem.EState.DISABLED:
			confirmBtn.isEnabled = false;
			confirmBtnLbl.text = CLocalisationManager.GetText("MP_Gene_Locked");
			break;
		case LobbyPlagueEditorGeneItem.EState.USED:
			confirmBtn.isEnabled = false;
			confirmBtnLbl.text = CLocalisationManager.GetText("MP_Gene_Used");
			break;
		case LobbyPlagueEditorGeneItem.EState.INSERTED:
			confirmBtn.isEnabled = false;
			confirmBtnLbl.text = CLocalisationManager.GetText("MP_Gene_Inserted");
			break;
		}
		if (gene.id == "_empty")
		{
			iconSpr.gameObject.SetActive(value: false);
			return;
		}
		if (state == LobbyPlagueEditorGeneItem.EState.DISABLED)
		{
			iconSpr.spriteName = gene.geneGraphic.Replace("'", string.Empty);
		}
		else
		{
			iconSpr.spriteName = gene.geneGraphic.Replace("'", string.Empty) + "_0";
		}
		iconSpr.gameObject.SetActive(value: true);
	}
}
