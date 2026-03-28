// Extracted from Monolith
public class MerchandiseScreen : IGameSubScreen
{
	[Header("Buttons")]
	public UIButton back;

	public UIButton merchandise;

	public UIButton soundtrack;

	public UIButton boardgame;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(back.onClick, OnBackClicked);
		EventDelegate.Add(merchandise.onClick, OnMerchandiseClicked);
		EventDelegate.Add(soundtrack.onClick, OnSoundtrackClicked);
		EventDelegate.Add(boardgame.onClick, OnBoardGameClicked);
		CActionManager.instance.AddListener("INPUT_EXIT", ActionBackClicked, base.gameObject, 9);
	}

	private void ActionBackClicked(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START)
		{
			OnBackClicked();
		}
	}

	private void OnBackClicked()
	{
		CUIManager.instance.GoBack();
	}

	private void OnMerchandiseClicked()
	{
		Analytics.Event("Visit Merchandise");
		Application.OpenURL("http://l.ndemiccreations.com/merchandise");
	}

	private void OnSoundtrackClicked()
	{
		AppId_t nAppID = default(AppId_t);
		nAppID.m_AppId = 315960u;
		SteamFriends.ActivateGameOverlayToStore(nAppID, EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
	}

	private void OnBoardGameClicked()
	{
		NdemicAnalytics.OpenURL("www.plagueinc.com/gettheboardgame");
	}
}
[RequireComponent(typeof(UIEventListener))]
