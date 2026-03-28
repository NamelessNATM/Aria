// Extracted from Monolith
public class IGameScreen : MonoBehaviour
{
	public float mfFadeOutTime = -1f;

	public float mfFadeInTime = -1f;

	public UIPanel mainPanel;

	[Header("Subscreens")]
	public List<IGameSubScreen> subScreens = new List<IGameSubScreen>();

	public List<IGameSubScreen> initialSubScreens = new List<IGameSubScreen>();

	internal List<IGameSubScreen> overrideSubScreens;

	private IDictionary<string, IGameSubScreen> subScreenLookup = new Dictionary<string, IGameSubScreen>();

	private IDictionary<string, IGameSubScreen> currentSubScreen = new Dictionary<string, IGameSubScreen>();

	internal bool reloadHistory;

	[Header("Camera Settings")]
	public CameraEffectController.ECameraEffectType cameraEffects;

	public List<string> enabledRenderEffectCameras = new List<string>();

	public bool enableZoomCamera;

	public virtual float Alpha
	{
		get
		{
			return mainPanel.alpha;
		}
		set
		{
			mainPanel.SetAlphaRecursive(value, rebuildList: false);
		}
	}

	public virtual void Initialise()
	{
		if (!mainPanel)
		{
			mainPanel = GetComponent<UIPanel>();
			if (!mainPanel)
			{
				mainPanel = base.transform.GetChild(0).GetComponent<UIPanel>();
				if (!mainPanel)
				{
					UnityEngine.Debug.Log(base.name + " has no main panel");
				}
			}
		}
		foreach (IGameSubScreen subScreen in subScreens)
		{
			if ((bool)subScreen)
			{
				subScreenLookup[subScreen.name] = subScreen;
				subScreen.gameScreen = this;
				subScreen.Initialise();
				subScreen.gameObject.SetActive(value: false);
			}
			else
			{
				UnityEngine.Debug.LogError(base.name + " has a missing subscreen.");
			}
		}
	}

	public virtual void Setup()
	{
		foreach (IGameSubScreen subScreen in subScreens)
		{
			if ((bool)subScreen)
			{
				subScreen.Setup();
			}
		}
	}

	public virtual void Refresh()
	{
		foreach (KeyValuePair<string, IGameSubScreen> item in currentSubScreen)
		{
			if ((bool)item.Value)
			{
				item.Value.Refresh();
			}
		}
	}

	public virtual void SetActive(bool b)
	{
		NGUITools.SetActive(base.gameObject, b);
		if (b)
		{
			if (reloadHistory)
			{
				reloadHistory = false;
				CUIManager.instance.GoBack();
				return;
			}
			if (overrideSubScreens == null)
			{
				overrideSubScreens = initialSubScreens;
			}
			SetActiveSubScreen(null);
			foreach (IGameSubScreen overrideSubScreen in overrideSubScreens)
			{
				SetActiveSubScreen(overrideSubScreen);
			}
			overrideSubScreens = null;
		}
		else
		{
			UITooltip.ShowText(null);
		}
	}

	public virtual void SetActiveSubScreen(IGameSubScreen subScreen)
	{
		if (subScreen != null)
		{
			string text = subScreen.category;
			if (string.IsNullOrEmpty(text))
			{
				text = "main";
			}
			if (currentSubScreen.ContainsKey(text) && (bool)currentSubScreen[text])
			{
				if (currentSubScreen[text] == subScreen)
				{
					return;
				}
				currentSubScreen[text].FadeOut();
			}
			subScreen.FadeIn();
			currentSubScreen[text] = subScreen;
			return;
		}
		foreach (KeyValuePair<string, IGameSubScreen> item in currentSubScreen)
		{
			if ((bool)item.Value)
			{
				item.Value.FadeOut();
			}
		}
		currentSubScreen.Clear();
	}

	public virtual void HideSubScreen(string category)
	{
		if (string.IsNullOrEmpty(category))
		{
			category = "main";
		}
		if (currentSubScreen.ContainsKey(category) && (bool)currentSubScreen[category])
		{
			currentSubScreen[category].FadeOut();
			currentSubScreen.Remove(category);
		}
	}

	public virtual IGameSubScreen GetActiveSubScreen(string category)
	{
		if (string.IsNullOrEmpty(category))
		{
			category = "main";
		}
		if (currentSubScreen.ContainsKey(category))
		{
			return currentSubScreen[category];
		}
		return null;
	}

	public IGameSubScreen GetActiveSubScreen()
	{
		return currentSubScreen.First().Value;
	}

	public virtual void ShowInitialSubScreen()
	{
		foreach (IGameSubScreen subScreen in subScreens)
		{
			if ((bool)subScreen)
			{
				if (initialSubScreens.Contains(subScreen))
				{
					SetActiveSubScreen(subScreen);
				}
				else
				{
					subScreen.SetActive(b: false);
				}
			}
			else
			{
				UnityEngine.Debug.LogError(base.name + " has a missing subscreen.");
			}
		}
	}

	public virtual IGameSubScreen GetSubScreen(string name)
	{
		if (subScreenLookup.ContainsKey(name))
		{
			return subScreenLookup[name];
		}
		return null;
	}

	public void HideAllSubScreens()
	{
		List<string> list = new List<string>(currentSubScreen.Keys);
		foreach (string item in list)
		{
			HideSubScreen(item);
		}
	}

	public void DestroySelf()
	{
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}
}
