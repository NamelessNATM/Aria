// Extracted from Monolith
public class ScaleObject : MonoBehaviour
{
	public float min;

	public float max;

	public virtual void SetScaleFactor(float factor)
	{
		float num = min + factor * (max - min);
		base.transform.localScale = Vector3.one * num;
	}
}
