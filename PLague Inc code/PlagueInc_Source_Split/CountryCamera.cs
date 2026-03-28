// Extracted from Monolith
public class CountryCamera : MonoBehaviour
{
	public static CountryCamera instance;

	private void Awake()
	{
		instance = this;
	}
}
