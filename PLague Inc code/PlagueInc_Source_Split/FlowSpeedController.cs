// Extracted from Monolith
public class FlowSpeedController : MonoBehaviour
{
	private FlowController system;

	private float baseSpeed = 1f;

	private void Awake()
	{
		system = GetComponent<FlowController>();
		baseSpeed = system.speed;
		CGameManager.onGameSpeedChange += UpdateSpeed;
	}

	private void Start()
	{
		UpdateSpeed();
	}

	public void UpdateSpeed()
	{
		system.speed = Mathf.Max(1E-07f, baseSpeed * (float)((!(CGameManager.game != null)) ? 1 : CGameManager.game.ActualSpeed));
	}
}
