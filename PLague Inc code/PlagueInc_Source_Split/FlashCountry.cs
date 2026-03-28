// Extracted from Monolith
public class FlashCountry : MonoBehaviour
{
	private Material countryMaterial;

	private Color initialColor;

	private Color targetColor;

	private float colorTime;

	private float currentTime;

	public void Initialise(Material mat, Color color1, Color color2, float time)
	{
		countryMaterial = mat;
		initialColor = color1;
		targetColor = color2;
		colorTime = time;
		currentTime = 0f;
	}

	private void Update()
	{
		currentTime += Time.deltaTime;
		if (currentTime < colorTime * 0.5f)
		{
			countryMaterial.SetColor("_Color", Color.Lerp(initialColor, targetColor, currentTime / (colorTime * 0.5f)));
		}
		else if (currentTime < colorTime)
		{
			countryMaterial.SetColor("_Color", Color.Lerp(targetColor, initialColor, (currentTime - colorTime * 0.5f) / (colorTime * 0.5f)));
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}
}
