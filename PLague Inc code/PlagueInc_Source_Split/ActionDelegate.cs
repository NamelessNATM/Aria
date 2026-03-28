// Extracted from Monolith
	private class ActionDelegate
	{
		public Action<ActionType> callback;

		public GameObject gameObject;

		public int priority;

		public ActionDelegate(Action<ActionType> c, GameObject g, int p)
		{
			callback = c;
			gameObject = g;
			priority = p;
		}
	}

	public const float DOUBLE_CLICK_THRESHOLD = 0.3f;

	public static CActionManager instance;

	private Dictionary<string, KeyCode> mActionMap1;

	private Dictionary<string, KeyCode> mActionMap2;

	private Dictionary<string, ESteamControllerDigitalAction> mActionMap3;

	private Dictionary<string, ESteamControllerDigitalAction> mActionMap4;

	private Dictionary<string, ESteamControllerDigitalAction> mActionMap5;

	private Dictionary<string, ESteamControllerDigitalAction> mActionMap6;

	public List<string> mActionLoc = new List<string>();

	public List<string> mAction = new List<string>();

	public List<Context> mActionContext = new List<Context>();

	public List<KeyCode> mActions1 = new List<KeyCode>();

	public List<KeyCode> mActions2 = new List<KeyCode>();

	public List<ESteamControllerDigitalAction> mActions3 = new List<ESteamControllerDigitalAction>();

	public List<ESteamControllerDigitalAction> mActions4 = new List<ESteamControllerDigitalAction>();

	public List<ESteamControllerDigitalAction> mActions5 = new List<ESteamControllerDigitalAction>();

	public List<ESteamControllerDigitalAction> mActions6 = new List<ESteamControllerDigitalAction>();

	public static Dictionary<KeyCode, string> KeyCodeNames = new Dictionary<KeyCode, string>
	{
		{
			KeyCode.Alpha1,
			"1"
		},
		{
			KeyCode.Alpha2,
			"2"
		},
		{
			KeyCode.Alpha3,
			"3"
		},
		{
			KeyCode.Alpha4,
			"4"
		},
		{
			KeyCode.Escape,
			"Esc"
		},
		{
			KeyCode.LeftArrow,
			"Left"
		},
		{
			KeyCode.RightArrow,
			"Right"
		}
	};

	private Dictionary<string, List<ActionDelegate>> delegates = new Dictionary<string, List<ActionDelegate>>();

	private float rightClickTime;

	private float leftClickTime;

	private void Awake()
	{
		instance = this;
		mActionMap1 = new Dictionary<string, KeyCode>();
		mActionMap2 = new Dictionary<string, KeyCode>();
		mActionMap3 = new Dictionary<string, ESteamControllerDigitalAction>();
		mActionMap4 = new Dictionary<string, ESteamControllerDigitalAction>();
		mActionMap5 = new Dictionary<string, ESteamControllerDigitalAction>();
		mActionMap6 = new Dictionary<string, ESteamControllerDigitalAction>();
		ActionCreate("INPUT_ACCEPT", KeyCode.None, KeyCode.None, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none);
		ActionCreate("INPUT_GOBACK", KeyCode.None, KeyCode.None, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none);
		for (int i = 0; i < mAction.Count; i++)
		{
			ActionCreate(mAction[i], mActions1[i], mActions2[i], mActions3[i], mActions4[i], mActions5[i], mActions6[i]);
		}
	}

	public static string FriendlyName(KeyCode key)
	{
		if (KeyCodeNames.ContainsKey(key))
		{
			return KeyCodeNames[key];
		}
		return key.ToString();
	}

	public void AddListener(string actionName, Action<ActionType> func, GameObject ob, int priority = 0)
	{
		if (!delegates.ContainsKey(actionName))
		{
			delegates[actionName] = new List<ActionDelegate>();
		}
		for (int i = 0; i < delegates[actionName].Count; i++)
		{
			ActionDelegate actionDelegate = delegates[actionName][i];
			if (actionDelegate.callback == func && ob == actionDelegate.gameObject)
			{
				return;
			}
		}
		delegates[actionName].Add(new ActionDelegate(func, ob, priority));
		delegates[actionName].Sort((ActionDelegate a, ActionDelegate b) => b.priority.CompareTo(a.priority));
	}

	public void RemoveListener(string actionName, Action<ActionType> func, GameObject ob)
	{
		if (!delegates.ContainsKey(actionName))
		{
			return;
		}
		for (int i = 0; i < delegates[actionName].Count; i++)
		{
			ActionDelegate actionDelegate = delegates[actionName][i];
			if (actionDelegate.callback == func && ob == actionDelegate.gameObject)
			{
				delegates[actionName].Remove(actionDelegate);
				break;
			}
		}
	}

	public void ClearDoubleClick()
	{
		leftClickTime = -1f;
		rightClickTime = -1f;
	}

	public void Update()
	{
		if (delegates.ContainsKey("INPUT_GOBACK"))
		{
			bool actionUp = CSteamControllerManager.instance.GetActionUp(ESteamControllerDigitalAction.main_back_deselect);
			if (Input.GetMouseButtonUp(1) || actionUp)
			{
				if (Time.time - rightClickTime < 0.3f || actionUp)
				{
					List<ActionDelegate> list = delegates["INPUT_GOBACK"];
					for (int i = 0; i < list.Count; i++)
					{
						ActionDelegate actionDelegate = list[i];
						if (actionDelegate.gameObject.activeInHierarchy)
						{
							actionDelegate.callback(ActionType.START);
							break;
						}
					}
				}
				else
				{
					rightClickTime = Time.time;
				}
			}
		}
		if (delegates.ContainsKey("INPUT_ACCEPT") && (Input.GetMouseButtonUp(0) || CSteamControllerManager.instance.GetActionUp(CSteamControllerManager.instance.currentSelectAction)) && !UICamera.hoveredObject)
		{
			if (Time.time - leftClickTime < 0.3f)
			{
				leftClickTime = -1f;
				List<ActionDelegate> list2 = delegates["INPUT_ACCEPT"];
				for (int j = 0; j < list2.Count; j++)
				{
					ActionDelegate actionDelegate2 = list2[j];
					if (actionDelegate2.gameObject.activeInHierarchy)
					{
						actionDelegate2.callback(ActionType.START);
						break;
					}
				}
			}
			else
			{
				leftClickTime = Time.time;
			}
		}
		foreach (KeyValuePair<string, List<ActionDelegate>> @delegate in delegates)
		{
			if (ActionStart(@delegate.Key))
			{
				for (int k = 0; k < @delegate.Value.Count; k++)
				{
					ActionDelegate actionDelegate3 = @delegate.Value[k];
					if (actionDelegate3.gameObject.activeInHierarchy)
					{
						actionDelegate3.callback(ActionType.START);
						break;
					}
				}
			}
			if (ActionContinue(@delegate.Key))
			{
				for (int l = 0; l < @delegate.Value.Count; l++)
				{
					ActionDelegate actionDelegate4 = @delegate.Value[l];
					if (actionDelegate4.gameObject.activeInHierarchy)
					{
						actionDelegate4.callback(ActionType.CONTINUE);
						break;
					}
				}
			}
			if (!ActionStop(@delegate.Key))
			{
				continue;
			}
			for (int m = 0; m < @delegate.Value.Count; m++)
			{
				ActionDelegate actionDelegate5 = @delegate.Value[m];
				if (actionDelegate5.gameObject.activeInHierarchy)
				{
					actionDelegate5.callback(ActionType.STOP);
					break;
				}
			}
		}
	}

	public void ActionCreate(string actionName, KeyCode key1, KeyCode key2, ESteamControllerDigitalAction key3, ESteamControllerDigitalAction key4, ESteamControllerDigitalAction key5, ESteamControllerDigitalAction key6)
	{
		string @string = PlayerPrefs.GetString(actionName + "_0");
		string string2 = PlayerPrefs.GetString(actionName + "_1");
		if (!string.IsNullOrEmpty(@string))
		{
			key1 = (KeyCode)(int)Enum.Parse(typeof(KeyCode), @string);
		}
		if (!string.IsNullOrEmpty(string2))
		{
			key2 = (KeyCode)(int)Enum.Parse(typeof(KeyCode), string2);
		}
		mActionMap1.Add(actionName, key1);
		mActionMap2.Add(actionName, key2);
		mActionMap3.Add(actionName, key3);
		mActionMap4.Add(actionName, key4);
		mActionMap5.Add(actionName, key5);
		mActionMap6.Add(actionName, key6);
		PlayerPrefs.SetString(actionName + "_0", key1.ToString());
		PlayerPrefs.SetString(actionName + "_1", key2.ToString());
	}

	public void ActionReplace(string actionName, KeyCode key, bool isPrimary)
	{
		if (isPrimary)
		{
			mActionMap1[actionName] = key;
		}
		else
		{
			mActionMap2[actionName] = key;
		}
		PlayerPrefs.SetString(actionName + "_" + ((!isPrimary) ? "1" : "0"), key.ToString());
	}

	public void ActionReplace(string actionName, ESteamControllerDigitalAction key, bool isPrimary)
	{
		if (isPrimary)
		{
			mActionMap3[actionName] = key;
		}
		else
		{
			mActionMap4[actionName] = key;
		}
		PlayerPrefs.SetString(actionName + "_" + ((!isPrimary) ? "3" : "2"), key.ToString());
	}

	public void ResetToDefaultActions()
	{
		DeletePlayerPrefs();
		mActionMap1.Clear();
		mActionMap2.Clear();
		mActionMap3.Clear();
		mActionMap4.Clear();
		mActionMap5.Clear();
		mActionMap6.Clear();
		ActionCreate("INPUT_ACCEPT", KeyCode.None, KeyCode.None, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none);
		ActionCreate("INPUT_GOBACK", KeyCode.None, KeyCode.None, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none, ESteamControllerDigitalAction.none);
		for (int i = 0; i < mAction.Count; i++)
		{
			ActionCreate(mAction[i], mActions1[i], mActions2[i], mActions3[i], mActions4[i], mActions5[i], mActions6[i]);
		}
	}

	public void DeletePlayerPrefs()
	{
		foreach (string item in mAction)
		{
			PlayerPrefs.DeleteKey(item + "_0");
			PlayerPrefs.DeleteKey(item + "_1");
			PlayerPrefs.DeleteKey(item + "_2");
			PlayerPrefs.DeleteKey(item + "_3");
			PlayerPrefs.DeleteKey(item + "_4");
			PlayerPrefs.DeleteKey(item + "_5");
		}
		PlayerPrefs.Save();
	}

	public bool ActionStart(string actionName)
	{
		if (!base.enabled)
		{
			return false;
		}
		return Input.GetKeyDown(mActionMap1[actionName]) || Input.GetKeyDown(mActionMap2[actionName]) || CSteamControllerManager.instance.GetActionDown(mActionMap3[actionName]) || CSteamControllerManager.instance.GetActionDown(mActionMap4[actionName]) || CSteamControllerManager.instance.GetActionDown(mActionMap5[actionName]) || CSteamControllerManager.instance.GetActionDown(mActionMap6[actionName]);
	}

	public bool ActionContinue(string actionName)
	{
		if (!base.enabled)
		{
			return false;
		}
		return Input.GetKey(mActionMap1[actionName]) || Input.GetKey(mActionMap2[actionName]) || CSteamControllerManager.instance.GetAction(mActionMap3[actionName]) || CSteamControllerManager.instance.GetAction(mActionMap4[actionName]) || CSteamControllerManager.instance.GetAction(mActionMap5[actionName]) || CSteamControllerManager.instance.GetAction(mActionMap6[actionName]);
	}

	public bool ActionStop(string actionName)
	{
		if (!base.enabled)
		{
			return false;
		}
		return Input.GetKeyUp(mActionMap1[actionName]) || Input.GetKeyUp(mActionMap2[actionName]) || CSteamControllerManager.instance.GetActionUp(mActionMap3[actionName]) || CSteamControllerManager.instance.GetActionUp(mActionMap4[actionName]) || CSteamControllerManager.instance.GetActionUp(mActionMap5[actionName]) || CSteamControllerManager.instance.GetActionUp(mActionMap6[actionName]);
	}

	public KeyCode ActionGetKey(string actionName, bool secondary = false)
	{
		if (mActionMap1.ContainsKey(actionName) && !secondary)
		{
			return mActionMap1[actionName];
		}
		if (mActionMap2.ContainsKey(actionName))
		{
			return mActionMap2[actionName];
		}
		return KeyCode.None;
	}

	public ESteamControllerDigitalAction ActionGetController(string actionName, bool secondary = false)
	{
		if (mActionMap3.ContainsKey(actionName) && !secondary)
		{
			return mActionMap3[actionName];
		}
		if (mActionMap4.ContainsKey(actionName))
		{
			return mActionMap4[actionName];
		}
		if (mActionMap5.ContainsKey(actionName))
		{
			return mActionMap5[actionName];
		}
		if (mActionMap6.ContainsKey(actionName))
		{
			return mActionMap6[actionName];
		}
		return ESteamControllerDigitalAction.none;
	}

	public List<KeyCode> ActionMap1KeyCodes()
	{
		List<KeyCode> list = new List<KeyCode>();
		foreach (string item in mAction)
		{
			list.Add(mActionMap1[item]);
		}
		return list;
	}

	public List<KeyCode> ActionMap2KeyCodes()
	{
		List<KeyCode> list = new List<KeyCode>();
		foreach (string item in mAction)
		{
			list.Add(mActionMap2[item]);
		}
		return list;
	}

	public List<ESteamControllerDigitalAction> ActionMap3KeyCodes()
	{
		List<ESteamControllerDigitalAction> list = new List<ESteamControllerDigitalAction>();
		foreach (string item in mAction)
		{
			list.Add(mActionMap3[item]);
		}
		return list;
	}

	public List<ESteamControllerDigitalAction> ActionMap4KeyCodes()
	{
		List<ESteamControllerDigitalAction> list = new List<ESteamControllerDigitalAction>();
		foreach (string item in mAction)
		{
			list.Add(mActionMap4[item]);
		}
		return list;
	}

	public List<ESteamControllerDigitalAction> ActionMap5KeyCodes()
	{
		List<ESteamControllerDigitalAction> list = new List<ESteamControllerDigitalAction>();
		foreach (string item in mAction)
		{
			list.Add(mActionMap5[item]);
		}
		return list;
	}

	public List<ESteamControllerDigitalAction> ActionMap6KeyCodes()
	{
		List<ESteamControllerDigitalAction> list = new List<ESteamControllerDigitalAction>();
		foreach (string item in mAction)
		{
			list.Add(mActionMap6[item]);
		}
		return list;
	}
}
