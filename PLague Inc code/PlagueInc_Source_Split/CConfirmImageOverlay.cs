// Extracted from Monolith
public class CConfirmImageOverlay : CConfirmOverlay
{
	public UISprite messageImage;

	public UITexture messageCustomImage;

	public string SpriteName
	{
		get
		{
			return messageImage.spriteName;
		}
		set
		{
			if (value != null)
			{
				messageImage.spriteName = value;
				messageImage.MakePixelPerfect();
				messageImage.enabled = true;
				messageCustomImage.enabled = false;
			}
			else
			{
				messageImage.enabled = false;
			}
		}
	}

	public Texture2D CustomImage
	{
		set
		{
			if (value == null)
			{
				messageImage.MakePixelPerfect();
				messageCustomImage.enabled = false;
			}
			else
			{
				messageImage.enabled = false;
				messageCustomImage.enabled = true;
				messageCustomImage.mainTexture = value;
			}
		}
	}
}
