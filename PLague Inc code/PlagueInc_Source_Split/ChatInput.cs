// Extracted from Monolith
public class ChatInput : MonoBehaviour
{
	public UITextList textList;

	public bool fillWithDummyData;

	private UIInput mInput;

	private bool mIgnoreNextEnter;

	private void Start()
	{
		mInput = GetComponent<UIInput>();
		if (fillWithDummyData && textList != null)
		{
			for (int i = 0; i < 30; i++)
			{
				textList.Add(((i % 2 != 0) ? "[AAAAAA]" : "[FFFFFF]") + "This is an example paragraph for the text list, testing line " + i + "[-]");
			}
		}
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Return))
		{
			if (!mIgnoreNextEnter && !mInput.isSelected)
			{
				mInput.label.maxLineCount = 1;
				mInput.isSelected = true;
			}
			mIgnoreNextEnter = false;
		}
	}

	public void OnSubmit()
	{
		if (textList != null)
		{
			string text = NGUIText.StripSymbols(mInput.value);
			if (!string.IsNullOrEmpty(text))
			{
				textList.Add(text);
				mInput.value = string.Empty;
				mInput.isSelected = false;
			}
		}
		mIgnoreNextEnter = true;
	}
}
