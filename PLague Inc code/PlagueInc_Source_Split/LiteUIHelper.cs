// Extracted from Monolith
public class LiteUIHelper : MonoBehaviour
{
	private void Awake()
	{
		COptionsManager.instance.RegisterInterface(base.gameObject);
	}
}
