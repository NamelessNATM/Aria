// Extracted from Monolith
public class TravelRoute
{
	public Country source;

	public Country destination;

	public float frequency;

	public float currentTime;

	public bool forward = true;

	public bool initialised;

	public TravelRoute(float freq)
	{
		frequency = freq;
	}
}
