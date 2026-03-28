// Extracted from Monolith
public class CGameOverlay : MonoBehaviour
{
	public float mfFadeInTime = -1f;

	public float mfFadeOutTime = -1f;

	public virtual void SetActive(bool b)
	{
		base.gameObject.SetActive(b);
	}

	public virtual void Initialise()
	{
	}

	public virtual void Setup()
	{
	}
}
