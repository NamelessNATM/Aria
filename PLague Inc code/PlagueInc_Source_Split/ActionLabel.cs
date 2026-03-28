// Extracted from Monolith
public class ActionLabel : MonoBehaviour
{
	public UILabelAutotranslate actionName;

	public UILabelAutotranslate actionPrimary;

	public UILabelAutotranslate actionAlternate;

	public UIInput primaryInput;

	public UIInput alternateInput;

	public CControllerCursorAnchor[] cursorAnchors;

	public Action<ActionLabel, KeyCode, bool> onUpdate;

	private string[] m_keys;

	private KeyCode lastKeyPressed;

	private IEnumerable currentValidation;

	public void SetText(string name, string key1, string key2)
	{
		actionName.SetInitialText(name);
		primaryInput.value = key1;
		alternateInput.value = key2;
		actionPrimary.SetInitialText(key1, useLocalisation: false);
		actionAlternate.SetInitialText(key2, useLocalisation: false);
	}

	private void Awake()
	{
		m_keys = Enum.GetNames(typeof(KeyCode));
	}

	private void OnEnable()
	{
		EventDelegate.Set(primaryInput.onSubmit, OverrideInputSubmit);
		EventDelegate.Set(alternateInput.onSubmit, OverrideInputSubmit);
		UIInput uIInput = primaryInput;
		uIInput.onValidate = (UIInput.OnValidate)Delegate.Combine(uIInput.onValidate, new UIInput.OnValidate(OverrideInputUpdate));
		UIInput uIInput2 = alternateInput;
		uIInput2.onValidate = (UIInput.OnValidate)Delegate.Combine(uIInput2.onValidate, new UIInput.OnValidate(OverrideInputUpdate));
	}

	private void OnDisable()
	{
		EventDelegate.Remove(primaryInput.onSubmit, OverrideInputSubmit);
		EventDelegate.Remove(alternateInput.onSubmit, OverrideInputSubmit);
		UIInput uIInput = primaryInput;
		uIInput.onValidate = (UIInput.OnValidate)Delegate.Remove(uIInput.onValidate, new UIInput.OnValidate(OverrideInputUpdate));
		UIInput uIInput2 = alternateInput;
		uIInput2.onValidate = (UIInput.OnValidate)Delegate.Remove(uIInput2.onValidate, new UIInput.OnValidate(OverrideInputUpdate));
	}

	private char OverrideInputUpdate(string text, int charIndex, char charAdded)
	{
		return '\0';
	}

	private void OnValidateInput()
	{
		StartCoroutine(ValidateInputCo());
	}

	private IEnumerator ValidateInputCo()
	{
		yield return new WaitForEndOfFrame();
		if (primaryInput.isSelected || alternateInput.isSelected)
		{
			UIInput currentInput = ((!primaryInput.isSelected) ? alternateInput : primaryInput);
			if (onUpdate != null)
			{
				onUpdate(this, lastKeyPressed, currentInput == primaryInput);
			}
		}
	}

	private void OverrideInputSubmit()
	{
		UIInput currentInput = ((!primaryInput.isSelected) ? alternateInput : primaryInput);
		lastKeyPressed = KeyCode.KeypadEnter;
		StartCoroutine(InputFocus(currentInput));
	}

	private IEnumerator InputFocus(UIInput currentInput)
	{
		yield return new WaitForEndOfFrame();
		UIInput.current = currentInput;
		UICamera.selectedObject = currentInput.gameObject;
		if (onUpdate != null)
		{
			onUpdate(this, lastKeyPressed, currentInput == primaryInput);
		}
	}

	private KeyCode GetKeyCode()
	{
		string[] keys = m_keys;
		foreach (string text in keys)
		{
			if (Input.GetKey((KeyCode)(int)Enum.Parse(typeof(KeyCode), text)))
			{
				if (text.Contains("Mouse"))
				{
					break;
				}
				return (KeyCode)(int)Enum.Parse(typeof(KeyCode), text);
			}
		}
		return KeyCode.None;
	}

	private void Update()
	{
		if (Input.anyKeyDown)
		{
			KeyCode keyCode = GetKeyCode();
			switch (keyCode)
			{
			case KeyCode.Backspace:
				keyCode = KeyCode.None;
				break;
			case KeyCode.None:
				return;
			}
			lastKeyPressed = keyCode;
			OnValidateInput();
		}
	}
}
