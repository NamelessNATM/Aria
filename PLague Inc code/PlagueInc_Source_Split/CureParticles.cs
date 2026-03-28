// Extracted from Monolith
public class CureParticles : MonoBehaviour
{
	public ParticleSystem particles;

	public float min;

	public float max = 1f;

	public void SetParticleRate(float factor)
	{
		float emissionRate = Mathf.Clamp((max - min) * Mathf.Pow(factor, 2f) + min, min, max);
		particles.emissionRate = emissionRate;
	}
}
