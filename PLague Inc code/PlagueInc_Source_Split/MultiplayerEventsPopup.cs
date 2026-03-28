// Extracted from Monolith
public class MultiplayerEventsPopup : IGameSubScreen
{
	[Header("child UI table")]
	public UIGrid grid;

	public UILabel eventTitle;

	[Header("child UI popup")]
	public GameObject popup;

	public UILabel popupTitle;

	public UILabel popupDate;

	public UILabel popupHelp;

	public UIButton popupClose;

	[Header("child UI popup warning")]
	public GameObject popupWarning;

	public UILabel popupWarningTitle;

	public UILabel popupWarningDate;

	public UILabel popupWarningHelp;

	public UIButton popupWarningClose;

	[Header("Tweakables")]
	public float flashLatestItemForSecs;

	public static MultiplayerEventsPopup instance;

	private Vector3 tableStartPos;

	private Queue<MPPopupMessage> messageBuffer;

	private List<MPEventObject> eventObjectPool;

	private MPEventObject selectedEvent;

	private bool showingText = true;

	private Vector3 translation;

	private float durationSecs;

	private float timer;

	private void Awake()
	{
		instance = this;
	}

	public override void Initialise()
	{
		messageBuffer = new Queue<MPPopupMessage>();
		InitEventItems();
		ClosePopup();
		InitHandlers();
		CActionManager.instance.AddListener("SC_INPUT_EVENTS_UP", ScrollEventsUp, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_EVENTS_DOWN", ScrollEventsDown, base.gameObject);
	}

	public override void Setup()
	{
		for (int i = 0; i < eventObjectPool.Count; i++)
		{
			eventObjectPool[i].root.SetActive(value: false);
		}
		grid.repositionNow = true;
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			if (!popup.activeSelf && !popupWarning.activeSelf)
			{
				TryEnqueueItem();
				SetMessageText(showing: true);
				StartCoroutine(CoFlashHighlights());
			}
		}
		else
		{
			StopCoroutine(CoFlashHighlights());
		}
	}

	public void OnGameStarted()
	{
		ClosePopup();
	}

	public void SendPopupMessage(PopupMessage message)
	{
		messageBuffer.Enqueue(new MPPopupMessage(message));
		if (message.popupType == PopupMessage.PopupType.Warning)
		{
			CSoundManager.instance.PlaySFX("newsping");
		}
	}

	public void SendPopupMessage(string icon, string title, string date, string body, PopupMessage.PopupType popupType = PopupMessage.PopupType.Default)
	{
		messageBuffer.Enqueue(new MPPopupMessage(icon, title, date, body, popupType));
		if (popupType == PopupMessage.PopupType.Warning)
		{
			CSoundManager.instance.PlaySFX("newsping");
		}
	}

	private IEnumerator CoFlashHighlights()
	{
		while (true)
		{
			for (int i = 0; i < eventObjectPool.Count && eventObjectPool[i].data != null; i++)
			{
				if (eventObjectPool[i].data.popupType == PopupMessage.PopupType.Warning)
				{
					eventObjectPool[i].FlashHighlight();
				}
			}
			yield return new WaitForSeconds(4.1f);
		}
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= Time.deltaTime / durationSecs;
			if (timer <= 0f)
			{
				grid.transform.localPosition = tableStartPos;
			}
			else
			{
				grid.transform.localPosition = tableStartPos + translation * timer;
			}
		}
		else
		{
			TryEnqueueItem();
		}
	}

	private void TryEnqueueItem()
	{
		if (messageBuffer != null && messageBuffer.Count > 0)
		{
			for (int num = eventObjectPool.Count - 1; num > 0; num--)
			{
				MPEventObject mPEventObject = eventObjectPool[num - 1];
				MPEventObject mPEventObject2 = eventObjectPool[num];
				mPEventObject2.SetMessage(mPEventObject.data, mPEventObject.read, showingText);
			}
			eventObjectPool[0].SetMessage(messageBuffer.Dequeue(), hasRead: false, showingText);
			float cellWidth = grid.cellWidth;
			translation = Vector3.up * cellWidth;
			durationSecs = 1f;
			timer = 1f;
			grid.transform.localPosition = tableStartPos + translation;
		}
	}

	private void InitEventItems()
	{
		grid.hideInactive = false;
		tableStartPos = grid.transform.localPosition;
		eventObjectPool = new List<MPEventObject>(grid.transform.childCount);
		for (int i = 0; i < grid.transform.childCount; i++)
		{
			MPEventObject component = grid.transform.GetChild(i).GetComponent<MPEventObject>();
			if (component != null)
			{
				eventObjectPool.Add(component);
				component.SetMessage(null);
			}
		}
		grid.repositionNow = true;
	}

	public void ClosePopup()
	{
		SetMessageText(showing: true);
		popup.SetActive(value: false);
		popupWarning.SetActive(value: false);
		selectedEvent = null;
	}

	private void InitHandlers()
	{
		EventDelegate.Add(popupClose.onClick, ClosePopup);
		EventDelegate.Add(popupWarningClose.onClick, ClosePopup);
		for (int i = 0; i < eventObjectPool.Count; i++)
		{
			MPEventObject ei = eventObjectPool[i];
			EventDelegate.Add(ei.button.onClick, delegate
			{
				UpdatePopupContent(ei);
			});
		}
	}

	private void ScrollEventsUp(CActionManager.ActionType actionType)
	{
		if (actionType != 0 || (CUIManager.instance.GetOpenOverlay(out var overlay) && overlay.GetType() == typeof(MultiplayerResultOverlay)))
		{
			return;
		}
		if (selectedEvent == null)
		{
			for (int num = 4; num >= 0; num--)
			{
				MPEventObject mPEventObject = eventObjectPool[num];
				if (mPEventObject.data != null)
				{
					UpdatePopupContent(mPEventObject);
					break;
				}
			}
			return;
		}
		for (int num2 = 4; num2 >= 0; num2--)
		{
			if (eventObjectPool[num2] == selectedEvent)
			{
				int num3 = num2 - 1;
				if (num3 >= 0)
				{
					UpdatePopupContent(eventObjectPool[num3]);
				}
				else
				{
					ClosePopup();
				}
				break;
			}
		}
	}

	private void ScrollEventsDown(CActionManager.ActionType actionType)
	{
		if (actionType != 0 || (CUIManager.instance.GetOpenOverlay(out var overlay) && overlay.GetType() == typeof(MultiplayerResultOverlay)))
		{
			return;
		}
		if (selectedEvent == null)
		{
			MPEventObject mPEventObject = eventObjectPool[0];
			if (mPEventObject.data != null)
			{
				UpdatePopupContent(mPEventObject);
			}
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (eventObjectPool[i] == selectedEvent)
			{
				int num = i + 1;
				MPEventObject mPEventObject = eventObjectPool[num];
				if (num < 5 && mPEventObject.data != null)
				{
					UpdatePopupContent(mPEventObject);
				}
				else
				{
					ClosePopup();
				}
				break;
			}
		}
	}

	private void UpdatePopupContent(MPEventObject obj)
	{
		if (obj == selectedEvent)
		{
			ClosePopup();
			return;
		}
		selectedEvent = obj;
		selectedEvent.read = true;
		MPPopupMessage data = obj.data;
		switch (data.popupType)
		{
		case PopupMessage.PopupType.Default:
			popupTitle.text = data.title;
			popupDate.text = data.date;
			popupHelp.text = data.body;
			SetMessageText(showing: false);
			popup.SetActive(value: true);
			popupWarning.SetActive(value: false);
			break;
		case PopupMessage.PopupType.Warning:
			popupWarningTitle.text = data.title;
			popupWarningDate.text = data.date;
			popupWarningHelp.text = data.body;
			SetMessageText(showing: false);
			popup.SetActive(value: false);
			popupWarning.SetActive(value: true);
			break;
		}
	}

	public void SetMessageText(bool showing)
	{
		showingText = showing;
		if (eventObjectPool != null)
		{
			for (int i = 0; i < eventObjectPool.Count; i++)
			{
				eventObjectPool[i].SetDisplayText(showing);
			}
		}
	}

	public void ClearEvents()
	{
		if (eventObjectPool != null)
		{
			for (int i = 0; i < eventObjectPool.Count; i++)
			{
				eventObjectPool[i].SetMessage(null);
			}
			messageBuffer.Clear();
		}
	}
}
[ExecuteInEditMode]
