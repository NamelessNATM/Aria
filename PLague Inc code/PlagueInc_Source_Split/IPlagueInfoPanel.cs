// Extracted from Monolith
public class IPlagueInfoPanel : MonoBehaviour
{
	public Disease.EDiseaseType diseaseType;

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
