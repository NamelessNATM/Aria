// Extracted from Monolith
public class UIDownloadProgressBar : MonoBehaviour
{
	public UILabel titleLabel;

	public UISprite foregroundSprite;

	public UISprite backgroundSprite;

	public void SetTitle(string titleText, bool autoLocalise = true)
	{
		if (titleLabel != null)
		{
			string text = CLocalisationManager.GetText(titleText);
			titleLabel.text = text;
		}
		else
		{
			UnityEngine.Debug.LogError("Title Label not valid");
		}
	}

	public void SetProgress(float progressValue)
	{
		if (foregroundSprite != null)
		{
			foregroundSprite.fillAmount = progressValue;
		}
		else
		{
			UnityEngine.Debug.LogError("Foreground sprite for progress bar not valid");
		}
	}
}
