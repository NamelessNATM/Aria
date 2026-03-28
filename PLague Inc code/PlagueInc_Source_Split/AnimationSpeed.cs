// Extracted from Monolith
public class AnimationSpeed : MonoBehaviour
{
	public float minAnimationSpeed = 0.5f;

	public float maxAnimationSpeed = 2f;

	private void Start()
	{
		SetSpeed();
	}

	public void ChangeSpeed(float min, float max)
	{
		minAnimationSpeed = min;
		maxAnimationSpeed = max;
		SetSpeed();
	}

	private void SetSpeed()
	{
		foreach (AnimationState item in GetComponent<Animation>())
		{
			item.speed = UnityEngine.Random.Range(minAnimationSpeed, maxAnimationSpeed);
		}
	}
}
