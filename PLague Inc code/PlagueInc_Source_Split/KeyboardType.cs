// Extracted from Monolith
	public enum KeyboardType
	{
		Default,
		ASCIICapable,
		NumbersAndPunctuation,
		URL,
		NumberPad,
		PhonePad,
		NamePhonePad,
		EmailAddress
	}

	public delegate char OnValidate(string text, int charIndex, char addedChar);

	public static UIInput current;

	public static UIInput selection;

	public UILabel label;

	public UILabel titleLabel;

	public InputType inputType;

	public KeyboardType keyboardType;

	public Validation validation;

	public int characterLimit;

	public string savedAs;

	public bool blinkingCarat = true;

	public GameObject selectOnTab;

	public Color activeTextColor = Color.white;

	public List<EventDelegate> onSubmit = new List<EventDelegate>();

	public List<EventDelegate> onEscape = new List<EventDelegate>();

	public OnValidate onValidate;

	[SerializeField]
	[HideInInspector]
	protected string mValue;

	[HideInInspector]
	[SerializeField]
	protected string mTitleText;

	protected string mDefaultText = string.Empty;

	protected Color mDefaultColor = Color.white;

	protected float mPosition;

	protected bool mDoInit = true;

	protected UIWidget.Pivot mPivot;

	protected static int mDrawStart;

	protected static int mDrawEnd;

	protected static string mLastIME = string.Empty;

	protected static TextEditor mEditor;

	private string mText;

	private string mTextAppend;

	private string mCaratChar = "|";

	public string defaultText
	{
		get
		{
			return mDefaultText;
		}
		set
		{
			mDefaultText = value;
		}
	}

	[Obsolete("Use UIInput.value instead")]
	public string text
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public string value
	{
		get
		{
			if (mDoInit)
			{
				Init();
			}
			if (isSelected && mEditor != null)
			{
				return mEditor.content.text;
			}
			return mValue;
		}
		set
		{
			if (mDoInit)
			{
				Init();
			}
			if (isSelected && mEditor != null && mEditor.content.text != value)
			{
				mEditor.content.text = value;
				UpdateLabel();
			}
			else if (this.value != value)
			{
				mValue = value;
				if (isSelected && mEditor != null)
				{
					mEditor.content.text = value;
					mEditor.OnLostFocus();
					mEditor.OnFocus();
					mEditor.MoveTextEnd();
				}
				SaveToPlayerPrefs(mValue);
				UpdateLabel();
			}
		}
	}

	protected bool needsTextCursor => isSelected;

	[Obsolete("Use UIInput.isSelected instead")]
	public bool selected
	{
		get
		{
			return isSelected;
		}
		set
		{
			isSelected = value;
		}
	}

	public bool isSelected
	{
		get
		{
			return selection == this;
		}
		set
		{
			if (!value)
			{
				if (isSelected)
				{
					UICamera.selectedObject = null;
				}
			}
			else
			{
				UICamera.selectedObject = base.gameObject;
			}
		}
	}

	protected int cursorPosition => (!isSelected || mEditor == null) ? value.Length : mEditor.selectIndex;

	private void Start()
	{
		if (string.IsNullOrEmpty(mValue))
		{
			if (!string.IsNullOrEmpty(savedAs) && PlayerPrefs.HasKey(savedAs))
			{
				value = PlayerPrefs.GetString(savedAs);
			}
		}
		else
		{
			value = mValue;
		}
	}

	protected void Init()
	{
		if (mDoInit && label != null)
		{
			mDoInit = false;
			mDefaultText = label.text;
			mDefaultColor = label.color;
			label.supportEncoding = false;
			mPivot = label.pivot;
			mPosition = label.cachedTransform.localPosition.x;
			UpdateLabel();
		}
	}

	protected void SaveToPlayerPrefs(string val)
	{
		if (!string.IsNullOrEmpty(savedAs))
		{
			if (string.IsNullOrEmpty(val))
			{
				PlayerPrefs.DeleteKey(savedAs);
			}
			else
			{
				PlayerPrefs.SetString(savedAs, val);
			}
		}
	}

	protected virtual void OnSelect(bool isSelected)
	{
		if (isSelected)
		{
			OnSelectEvent();
			CSteamControllerManager instance = CSteamControllerManager.instance;
			if (instance.controllerActive)
			{
				IGameSubScreen activeSubScreen = CUIManager.instance.GetCurrentScreen().GetActiveSubScreen("Menu");
				if (activeSubScreen == null || activeSubScreen.GetType() != typeof(CMainOptionsSubScreen))
				{
					int num = ((characterLimit <= 0) ? 15000 : characterLimit);
					string textDescription = ((!(titleLabel == null) && !string.IsNullOrEmpty(titleLabel.text)) ? titleLabel.text : mTitleText);
					instance.OpenTextInput(num, SteamControllerTextInputSetText, textDescription, value);
				}
			}
		}
		else
		{
			OnDeselectEvent();
		}
	}

	private void SteamControllerTextInputSetText(string inputText)
	{
		if (!string.IsNullOrEmpty(inputText))
		{
			value = inputText;
		}
		OnDeselectEvent();
		UICamera.selectedObject = null;
	}

	protected void OnSelectEvent()
	{
		selection = this;
		if (mDoInit)
		{
			Init();
		}
		if (label != null && NGUITools.IsActive(this))
		{
			label.color = activeTextColor;
			if (value == defaultText)
			{
				value = string.Empty;
			}
			Input.imeCompositionMode = IMECompositionMode.On;
			Input.compositionCursorPos = ((!(UICamera.current != null) || !(UICamera.current.cachedCamera != null)) ? label.worldCorners[0] : UICamera.current.cachedCamera.WorldToScreenPoint(label.worldCorners[0]));
			mEditor = new TextEditor();
			mEditor.content = new GUIContent(mValue);
			mEditor.OnFocus();
			mEditor.MoveTextEnd();
			mDrawStart = 0;
			mDrawEnd = 0;
			UpdateLabel();
		}
	}

	protected void OnDeselectEvent()
	{
		if (mDoInit)
		{
			Init();
		}
		if (label != null && NGUITools.IsActive(this))
		{
			mValue = value;
			mEditor = null;
			if (string.IsNullOrEmpty(mValue))
			{
				value = mDefaultText;
				label.color = mDefaultColor;
			}
			else
			{
				SaveToPlayerPrefs(mValue);
				value = mValue;
			}
			Input.imeCompositionMode = IMECompositionMode.Off;
			RestoreLabelPivot();
		}
		selection = null;
		UpdateLabel();
	}

	private void Update()
	{
		if (!isSelected || !NGUITools.IsActive(this))
		{
			return;
		}
		if (mDoInit)
		{
			Init();
		}
		if (selectOnTab != null && Input.GetKeyDown(KeyCode.Tab))
		{
			UICamera.selectedObject = selectOnTab;
			return;
		}
		string inputString = Input.inputString;
		if (!string.IsNullOrEmpty(inputString))
		{
			Append(inputString);
		}
		if (mLastIME != Input.compositionString)
		{
			mLastIME = Input.compositionString;
			UpdateLabel();
		}
	}

	private void OnGUI()
	{
		if (isSelected && Event.current.rawType == EventType.KeyDown)
		{
			ProcessEvent(Event.current);
		}
	}

	private bool ProcessEvent(Event ev)
	{
		RuntimePlatform platform = Application.platform;
		bool flag = ((platform != 0 && platform != RuntimePlatform.OSXPlayer && platform != RuntimePlatform.OSXWebPlayer) ? (ev.modifiers == EventModifiers.Control) : (ev.modifiers == EventModifiers.Command));
		switch (ev.keyCode)
		{
		case KeyCode.Backspace:
			ev.Use();
			mEditor.Backspace();
			UpdateLabel();
			return true;
		case KeyCode.Delete:
			ev.Use();
			mEditor.Delete();
			UpdateLabel();
			return true;
		case KeyCode.LeftArrow:
			ev.Use();
			mEditor.MoveLeft();
			UpdateLabel();
			return true;
		case KeyCode.RightArrow:
			ev.Use();
			mEditor.MoveRight();
			UpdateLabel();
			return true;
		case KeyCode.UpArrow:
		case KeyCode.Home:
			ev.Use();
			mEditor.MoveTextStart();
			UpdateLabel();
			return true;
		case KeyCode.DownArrow:
		case KeyCode.End:
			ev.Use();
			mEditor.MoveTextEnd();
			UpdateLabel();
			return true;
		case KeyCode.C:
			if (flag)
			{
				ev.Use();
				NGUITools.clipboard = value;
			}
			return true;
		case KeyCode.V:
			if (flag)
			{
				ev.Use();
				Append(NGUITools.clipboard);
			}
			return true;
		case KeyCode.X:
			if (flag)
			{
				ev.Use();
				NGUITools.clipboard = value;
				value = string.Empty;
			}
			return true;
		case KeyCode.Escape:
			EventDelegate.Execute(onEscape);
			return false;
		case KeyCode.Return:
		case KeyCode.KeypadEnter:
			ev.Use();
			if (flag && label != null && label.overflowMethod != UILabel.Overflow.ClampContent)
			{
				char c = '\n';
				if (onValidate != null)
				{
					c = onValidate(mEditor.content.text, mEditor.selectIndex, c);
				}
				else if (validation != 0)
				{
					c = Validate(mEditor.content.text, mEditor.selectIndex, c);
				}
				if (c != 0)
				{
					mEditor.Insert(c);
					UpdateLabel();
				}
			}
			else
			{
				Submit();
				isSelected = false;
				UpdateLabel();
			}
			return true;
		default:
			return false;
		}
	}

	protected void Submit()
	{
		if (NGUITools.IsActive(this))
		{
			current = this;
			mValue = value;
			EventDelegate.Execute(onSubmit);
			SaveToPlayerPrefs(mValue);
			current = null;
		}
	}

	protected virtual void Append(string input)
	{
		int i = 0;
		for (int length = input.Length; i < length; i++)
		{
			char c = input[i];
			if (c >= ' ' && (characterLimit <= 0 || mEditor.content.text.Length < characterLimit))
			{
				if (onValidate != null)
				{
					c = onValidate(mEditor.content.text, mEditor.selectIndex, c);
				}
				else if (validation != 0)
				{
					c = Validate(mEditor.content.text, mEditor.selectIndex, c);
				}
				if (c != 0)
				{
					mEditor.Insert(c);
				}
			}
		}
		UpdateLabel();
	}

	protected void UpdateLabel()
	{
		if (!(label != null))
		{
			return;
		}
		if (mDoInit)
		{
			Init();
		}
		bool flag = isSelected;
		string text = value;
		bool flag2 = string.IsNullOrEmpty(text);
		StopCoroutine("BlinkingChar");
		string text2;
		if (flag2)
		{
			mText = (mTextAppend = string.Empty);
			text2 = ((!flag) ? mDefaultText : mCaratChar);
			if (base.gameObject.activeInHierarchy)
			{
				StartCoroutine("BlinkingChar");
			}
			RestoreLabelPivot();
		}
		else
		{
			if (inputType == InputType.Password)
			{
				text2 = string.Empty;
				int i = 0;
				for (int length = text.Length; i < length; i++)
				{
					text2 += "*";
				}
			}
			else
			{
				text2 = text;
			}
			int num = (flag ? Mathf.Min(text2.Length, cursorPosition) : 0);
			string text3 = text2.Substring(0, num);
			string text4 = text2.Substring(num, text2.Length - num);
			if (flag)
			{
				if (base.gameObject.activeInHierarchy)
				{
					StartCoroutine("BlinkingChar");
				}
				text3 = (mText = text3 + Input.compositionString);
				mTextAppend = text4;
				if (needsTextCursor)
				{
					text3 += mCaratChar;
				}
			}
			text2 = text3 + text4;
			if (label.overflowMethod == UILabel.Overflow.ClampContent)
			{
				if (flag)
				{
					if (mDrawEnd == 0)
					{
						mDrawEnd = num;
					}
					string text5 = text2.Substring(0, Mathf.Min(mDrawEnd, text2.Length));
					int num2 = label.CalculateOffsetToFit(text5);
					if (num < num2 || num >= mDrawEnd)
					{
						num2 = (mDrawStart = label.CalculateOffsetToFit(text3));
						mDrawEnd = text3.Length;
					}
					else if (num2 != mDrawStart)
					{
						mDrawStart = num2;
					}
				}
				if (mDrawStart != 0)
				{
					text2 = text2.Substring(mDrawStart, text2.Length - mDrawStart);
					if (mPivot == UIWidget.Pivot.Left)
					{
						label.pivot = UIWidget.Pivot.Right;
					}
					else if (mPivot == UIWidget.Pivot.TopLeft)
					{
						label.pivot = UIWidget.Pivot.TopRight;
					}
					else if (mPivot == UIWidget.Pivot.BottomLeft)
					{
						label.pivot = UIWidget.Pivot.BottomRight;
					}
				}
				else
				{
					RestoreLabelPivot();
				}
			}
			else
			{
				RestoreLabelPivot();
			}
		}
		label.text = text2;
		label.color = ((!flag2 || flag) ? activeTextColor : mDefaultColor);
	}

	private IEnumerator BlinkingChar()
	{
		while (true)
		{
			yield return new WaitForSeconds(0.75f);
			label.SetText(mText + mTextAppend);
			yield return new WaitForSeconds(0.75f);
			label.SetText(mText + mCaratChar + mTextAppend);
		}
	}

	protected void RestoreLabelPivot()
	{
		if (label != null && label.pivot != mPivot)
		{
			label.pivot = mPivot;
		}
	}

	protected char Validate(string text, int pos, char ch)
	{
		if (validation == Validation.None || !base.enabled)
		{
			return ch;
		}
		if (validation == Validation.Integer)
		{
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
			if (ch == '-' && pos == 0 && !text.Contains("-"))
			{
				return ch;
			}
		}
		else if (validation == Validation.Float)
		{
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
			if (ch == '-' && pos == 0 && !text.Contains("-"))
			{
				return ch;
			}
			if (ch == '.' && !text.Contains("."))
			{
				return ch;
			}
		}
		else if (validation == Validation.Alphanumeric)
		{
			if (ch >= 'A' && ch <= 'Z')
			{
				return ch;
			}
			if (ch >= 'a' && ch <= 'z')
			{
				return ch;
			}
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
		}
		else if (validation == Validation.Username)
		{
			if (ch >= 'A' && ch <= 'Z')
			{
				return (char)(ch - 65 + 97);
			}
			if (ch >= 'a' && ch <= 'z')
			{
				return ch;
			}
			if (ch >= '0' && ch <= '9')
			{
				return ch;
			}
		}
		else if (validation == Validation.Name)
		{
			char c = ((text.Length <= 0) ? ' ' : text[Mathf.Clamp(pos, 0, text.Length - 1)]);
			char c2 = ((text.Length <= 0) ? '\n' : text[Mathf.Clamp(pos + 1, 0, text.Length - 1)]);
			if (ch >= 'a' && ch <= 'z')
			{
				if (c == ' ')
				{
					return (char)(ch - 97 + 65);
				}
				return ch;
			}
			if (ch >= 'A' && ch <= 'Z')
			{
				if (c != ' ' && c != '\'')
				{
					return (char)(ch - 65 + 97);
				}
				return ch;
			}
			switch (ch)
			{
			case '\'':
				if (c != ' ' && c != '\'' && c2 != '\'' && !text.Contains("'"))
				{
					return ch;
				}
				break;
			case ' ':
				if (c != ' ' && c != '\'' && c2 != ' ' && c2 != '\'')
				{
					return ch;
				}
				break;
			}
		}
		return '\0';
	}
}
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Label")]
