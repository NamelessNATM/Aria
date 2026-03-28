// Extracted from Monolith
public class CSoundManager : MonoBehaviour
{
	public List<AudioClip> sfxClips = new List<AudioClip>();

	public List<AudioClip> musicClips = new List<AudioClip>();

	public List<UIPlaySound> uiButtonSound = new List<UIPlaySound>();

	public List<AudioSource> musicSources = new List<AudioSource>();

	private Dictionary<string, AudioClip> mSFX = new Dictionary<string, AudioClip>();

	private Dictionary<string, AudioClip> mMusic = new Dictionary<string, AudioClip>();

	private List<AudioSource> mpSourceBuffer = new List<AudioSource>();

	private List<AudioSource> mpSourceActive = new List<AudioSource>();

	private Dictionary<string, int> mSourceNums = new Dictionary<string, int>();

	private float mnMasterVolume;

	private float mnSFXVolume;

	private float mnMusicVolume;

	public static CSoundManager instance;

	public float SFXVolume
	{
		get
		{
			return mnSFXVolume * MasterVolume;
		}
		set
		{
			SetVolumeSFX(value);
		}
	}

	public float SFXVolumeBase => mnSFXVolume;

	public float MusicVolume
	{
		get
		{
			return mnMusicVolume * MasterVolume;
		}
		set
		{
			mnMusicVolume = value;
		}
	}

	public float MusicVolumeBase => mnMusicVolume;

	public float MasterVolume
	{
		get
		{
			return mnMasterVolume;
		}
		set
		{
			mnMasterVolume = value;
			SetVolumeSFX(mnSFXVolume);
			SetVolumeMusic(mnMusicVolume);
		}
	}

	private void Awake()
	{
		instance = this;
		for (int i = 0; i < sfxClips.Count; i++)
		{
			try
			{
				mSFX.Add(sfxClips[i].name, sfxClips[i]);
				mSourceNums.Add(sfxClips[i].name, 0);
			}
			catch (Exception message)
			{
				UnityEngine.Debug.LogError(message);
			}
		}
		for (int j = 0; j < musicClips.Count; j++)
		{
			try
			{
				mMusic.Add(musicClips[j].name, musicClips[j]);
				mSourceNums.Add(musicClips[j].name, 0);
			}
			catch (Exception message2)
			{
				UnityEngine.Debug.LogError(message2);
			}
		}
		Initialise();
	}

	public bool Initialise()
	{
		return true;
	}

	public bool PlaySFX(string soundName, bool loop = false, float customVolume = 1f)
	{
		AudioSource source = null;
		return PlaySFX(soundName, out source, loop, customVolume);
	}

	public bool PlaySFX(string soundName, out AudioSource source, bool loop = false, float customVolume = 1f, float stopLoopAfter = 0f)
	{
		source = null;
		if (!mSFX.ContainsKey(soundName) || !CGameManager.canPlaySFX)
		{
			return false;
		}
		source = GetSource();
		source.volume = customVolume * SFXVolume;
		source.clip = mSFX[soundName];
		source.loop = loop;
		source.Play();
		Dictionary<string, int> dictionary;
		Dictionary<string, int> dictionary2 = (dictionary = mSourceNums);
		string key;
		string key2 = (key = soundName);
		int num = dictionary[key];
		dictionary2[key2] = num + 1;
		if (!loop)
		{
			StartCoroutine(Recycle(source, source.clip.length));
		}
		else if (stopLoopAfter > 0f)
		{
			StartCoroutine(Recycle(source, stopLoopAfter));
		}
		return true;
	}

	public bool StopSFX(string soundName)
	{
		if (!mSFX.ContainsKey(soundName))
		{
			return false;
		}
		for (int i = 0; i < mpSourceActive.Count; i++)
		{
			if (mpSourceActive[i] != null && mpSourceActive[i].clip == mSFX[soundName])
			{
				Recycle(mpSourceActive[i], 0f);
				return true;
			}
		}
		return false;
	}

	public void SetVolumeSFX(float volume)
	{
		mnSFXVolume = Mathf.Clamp(volume, 0f, 1f);
		foreach (UIPlaySound item in uiButtonSound)
		{
			item.volume = SFXVolume;
		}
		for (int i = 0; i < mpSourceActive.Count; i++)
		{
			AudioSource audioSource = mpSourceActive[i];
			if (audioSource != null && mSFX.ContainsKey(audioSource.clip.name))
			{
				audioSource.volume = SFXVolume;
			}
		}
	}

	public void StopSFXAll()
	{
		for (int i = 0; i < mpSourceActive.Count; i++)
		{
			AudioSource audioSource = mpSourceActive[i];
			if (audioSource != null && mSFX.ContainsKey(audioSource.clip.name))
			{
				Recycle(audioSource, 0f);
			}
		}
	}

	public bool PlayMusic(string soundName, bool loop = false)
	{
		if (!mMusic.ContainsKey(soundName) || !Application.isPlaying)
		{
			return false;
		}
		AudioSource source = GetSource();
		musicSources.Add(source);
		source.volume = MusicVolume;
		source.clip = mMusic[soundName];
		source.loop = loop;
		source.Play();
		Dictionary<string, int> dictionary;
		Dictionary<string, int> dictionary2 = (dictionary = mSourceNums);
		string key;
		string key2 = (key = soundName);
		int num = dictionary[key];
		dictionary2[key2] = num + 1;
		if (!loop)
		{
			StartCoroutine(Recycle(source, source.clip.length));
		}
		return true;
	}

	public void SetVolumeMusic(float volume)
	{
		mnMusicVolume = Mathf.Clamp(volume, 0f, 1f);
		for (int i = 0; i < musicSources.Count; i++)
		{
			AudioSource audioSource = musicSources[i];
			if (mMusic.ContainsKey(audioSource.clip.name))
			{
				audioSource.volume = MusicVolume * audioSource.volume;
			}
		}
	}

	public void StopMusicAll()
	{
		for (int i = 0; i < mpSourceActive.Count; i++)
		{
			AudioSource audioSource = mpSourceActive[i];
			UnityEngine.Debug.Log(audioSource.clip.name);
			if (mMusic.ContainsKey(audioSource.clip.name))
			{
				Recycle(audioSource, 0f);
			}
		}
	}

	private AudioSource GetSource()
	{
		AudioSource audioSource;
		if (mpSourceBuffer.Count > 0)
		{
			audioSource = mpSourceBuffer[0];
			mpSourceBuffer.RemoveAt(0);
		}
		else
		{
			audioSource = base.gameObject.AddComponent<AudioSource>();
		}
		audioSource.enabled = true;
		mpSourceActive.Add(audioSource);
		return audioSource;
	}

	public IEnumerator Recycle(AudioSource source, float time)
	{
		if (time > 0f)
		{
			yield return new WaitForSeconds(time);
		}
		source.Stop();
		source.enabled = false;
		source.loop = false;
		Dictionary<string, int> dictionary;
		Dictionary<string, int> dictionary2 = (dictionary = mSourceNums);
		string key;
		string key2 = (key = source.clip.name);
		int num = dictionary[key];
		dictionary2[key2] = num - 1;
		mpSourceBuffer.Add(source);
		mpSourceActive.Remove(source);
	}

	public bool IsPlaying(string soundName)
	{
		if (mSourceNums.ContainsKey(soundName))
		{
			return mSourceNums[soundName] > 0;
		}
		return false;
	}

	public void SetVolumeMaster(float volume)
	{
		MasterVolume = Mathf.Clamp(volume, 0f, 1f);
	}

	public void StopAll()
	{
		StopSFXAll();
		StopMusicAll();
	}
}
