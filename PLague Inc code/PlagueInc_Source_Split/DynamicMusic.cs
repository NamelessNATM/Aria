// Extracted from Monolith
public class DynamicMusic : MonoBehaviour
{
	private Dictionary<string, DynamicSFX> allSFX = new Dictionary<string, DynamicSFX>();

	private float pauseTime;

	private float NaturalLayer;

	private float HumanCalmLayer;

	private float HumanPanicLayer;

	private float BaseLayer;

	private float InfectionLayer;

	private float DeathLayer;

	private float WorldLayer;

	private float CureLayer;

	private AudioSource newSource;

	public Disease playerDisease;

	private float min = -21f;

	private float max = 5f;

	private float range;

	public List<AudioClip> randomSFX = new List<AudioClip>();

	public static DynamicMusic instance;

	private bool resetFade;

	private float fadeTime = 0.5f;

	private float soundFactor;

	private float menuChange;

	private float target;

	private float newTarget;

	private float startSound;

	private bool fadedOut;

	private Disease.EDiseaseType initialisedType = Disease.EDiseaseType.TUTORIAL;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (newSource != null && !newSource.isPlaying)
		{
			RecycleSFX();
		}
		if (menuChange > 0f)
		{
			soundFactor += Time.deltaTime * 0.8f;
			if (soundFactor < 1f)
			{
				CSoundManager.instance.musicSources[3].volume = Mathf.Lerp(startSound, newTarget, soundFactor);
			}
			else
			{
				menuChange = 0f;
				target = 0f;
				soundFactor = 0f;
			}
		}
		if (CGameManager.game != null && CGameManager.game.CurrentGameState == IGame.GameState.InProgress && CGameManager.localPlayerInfo.disease != null)
		{
			pauseTime += CGameManager.game.DeltaGameTime;
			if (newSource != null)
			{
				if (!newSource.isPlaying)
				{
					RecycleSFX();
				}
			}
			else
			{
				PlayRandomSound();
			}
		}
		if ((CGameManager.game == null || CGameManager.game.CurrentGameState != IGame.GameState.Choosing) && !resetFade)
		{
			float soundChange = Time.deltaTime * fadeTime;
			if (!fadedOut)
			{
				SetMenuMusic(soundChange);
			}
		}
		else if ((CGameManager.game == null || CGameManager.game.CurrentGameState != IGame.GameState.Choosing) && resetFade)
		{
			float soundChange2 = Time.deltaTime * fadeTime;
			SetMenuMusic(soundChange2, fadeOut: false);
		}
		if (CGameManager.game != null)
		{
			if ((CGameManager.game.CurrentGameState == IGame.GameState.ChoosingCountry || CGameManager.game.CurrentGameState == IGame.GameState.InProgress) && !resetFade)
			{
				float soundChange3 = Time.deltaTime * fadeTime;
				UpdateSoundSources(soundChange3, fadeOut: true);
			}
			else if ((CGameManager.game.CurrentGameState == IGame.GameState.ChoosingCountry || CGameManager.game.CurrentGameState == IGame.GameState.InProgress) && resetFade)
			{
				float soundChange4 = Time.deltaTime * fadeTime;
				UpdateSoundSources(soundChange4, fadeOut: false);
			}
		}
	}

	public void SetMenuMenuMusic(float soundChange)
	{
		target = soundChange * CSoundManager.instance.MusicVolume;
		menuChange = 1f;
		startSound = CSoundManager.instance.musicSources[3].volume;
		newTarget = startSound + target;
	}

	public void SetMenuMusic(float soundChange, bool fadeOut = true)
	{
		NaturalLayer = -21f;
		HumanCalmLayer = -21f;
		HumanPanicLayer = -21f;
		BaseLayer = 5f;
		InfectionLayer = -21f;
		WorldLayer = -21f;
		CureLayer = -21f;
		DeathLayer = -21f;
		range = max - min;
		if (fadeOut && CSoundManager.instance.musicSources.Count >= 8)
		{
			foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
			{
				musicSource.volume -= soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[3].volume <= 0f)
			{
				RecycleMusic();
				startMusic();
				fadedOut = true;
				StartCoroutine(FadeIn());
			}
		}
		else if (!fadeOut)
		{
			FadeSound(soundChange);
		}
	}

	public void UpdateSoundSources(float soundChange, bool fadeOut)
	{
		if (playerDisease != CGameManager.localPlayerInfo.disease)
		{
			playerDisease = CGameManager.localPlayerInfo.disease;
			pauseTime = 0.001f;
			if (allSFX != null)
			{
				UnityEngine.Debug.Log("UPDATE SOUND SOURCES");
				foreach (KeyValuePair<string, DynamicSFX> item in allSFX)
				{
					item.Value.timesPlayed = 0;
					item.Value.nextPlayTime = 0f;
				}
			}
		}
		if (playerDisease != null)
		{
			if (playerDisease.diseaseType != Disease.EDiseaseType.NEURAX && playerDisease.diseaseType != Disease.EDiseaseType.NECROA && playerDisease.diseaseType != Disease.EDiseaseType.SIMIAN_FLU)
			{
				updateStandardSound(soundChange, fadeOut);
			}
			else if (playerDisease.diseaseType == Disease.EDiseaseType.NEURAX)
			{
				updateNeuraxSound(soundChange, fadeOut);
			}
			else if (playerDisease.diseaseType == Disease.EDiseaseType.NECROA)
			{
				updateNecroaSound(soundChange, fadeOut);
			}
			else if (playerDisease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
			{
				updateSimianSound(soundChange, fadeOut);
			}
			else if (playerDisease.diseaseType == Disease.EDiseaseType.VAMPIRE)
			{
				updateVampireSound(soundChange, fadeOut);
			}
		}
	}

	private void updateStandardSound(float soundChange, bool fadeOut)
	{
		NaturalLayer = -5f;
		HumanCalmLayer = -21f;
		HumanPanicLayer = -21f;
		BaseLayer = -4f;
		InfectionLayer = 0f;
		WorldLayer = 0f;
		CureLayer = -7f;
		DeathLayer = -6f;
		range = max - min;
		if (fadeOut && CSoundManager.instance.musicSources.Count >= 8)
		{
			foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
			{
				musicSource.volume -= soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[5].volume <= 0f)
			{
				RecycleMusic();
				startMusic();
				StartCoroutine(FadeIn());
			}
		}
		else if (!fadeOut)
		{
			FadeSound(soundChange);
		}
	}

	private void updateNeuraxSound(float soundChange, bool fadeOut)
	{
		NaturalLayer = 0f;
		HumanCalmLayer = -3f;
		HumanPanicLayer = -21f;
		InfectionLayer = 0f;
		WorldLayer = -1f;
		CureLayer = -4f;
		DeathLayer = -4f;
		range = max - min;
		if (fadeOut && CSoundManager.instance.musicSources.Count >= 8)
		{
			foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
			{
				musicSource.volume -= soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[5].volume <= 0f)
			{
				RecycleMusic();
				startMusic();
				StartCoroutine(FadeIn());
			}
		}
		else if (!fadeOut)
		{
			FadeSound(soundChange);
		}
	}

	private void updateNecroaSound(float soundChange, bool fadeOut)
	{
		NaturalLayer = -2f;
		HumanCalmLayer = -3f;
		HumanPanicLayer = -21f;
		InfectionLayer = -1f;
		WorldLayer = -2f;
		CureLayer = -5f;
		DeathLayer = -7f;
		range = max - min;
		if (fadeOut && CSoundManager.instance.musicSources.Count >= 8)
		{
			foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
			{
				musicSource.volume -= soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[5].volume <= 0f)
			{
				RecycleMusic();
				startMusic();
				StartCoroutine(FadeIn());
			}
		}
		else if (!fadeOut)
		{
			FadeSound(soundChange);
		}
	}

	private void updateSimianSound(float soundChange, bool fadeOut)
	{
		NaturalLayer = 0f;
		HumanCalmLayer = -3f;
		HumanPanicLayer = -21f;
		InfectionLayer = 0f;
		WorldLayer = -1f;
		CureLayer = -4f;
		DeathLayer = -4f;
		range = max - min;
		if (fadeOut && CSoundManager.instance.musicSources.Count >= 8)
		{
			foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
			{
				musicSource.volume -= soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[5].volume <= 0f)
			{
				RecycleMusic();
				startMusic();
				StartCoroutine(FadeIn());
			}
		}
		else if (!fadeOut)
		{
			FadeSound(soundChange);
		}
	}

	private void updateVampireSound(float soundChange, bool fadeOut)
	{
		NaturalLayer = -2f;
		HumanCalmLayer = -3f;
		HumanPanicLayer = -21f;
		InfectionLayer = 0f;
		WorldLayer = -2f;
		CureLayer = -5f;
		DeathLayer = -7f;
		range = max - min;
		if (fadeOut && CSoundManager.instance.musicSources.Count >= 8)
		{
			foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
			{
				musicSource.volume -= soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[5].volume <= 0f)
			{
				RecycleMusic();
				startMusic();
				StartCoroutine(FadeIn());
			}
		}
		else if (!fadeOut)
		{
			FadeSound(soundChange);
		}
	}

	public void FadeOut()
	{
		resetFade = false;
		fadedOut = false;
	}

	public IEnumerator FadeIn()
	{
		yield return new WaitForSeconds(0.5f);
		resetFade = true;
		fadedOut = false;
	}

	private void PlayRandomSound()
	{
		if (!(CGameManager.game != null))
		{
			return;
		}
		if (CGameManager.localPlayerInfo.disease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			if (initialisedType != Disease.EDiseaseType.VAMPIRE)
			{
				allSFX.Clear();
				TextAsset textAsset = EncodedResources.Load("Data/Sound/vampire_sounds");
				if (textAsset == null)
				{
					UnityEngine.Debug.LogError("vampire_sounds.txt Not Found");
					return;
				}
				DataImporter.UnserializeDataHash(allSFX, textAsset.text, "sounds");
				foreach (KeyValuePair<string, DynamicSFX> item in allSFX)
				{
					item.Value.id = item.Key;
				}
				initialisedType = Disease.EDiseaseType.VAMPIRE;
			}
		}
		else if (initialisedType != 0)
		{
			allSFX.Clear();
			TextAsset textAsset2 = EncodedResources.Load("Data/Sound/sounds");
			if (textAsset2 == null)
			{
				UnityEngine.Debug.LogError("sounds.txt Not Found");
				return;
			}
			DataImporter.UnserializeDataHash(allSFX, textAsset2.text, "sounds");
			foreach (KeyValuePair<string, DynamicSFX> item2 in allSFX)
			{
				item2.Value.id = item2.Key;
			}
			initialisedType = Disease.EDiseaseType.BACTERIA;
		}
		if (newSource != null && newSource.isPlaying)
		{
			return;
		}
		foreach (KeyValuePair<string, DynamicSFX> item3 in allSFX)
		{
			DynamicSFX value = item3.Value;
			if ((value.playCount <= 0 || value.timesPlayed < value.playCount) && isSFXTime(value))
			{
				UnityEngine.Debug.LogWarning("PLAY SFX: " + value.id);
				PlaySounds(value);
				break;
			}
		}
	}

	private void PlaySounds(DynamicSFX currentSFX)
	{
		int index = randomSFX.FindIndex((AudioClip e) => e.name == currentSFX.id);
		newSource = base.gameObject.AddComponent<AudioSource>();
		newSource.clip = randomSFX[index];
		newSource.volume = currentSFX.playVolume * CSoundManager.instance.SFXVolume;
		newSource.Play();
		if (currentSFX.playCount > 0)
		{
			currentSFX.timesPlayed++;
		}
		currentSFX.nextPlayTime = pauseTime + (float)UnityEngine.Random.Range(currentSFX.pauseRandomMin, currentSFX.pauseRandomMax);
	}

	private bool isSFXTime(DynamicSFX currentSFX)
	{
		Disease disease = CGameManager.localPlayerInfo.disease;
		if (currentSFX.conditionIsShadowDayDone > 0f && !disease.shadowDayDone)
		{
			return false;
		}
		if (currentSFX.conditionIsShadowDayDone < 0f && disease.shadowDayDone)
		{
			return false;
		}
		if (currentSFX.conditionInfectedMin != 0f && !(disease.globalInfectedPercent + disease.globalDeadPercent >= currentSFX.conditionInfectedMin))
		{
			return false;
		}
		if (currentSFX.conditionInfectedMax != 0f && !(disease.globalInfectedPercent + disease.globalDeadPercent <= currentSFX.conditionInfectedMax))
		{
			return false;
		}
		if (currentSFX.conditionDeadMin != 0f && !(disease.globalDeadPercent + disease.globalZombiePercent >= currentSFX.conditionDeadMin))
		{
			return false;
		}
		if (currentSFX.conditionDeadMax != 0f && !(disease.globalDeadPercent + disease.globalZombiePercent <= currentSFX.conditionDeadMax))
		{
			return false;
		}
		if (currentSFX.conditionHealthyMin != 0f && !(disease.globalHealthyPercent >= currentSFX.conditionHealthyMin))
		{
			return false;
		}
		if (currentSFX.conditionZombieMin != 0f && !(disease.globalZombiePercent >= currentSFX.conditionZombieMin))
		{
			return false;
		}
		if (currentSFX.conditionNumberOfZombieMin != 0f && !((float)disease.totalZombie >= currentSFX.conditionNumberOfZombieMin))
		{
			return false;
		}
		if (currentSFX.conditionApeInfectedMin != 0f && !(disease.apeTotalInfectedPercent >= currentSFX.conditionApeInfectedMin))
		{
			return false;
		}
		if (currentSFX.conditionApeDeadMax != 0f && !(disease.apeTotalDeadPercent <= currentSFX.conditionApeDeadMax))
		{
			return false;
		}
		if (currentSFX.nextPlayTime == 0f)
		{
			currentSFX.nextPlayTime = pauseTime + UnityEngine.Random.Range(0f, (float)currentSFX.randomDelay * 1f);
			return false;
		}
		if (currentSFX.nextPlayTime > pauseTime)
		{
			return false;
		}
		return true;
	}

	public void startMusic()
	{
		foreach (AudioClip musicClip in CSoundManager.instance.musicClips)
		{
			CSoundManager.instance.PlayMusic(musicClip.name, loop: true);
			for (int i = 0; i < CSoundManager.instance.musicSources.Count; i++)
			{
				CSoundManager.instance.musicSources[i].volume = 0f;
			}
		}
	}

	private void RecycleMusic()
	{
		foreach (AudioSource musicSource in CSoundManager.instance.musicSources)
		{
			UnityEngine.Object.Destroy(musicSource);
		}
		CSoundManager.instance.musicSources.Clear();
	}

	private void RecycleSFX()
	{
		UnityEngine.Object.Destroy(newSource);
		newSource = null;
	}

	private void FadeSound(float soundChange)
	{
		if (playerDisease == null || (playerDisease.diseaseType != Disease.EDiseaseType.NEURAX && playerDisease.diseaseType != Disease.EDiseaseType.NECROA && playerDisease.diseaseType != Disease.EDiseaseType.SIMIAN_FLU && playerDisease.diseaseType != Disease.EDiseaseType.VAMPIRE))
		{
			if (CSoundManager.instance.musicSources[0].volume < (NaturalLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[0].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[1].volume < (HumanCalmLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[1].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[2].volume < (HumanPanicLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[2].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[3].volume < (BaseLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[3].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[4].volume < (InfectionLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[4].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[5].volume < (DeathLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[5].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[6].volume < (WorldLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[6].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[7].volume < (CureLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[7].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			CSoundManager.instance.musicSources[8].volume = 0f;
			CSoundManager.instance.musicSources[9].volume = 0f;
			CSoundManager.instance.musicSources[10].volume = 0f;
			CSoundManager.instance.musicSources[11].volume = 0f;
			CSoundManager.instance.musicSources[12].volume = 0f;
			CSoundManager.instance.musicSources[13].volume = 0f;
			CSoundManager.instance.musicSources[14].volume = 0f;
			CSoundManager.instance.musicSources[15].volume = 0f;
			CSoundManager.instance.musicSources[16].volume = 0f;
			CSoundManager.instance.musicSources[17].volume = 0f;
			CSoundManager.instance.musicSources[18].volume = 0f;
			CSoundManager.instance.musicSources[19].volume = 0f;
			CSoundManager.instance.musicSources[20].volume = 0f;
			CSoundManager.instance.musicSources[21].volume = 0f;
			CSoundManager.instance.musicSources[22].volume = 0f;
			CSoundManager.instance.musicSources[23].volume = 0f;
			CSoundManager.instance.musicSources[24].volume = 0f;
			CSoundManager.instance.musicSources[25].volume = 0f;
			CSoundManager.instance.musicSources[26].volume = 0f;
			CSoundManager.instance.musicSources[27].volume = 0f;
			CSoundManager.instance.musicSources[28].volume = 0f;
			CSoundManager.instance.musicSources[29].volume = 0f;
			CSoundManager.instance.musicSources[30].volume = 0f;
			CSoundManager.instance.musicSources[31].volume = 0f;
			CSoundManager.instance.musicSources[32].volume = 0f;
		}
		else if (playerDisease.diseaseType == Disease.EDiseaseType.NEURAX)
		{
			CSoundManager.instance.musicSources[0].volume = 0f;
			CSoundManager.instance.musicSources[1].volume = 0f;
			CSoundManager.instance.musicSources[2].volume = 0f;
			CSoundManager.instance.musicSources[3].volume = 0f;
			CSoundManager.instance.musicSources[4].volume = 0f;
			CSoundManager.instance.musicSources[5].volume = 0f;
			CSoundManager.instance.musicSources[6].volume = 0f;
			CSoundManager.instance.musicSources[7].volume = 0f;
			if (CSoundManager.instance.musicSources[8].volume < (NaturalLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[8].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[9].volume < (HumanCalmLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[9].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[10].volume < (HumanPanicLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[10].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[11].volume < (InfectionLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[11].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[12].volume < (WorldLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[12].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[13].volume < (CureLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[13].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[14].volume < (DeathLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[14].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			CSoundManager.instance.musicSources[15].volume = 0f;
			CSoundManager.instance.musicSources[16].volume = 0f;
			CSoundManager.instance.musicSources[17].volume = 0f;
			CSoundManager.instance.musicSources[18].volume = 0f;
			CSoundManager.instance.musicSources[19].volume = 0f;
			CSoundManager.instance.musicSources[20].volume = 0f;
			CSoundManager.instance.musicSources[21].volume = 0f;
			CSoundManager.instance.musicSources[22].volume = 0f;
			CSoundManager.instance.musicSources[23].volume = 0f;
			CSoundManager.instance.musicSources[24].volume = 0f;
			CSoundManager.instance.musicSources[25].volume = 0f;
			CSoundManager.instance.musicSources[26].volume = 0f;
			CSoundManager.instance.musicSources[27].volume = 0f;
			CSoundManager.instance.musicSources[28].volume = 0f;
			CSoundManager.instance.musicSources[29].volume = 0f;
			CSoundManager.instance.musicSources[30].volume = 0f;
			CSoundManager.instance.musicSources[31].volume = 0f;
			CSoundManager.instance.musicSources[32].volume = 0f;
		}
		else if (playerDisease.diseaseType == Disease.EDiseaseType.NECROA)
		{
			CSoundManager.instance.musicSources[0].volume = 0f;
			CSoundManager.instance.musicSources[1].volume = 0f;
			CSoundManager.instance.musicSources[2].volume = 0f;
			CSoundManager.instance.musicSources[3].volume = 0f;
			CSoundManager.instance.musicSources[4].volume = 0f;
			CSoundManager.instance.musicSources[5].volume = 0f;
			CSoundManager.instance.musicSources[6].volume = 0f;
			CSoundManager.instance.musicSources[7].volume = 0f;
			CSoundManager.instance.musicSources[8].volume = 0f;
			CSoundManager.instance.musicSources[9].volume = 0f;
			CSoundManager.instance.musicSources[10].volume = 0f;
			CSoundManager.instance.musicSources[11].volume = 0f;
			CSoundManager.instance.musicSources[12].volume = 0f;
			CSoundManager.instance.musicSources[13].volume = 0f;
			CSoundManager.instance.musicSources[14].volume = 0f;
			if (CSoundManager.instance.musicSources[15].volume < (NaturalLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[15].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[16].volume < (HumanCalmLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[16].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[17].volume < (HumanPanicLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[17].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[18].volume < (InfectionLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[18].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[19].volume < (WorldLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[19].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[20].volume < (CureLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[20].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[21].volume < (DeathLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[21].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			CSoundManager.instance.musicSources[22].volume = 0f;
			CSoundManager.instance.musicSources[23].volume = 0f;
			CSoundManager.instance.musicSources[24].volume = 0f;
			CSoundManager.instance.musicSources[25].volume = 0f;
			CSoundManager.instance.musicSources[26].volume = 0f;
			CSoundManager.instance.musicSources[27].volume = 0f;
			CSoundManager.instance.musicSources[28].volume = 0f;
			CSoundManager.instance.musicSources[29].volume = 0f;
			CSoundManager.instance.musicSources[30].volume = 0f;
			CSoundManager.instance.musicSources[31].volume = 0f;
			CSoundManager.instance.musicSources[32].volume = 0f;
		}
		else if (playerDisease.diseaseType == Disease.EDiseaseType.SIMIAN_FLU)
		{
			CSoundManager.instance.musicSources[0].volume = 0f;
			CSoundManager.instance.musicSources[1].volume = 0f;
			CSoundManager.instance.musicSources[2].volume = 0f;
			CSoundManager.instance.musicSources[3].volume = 0f;
			CSoundManager.instance.musicSources[4].volume = 0f;
			CSoundManager.instance.musicSources[5].volume = 0f;
			CSoundManager.instance.musicSources[6].volume = 0f;
			CSoundManager.instance.musicSources[7].volume = 0f;
			CSoundManager.instance.musicSources[8].volume = 0f;
			CSoundManager.instance.musicSources[9].volume = 0f;
			CSoundManager.instance.musicSources[10].volume = 0f;
			CSoundManager.instance.musicSources[11].volume = 0f;
			CSoundManager.instance.musicSources[12].volume = 0f;
			CSoundManager.instance.musicSources[13].volume = 0f;
			CSoundManager.instance.musicSources[14].volume = 0f;
			CSoundManager.instance.musicSources[15].volume = 0f;
			CSoundManager.instance.musicSources[16].volume = 0f;
			CSoundManager.instance.musicSources[17].volume = 0f;
			CSoundManager.instance.musicSources[18].volume = 0f;
			CSoundManager.instance.musicSources[19].volume = 0f;
			CSoundManager.instance.musicSources[20].volume = 0f;
			CSoundManager.instance.musicSources[21].volume = 0f;
			if (CSoundManager.instance.musicSources[22].volume < (NaturalLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[22].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[23].volume < (HumanCalmLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[23].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[24].volume < (HumanPanicLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[24].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[25].volume < (InfectionLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[25].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[26].volume < (WorldLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[26].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[27].volume < (CureLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[27].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[28].volume < (DeathLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[28].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			CSoundManager.instance.musicSources[29].volume = 0f;
			CSoundManager.instance.musicSources[30].volume = 0f;
			CSoundManager.instance.musicSources[31].volume = 0f;
			CSoundManager.instance.musicSources[32].volume = 0f;
		}
		else if (playerDisease.diseaseType == Disease.EDiseaseType.VAMPIRE)
		{
			CSoundManager.instance.musicSources[0].volume = 0f;
			CSoundManager.instance.musicSources[1].volume = 0f;
			CSoundManager.instance.musicSources[2].volume = 0f;
			CSoundManager.instance.musicSources[3].volume = 0f;
			CSoundManager.instance.musicSources[4].volume = 0f;
			CSoundManager.instance.musicSources[5].volume = 0f;
			CSoundManager.instance.musicSources[6].volume = 0f;
			CSoundManager.instance.musicSources[7].volume = 0f;
			CSoundManager.instance.musicSources[8].volume = 0f;
			CSoundManager.instance.musicSources[9].volume = 0f;
			CSoundManager.instance.musicSources[10].volume = 0f;
			CSoundManager.instance.musicSources[11].volume = 0f;
			CSoundManager.instance.musicSources[12].volume = 0f;
			CSoundManager.instance.musicSources[13].volume = 0f;
			CSoundManager.instance.musicSources[14].volume = 0f;
			CSoundManager.instance.musicSources[15].volume = 0f;
			CSoundManager.instance.musicSources[16].volume = 0f;
			CSoundManager.instance.musicSources[17].volume = 0f;
			CSoundManager.instance.musicSources[18].volume = 0f;
			CSoundManager.instance.musicSources[19].volume = 0f;
			CSoundManager.instance.musicSources[20].volume = 0f;
			CSoundManager.instance.musicSources[21].volume = 0f;
			CSoundManager.instance.musicSources[22].volume = 0f;
			CSoundManager.instance.musicSources[23].volume = 0f;
			CSoundManager.instance.musicSources[24].volume = 0f;
			CSoundManager.instance.musicSources[25].volume = 0f;
			CSoundManager.instance.musicSources[26].volume = 0f;
			CSoundManager.instance.musicSources[27].volume = 0f;
			CSoundManager.instance.musicSources[28].volume = 0f;
			if (CSoundManager.instance.musicSources[29].volume < (NaturalLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[29].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[30].volume < (HumanCalmLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[30].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[31].volume < (HumanPanicLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[31].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
			if (CSoundManager.instance.musicSources[32].volume < (InfectionLayer - min) / range * CSoundManager.instance.MusicVolume)
			{
				CSoundManager.instance.musicSources[32].volume += soundChange * CSoundManager.instance.MusicVolume;
			}
		}
	}
}
