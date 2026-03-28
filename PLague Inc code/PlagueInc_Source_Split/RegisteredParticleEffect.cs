// Extracted from Monolith
public class RegisteredParticleEffect : MonoBehaviour
{
	private void Awake()
	{
		COptionsManager instance = COptionsManager.instance;
		if (instance != null)
		{
			instance.AddParticlesObject(base.gameObject);
			UnityEngine.Object.DestroyImmediate(this);
		}
	}
}
