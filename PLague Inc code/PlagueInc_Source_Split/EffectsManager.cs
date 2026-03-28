// Extracted from Monolith
public class EffectsManager : MonoBehaviour
{
	public static EffectsManager instance;

	public InfectionParticleSystem infectionSystemPrefab;

	private void Awake()
	{
		instance = this;
	}
}
