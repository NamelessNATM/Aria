// Extracted from Monolith
public class RegisteredDynamicEffect : MonoBehaviour
{
	private void Awake()
	{
		COptionsManager instance = COptionsManager.instance;
		if (instance != null)
		{
			instance.AddDynamicsObject(base.gameObject);
			UnityEngine.Object.DestroyImmediate(this);
		}
	}
}
