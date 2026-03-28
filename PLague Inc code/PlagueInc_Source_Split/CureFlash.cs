// Extracted from Monolith
public class CureFlash : MonoBehaviour
{
	public Animator anim;

	public UILabel percentLabel;

	public UISprite fillSprite;

	private bool isFlashing;

	public void SetPercent(int perc)
	{
		fillSprite.fillAmount = (float)perc / 100f;
		percentLabel.text = perc + "%";
	}

	public void Flash()
	{
		if (!isFlashing)
		{
			StartCoroutine(CoFlash());
		}
	}

	private IEnumerator CoFlash()
	{
		isFlashing = true;
		anim.SetTrigger("Flash");
		yield return new WaitForSeconds(2f);
		isFlashing = false;
	}
}
