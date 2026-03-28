// Extracted from Monolith
public class CChatOverlay : MonoBehaviour
{
	private const float ENTRY_GAP = 3f;

	public ChatMessageItem chatItemPfb;

	public UIPanel logParentPanel;

	public Transform logContainer;

	public Animator anim;

	[Header("Variables")]
	public int maxChatEntries = 5;

	[Header("UI")]
	public UIToggledComponents comp;

	public UIToggle mainChatTgl;

	public UIButton mainChatBtn;

	public UIToggle muteChatTgl;

	public UIButton scrollUpBtn;

	public UIButton scrollDownBtn;

	public UIButton scrollToEndBtn;

	public UILabel chatSayLbl;

	public UIInput chatIpt;

	private bool isShowChatItemBG;

	private float timestampInit;

	private IGame game;

	private List<ChatMessageItem> chatMessageItems = new List<ChatMessageItem>();

	public bool isOpen { get; private set; }

	public int scrollIndex { get; private set; }

	private void Awake()
	{
		EventDelegate.Set(mainChatBtn.onClick, delegate
		{
			Toggle(isButtonToggle: true);
		});
		EventDelegate.Set(muteChatTgl.onChange, delegate
		{
			game.SetChatMute(muteChatTgl.value);
			mainChatTgl.enabled = !game.isChatMuted;
			if (game.isChatMuted)
			{
				Hide();
			}
		});
		EventDelegate.Set(chatIpt.onSubmit, delegate
		{
			SubmitEnter();
		});
		EventDelegate.Set(chatIpt.onEscape, delegate
		{
			Hide();
		});
		EventDelegate.Set(scrollDownBtn.onClick, delegate
		{
			ScrollDown();
		});
		EventDelegate.Set(scrollUpBtn.onClick, delegate
		{
			ScrollUp();
		});
		EventDelegate.Set(scrollToEndBtn.onClick, delegate
		{
			ScrollToEnd();
		});
		for (int i = 0; i < maxChatEntries; i++)
		{
			ChatMessageItem chatMessageItem = UnityEngine.Object.Instantiate(chatItemPfb);
			chatMessageItem.transform.parent = logContainer;
			chatMessageItem.gameObject.SetActive(value: false);
			chatMessageItems.Add(chatMessageItem);
		}
	}

	private void OnEnable()
	{
		if (game != null && Time.time - timestampInit > 0.5f)
		{
			Redraw();
		}
	}

	private void OnDestroy()
	{
		if (game != null)
		{
			IGame obj = game;
			obj.onChatAdded = (Action<ChatEntry>)Delegate.Remove(obj.onChatAdded, new Action<ChatEntry>(HandleOnChatAdded));
		}
	}

	public void Init(IGame game, bool isShowChatItemBG = false, bool isInitOpen = false, int initScrollIndex = 0, string initText = "")
	{
		UnityEngine.Debug.Log("ChatOverlay.Init");
		CActionManager.instance.enabled = true;
		this.isShowChatItemBG = isShowChatItemBG;
		timestampInit = Time.time;
		if (this.game != null)
		{
			game.onChatAdded = (Action<ChatEntry>)Delegate.Remove(game.onChatAdded, new Action<ChatEntry>(HandleOnChatAdded));
		}
		this.game = game;
		scrollIndex = initScrollIndex;
		chatIpt.value = initText;
		game.onChatAdded = (Action<ChatEntry>)Delegate.Combine(game.onChatAdded, new Action<ChatEntry>(HandleOnChatAdded));
		Main.instance.StartCoroutine(DelayedRedrawCo());
	}

	private IEnumerator DelayedRedrawCo()
	{
		yield return null;
		Redraw();
	}

	private void HandleOnChatAdded(ChatEntry chatEntry)
	{
		OnAddChatMessage(chatEntry);
	}

	public void Clear()
	{
		Redraw();
	}

	private void ScrollDown()
	{
		scrollIndex--;
		if (scrollIndex < 0)
		{
			scrollIndex = 0;
		}
		Redraw();
	}

	private void ScrollUp()
	{
		if (game.chatHistory.Count > maxChatEntries)
		{
			scrollIndex++;
			if (scrollIndex > game.chatHistory.Count - maxChatEntries)
			{
				scrollIndex = game.chatHistory.Count - maxChatEntries;
			}
		}
		Redraw();
	}

	private void ScrollToEnd()
	{
		scrollIndex = 0;
		Redraw();
	}

	public void OnAddChatMessage(ChatEntry chatEntry)
	{
		scrollIndex = 0;
		Redraw();
	}

	private void ClearEntries()
	{
		for (int i = 0; i < maxChatEntries; i++)
		{
			chatMessageItems[i].Clear();
			chatMessageItems[i].gameObject.SetActive(value: false);
		}
	}

	private void Redraw()
	{
		ClearEntries();
		int num = game.chatHistory.Count - scrollIndex - 1;
		int num2 = num - (maxChatEntries - 1);
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = 0;
		float num4 = 0f;
		for (int num5 = num; num5 >= num2; num5--)
		{
			if (num5 >= 0)
			{
				ChatMessageItem chatMessageItem = chatMessageItems[num3];
				chatMessageItem.gameObject.SetActive(value: true);
				chatMessageItem.Populate(game.chatHistory[num5], !isOpen, isShowChatItemBG);
				num4 += (float)chatMessageItem.chatMessageLbl.height;
				Vector3 localPosition = chatMessageItem.transform.localPosition;
				localPosition.y = num4;
				chatMessageItem.transform.localPosition = localPosition;
				num4 += 3f;
			}
			num3++;
		}
		num4 -= 3f;
		Vector3 localPosition2 = logContainer.transform.localPosition;
		localPosition2.y = 0f - logParentPanel.clipRange.w / 2f;
		logContainer.transform.localPosition = localPosition2;
	}

	public void SubmitEnter()
	{
		string text = chatIpt.value.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			SubmitChat(text);
		}
		else
		{
			Hide();
		}
	}

	public void Toggle(bool isButtonToggle = false)
	{
		if (isOpen)
		{
			Hide(isButtonToggle);
		}
		else if (game.isChatMuted)
		{
			anim.SetTrigger("Chat_Muted");
		}
		else
		{
			Open(isButtonToggle);
		}
	}

	public void Open(bool isManualClick = false)
	{
		if (!isOpen)
		{
			CActionManager.instance.StartCoroutine(OpenDelayedCo(isManualClick));
		}
	}

	private IEnumerator OpenDelayedCo(bool isManualClick = false)
	{
		yield return null;
		isOpen = true;
		anim.ResetTrigger("Minimize");
		anim.SetTrigger("Expand");
		if (!isManualClick)
		{
			mainChatTgl.value = true;
		}
		CActionManager.instance.enabled = false;
		Vector3 pos = chatIpt.label.transform.localPosition;
		pos.x = 16 + chatSayLbl.width;
		chatIpt.label.transform.localPosition = pos;
		chatIpt.label.width = 576 - chatSayLbl.width;
		Redraw();
	}

	public void Hide(bool isManualClick = false)
	{
		if (isOpen)
		{
			anim.ResetTrigger("Expand");
			anim.SetTrigger("Minimize");
			isOpen = false;
			if (!isManualClick)
			{
				mainChatTgl.value = false;
			}
			chatIpt.isSelected = false;
			Redraw();
			CActionManager.instance.StartCoroutine(HideDelayedCo());
		}
	}

	private IEnumerator HideDelayedCo()
	{
		yield return null;
		CActionManager.instance.enabled = true;
	}

	public void SubmitChat(string message)
	{
		IPlayerInfo playerInfo = CGameManager.localPlayerInfo ?? CNetworkManager.network.LocalPlayerInfo;
		if (playerInfo != null && game != null)
		{
			game.AddChatMessage(playerInfo, message);
			game.SendChat(message);
		}
		if (chatIpt != null)
		{
			chatIpt.value = string.Empty;
		}
		Hide();
	}

	private IEnumerator ResetDelayedCo()
	{
		yield return null;
		chatIpt.isSelected = true;
	}

	private void Update()
	{
		if (isOpen && !chatIpt.isSelected)
		{
			chatIpt.isSelected = true;
		}
	}
}
