// Extracted from Monolith
public class ParticleSystemSpeedController : MonoBehaviour
{
	private ParticleSystem system;

	public float baseSpeed = 1f;

	private void Awake()
	{
		system = GetComponent<ParticleSystem>();
		CGameManager.onGameSpeedChange += UpdateSpeed;
	}

	private void Start()
	{
		UpdateSpeed();
	}

	public void UpdateSpeed()
	{
		system.playbackSpeed = baseSpeed * (float)((!(CGameManager.game != null)) ? 1 : CGameManager.game.ActualSpeed);
	}
}
