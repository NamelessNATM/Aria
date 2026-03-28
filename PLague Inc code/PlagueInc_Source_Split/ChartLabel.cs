// Extracted from Monolith
public class ChartLabel : MonoBehaviour
{
	public UISprite icon;

	public UILabel percent;

	public void SetPercent(int p)
	{
		if (p == 0)
		{
			percent.text = "<1%";
		}
		else
		{
			percent.text = p + "%";
		}
	}
}
