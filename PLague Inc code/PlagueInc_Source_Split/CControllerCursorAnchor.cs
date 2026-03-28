// Extracted from Monolith
public class CControllerCursorAnchor : MonoBehaviour
{
	[Tooltip("For determining visibility within a dynamic panel")]
	public UIPanel panel;

	public BonusObject bonusObject;

	public CGameOverlay overlay;

	public bool treatAsOverlay;

	public UIDropdownPopupList dropdownList;

	public UIScrollBar scrollBar;

	[Tooltip("Tick if this is on an in-game popup message (i.e. 'select your starting country' popup)")]
	public bool isPopupMessage;

	public int priority;

	[Header("Navigation Override (Optional)")]
	[Tooltip("Navigating up will jump to this anchor")]
	public CControllerCursorAnchor up;

	public CControllerCursorAnchor up2;

	[Tooltip("Navigating down will jump to this anchor")]
	public CControllerCursorAnchor down;

	public CControllerCursorAnchor down2;

	[Tooltip("Navigating left will jump to this anchor")]
	public CControllerCursorAnchor left;

	public CControllerCursorAnchor left2;

	[Tooltip("Navigating right will jump to this anchor")]
	public CControllerCursorAnchor right;

	public CControllerCursorAnchor right2;

	public bool isValid
	{
		get
		{
			if (scrollBar != null && Mathf.Approximately(scrollBar.alpha, 0f))
			{
				return false;
			}
			CSteamControllerManager instance = CSteamControllerManager.instance;
			if (((instance.openOverlay != null && instance.openOverlay.GetType() != typeof(TutorialPopupOverlay)) || ((MultiplayerLobbyScreen)CUIManager.instance.GetScreen("MainMenuScreen").GetSubScreen("MultiplayerLobby")).plagueEditorUI.gameObject.activeInHierarchy || CUIManager.instance.GetScreen("MainMenuScreen").GetSubScreen("Menu_Sub_Merchandise").gameObject.activeInHierarchy) && !isPopupMessage && !treatAsOverlay && (overlay == null || overlay != instance.openOverlay))
			{
				return false;
			}
			if (instance.openDropdown != null && (dropdownList == null || dropdownList != instance.openDropdown))
			{
				return false;
			}
			if (bonusObject != null)
			{
				return CInterfaceManager.instance.CanClickBubble() && !bonusObject.mbUnclickable && !bonusObject.mbBlocked && !bonusObject.mbClicked && !bonusObject.mbDead && bonusObject.isVisible;
			}
			if (panel != null)
			{
				return panel.widgetsAreStatic || panel.IsVisible(base.transform.position, ignoreClipping: true);
			}
			return true;
		}
	}

	public bool isStandard => !isPopupMessage && bonusObject == null;

	private void Awake()
	{
		StartCoroutine(RegisterAnchorCo());
	}

	private IEnumerator RegisterAnchorCo()
	{
		while (CSteamControllerManager.instance == null)
		{
			yield return null;
		}
		CSteamControllerManager.instance.cursorAnchors.Add(this);
	}

	private void Start()
	{
		CSteamControllerManager.instance.cursorAnchors.Add(this);
	}

	private void OnDestroy()
	{
		CSteamControllerManager.instance.cursorAnchors.Remove(this);
	}
}
