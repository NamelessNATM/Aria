// Extracted from Monolith
public class CSplashLoadingScreen : IGameScreen
{
	public Animation splashAnimation;

	protected bool canContinue;

	public static CSplashLoadingScreen instance;

	public override void Initialise()
	{
		base.Initialise();
		instance = this;
		splashAnimation.Stop();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			splashAnimation.Stop();
		}
	}

	public IEnumerator AnimHasFinished()
	{
		splashAnimation.Play();
		yield return new WaitForSeconds(splashAnimation.clip.length);
	}
}
