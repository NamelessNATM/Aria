// Extracted from Monolith
public class InterfaceRegister : MonoBehaviour
{
	private void Awake()
	{
		COptionsManager.instance.RegisterInterface(base.gameObject);
	}
}
