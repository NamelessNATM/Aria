// Extracted from Monolith
public class ScenarioButton : MonoBehaviour
{
	public UISprite[] rating;

	public UILabel title;

	public UISprite scenarioIcon;

	public UITexture scenarioIconCustom;

	public GameObject lockedSprite;

	public GameObject unlockedSprite;

	public GameObject ratingIconParent;

	public UILabel unlockText;

	public ScenarioInformation scenario;

	public string filePath;

	public CControllerCursorAnchor cursorAnchor;

	private bool m_isLocked;

	private static List<ScenarioButton> mBuffer = new List<ScenarioButton>();

	private static List<ScenarioButton> mCustomBuffer = new List<ScenarioButton>();

	public bool IsLocked => m_isLocked;

	public static void Recycle(ScenarioButton scenario, bool custom)
	{
		if (!(scenario == null))
		{
			scenario.transform.parent = null;
			scenario.gameObject.SetActive(value: false);
			if (custom)
			{
				mCustomBuffer.Add(scenario);
			}
			else
			{
				mBuffer.Add(scenario);
			}
		}
	}

	public static ScenarioButton Create(ScenarioButton template, bool custom)
	{
		ScenarioButton result = null;
		if (!custom && mBuffer.Count > 0)
		{
			result = mBuffer[0];
			mBuffer.RemoveAt(0);
		}
		else if (custom && mCustomBuffer.Count > 0)
		{
			result = mCustomBuffer[0];
			mCustomBuffer.RemoveAt(0);
		}
		else if (template != null)
		{
			result = UnityEngine.Object.Instantiate(template);
		}
		return result;
	}

	public int SetScenario(ScenarioInformation si, string fp, bool locked, bool custom)
	{
		filePath = fp;
		scenario = si;
		if (custom)
		{
			title.text = scenario.scenTitle;
		}
		else
		{
			title.text = CLocalisationManager.GetText(scenario.scenTitle);
		}
		m_isLocked = locked;
		UpdateLockIcon();
		UpdateLockMessage();
		if (si.customScenIcon != null && (bool)scenarioIconCustom)
		{
			NGUITools.SetActive(scenarioIcon.gameObject, state: false);
			NGUITools.SetActive(scenarioIconCustom.gameObject, state: true);
			scenarioIconCustom.mainTexture = si.customScenIcon;
		}
		else
		{
			NGUITools.SetActive(scenarioIcon.gameObject, state: true);
			if ((bool)scenarioIconCustom)
			{
				NGUITools.SetActive(scenarioIconCustom.gameObject, state: true);
			}
			scenarioIcon.spriteName = si.scenIcon + "_small";
		}
		int[] scenarioStars = CNetworkManager.network.LocalPlayerInfo.GetScenarioStars(si);
		int num = 0;
		for (int i = 0; i < rating.Length; i++)
		{
			num += scenarioStars[i] + 1;
			rating[i].spriteName = CGameManager.GetDifficultyIcon(scenarioStars[i]);
		}
		return num;
	}

	private void UpdateLockIcon()
	{
		lockedSprite.SetActive(m_isLocked);
		unlockedSprite.SetActive(!m_isLocked);
	}

	private void UpdateLockMessage()
	{
		if (m_isLocked)
		{
			unlockText.gameObject.SetActive(value: true);
			unlockText.SetText(CLocalisationManager.GetText("IG_Official_Scenarios_Locked_Text"));
		}
		else
		{
			unlockText.gameObject.SetActive(value: false);
		}
	}
}
