// Extracted from Monolith
public class MoviePlayer : MonoBehaviour
{
	public AudioSource audioSource;

	public MovieTexture movieTexture;

	public void Initialise()
	{
		GetComponent<Renderer>().material.mainTexture = movieTexture;
		audioSource.clip = movieTexture.audioClip;
	}

	public void Play()
	{
		movieTexture.Play();
		audioSource.Play();
	}

	public void Stop()
	{
		movieTexture.Stop();
	}

	public bool IsPlaying()
	{
		return movieTexture.isPlaying;
	}

	public float GetDuration()
	{
		return movieTexture.duration;
	}
}
