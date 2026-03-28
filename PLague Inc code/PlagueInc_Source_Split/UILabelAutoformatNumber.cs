// Extracted from Monolith
public class UILabelAutoformatNumber : MonoBehaviour
{
	private UILabel label;

	private string mProcessed = string.Empty;

	private void Awake()
	{
		label = GetComponent<UILabel>();
		if (label != null)
		{
			label.onChange = FormatNumberText;
		}
	}

	private void OnEnable()
	{
		if (label == null)
		{
			label = GetComponent<UILabel>();
			if (!(label != null))
			{
				return;
			}
			label.onChange = FormatNumberText;
		}
		FormatNumberText();
	}

	private void FormatNumberText()
	{
		if (label.text.Contains(","))
		{
			mProcessed = label.text;
		}
		else
		{
			if (label.text == mProcessed)
			{
				return;
			}
			string text = label.text;
			if (float.TryParse(text, out var _))
			{
				mProcessed = string.Empty;
				string[] array = text.Split('.');
				while (array[0].Length > 3)
				{
					int startIndex = array[0].Length - 3;
					mProcessed = "," + array[0].Substring(startIndex) + mProcessed;
					array[0] = array[0].Remove(startIndex);
				}
				mProcessed = array[0] + mProcessed;
				if (array.Length > 1)
				{
					mProcessed = mProcessed + "." + array[1];
				}
				label.text = mProcessed;
			}
		}
	}
}
