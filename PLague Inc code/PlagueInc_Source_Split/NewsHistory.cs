// Extracted from Monolith
public class NewsHistory : MonoBehaviour
{
	private const int MAX_NEWS = 200;

	private List<GameObject> newsObjects = new List<GameObject>();

	private List<NewsDateObject> dateObjects = new List<NewsDateObject>();

	public GameObject newsTemplate;

	public GameObject dateTemplate;

	public UIScrollBar newsSlider;

	public UITable newsItemParent;

	public GameObject iconContract;

	public GameObject iconExpand;

	private Animator mpAnimator;

	private bool mbIsDisplayingNews;

	private string mDate = string.Empty;

	private int mnDates;

	private int mnNews;

	private int mnTotalNews;

	private int mnGameSpeed;

	public NewsDateObject currentDate;

	private UIPanel newsPanel;

	private Vector4 panelClipRange;

	private Vector3 panelOffset;

	private float lastSliderVal;

	public bool isActive => mbIsDisplayingNews;

	private void Awake()
	{
		newsPanel = GetComponentInChildren<UIPanel>();
		if (newsPanel != null)
		{
			panelClipRange = newsPanel.clipRange;
			panelOffset = newsPanel.transform.localPosition;
		}
	}

	public void Init()
	{
		mpAnimator = GetComponent<Animator>();
		mbIsDisplayingNews = false;
		ResetClipping();
		Hide();
	}

	private void ResetClipping()
	{
		if (newsPanel != null)
		{
			newsPanel.clipRange = panelClipRange;
			newsPanel.transform.localPosition = panelOffset;
		}
	}

	public void ToggleNews(CActionManager.ActionType type)
	{
		UnityEngine.Debug.Log("TOGGLE NEWS: " + type);
		if (type == CActionManager.ActionType.START && (!CUIManager.instance.GetOpenOverlay(out var overlay) || overlay.GetType() != typeof(MultiplayerResultOverlay)))
		{
			ToggleNews();
		}
	}

	public void ToggleNews()
	{
		if ((CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive(string.Empty) && !TutorialSystem.IsModuleActive("25A") && !TutorialSystem.IsModuleActive("26B")) || TutorialSystem.IsModuleSectionActive("Controlling Time/Pausing"))
		{
			return;
		}
		mbIsDisplayingNews = !mbIsDisplayingNews;
		if (!CGameManager.IsMultiplayerGame)
		{
			CGameManager.SetPaused(mbIsDisplayingNews);
		}
		if (mbIsDisplayingNews)
		{
			if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleSectionComplete("Getting DNA"))
			{
				if (TutorialSystem.IsModuleActive("25A"))
				{
					PIETutorialSystem pIETutorialSystem = (PIETutorialSystem)TutorialSystem.Instance;
					pIETutorialSystem.StartCoroutine(pIETutorialSystem.UpdateTutorial());
				}
				else
				{
					TutorialSystem.MarkModuleComplete("25A");
					TutorialSystem.CheckModule(() => true, "26A", updateSection: true);
				}
			}
			base.gameObject.SetActive(value: true);
			iconContract.SetActive(value: true);
			iconExpand.SetActive(value: false);
			if (mpAnimator.GetComponent<Animation>().isPlaying)
			{
				float time = mpAnimator.GetComponent<Animation>()["News_Expanded_Out"].time - mpAnimator.GetComponent<Animation>()["News_Expanded_In"].time;
				mpAnimator.GetComponent<Animation>()["News_Expanded_In"].clip.SampleAnimation(base.gameObject, time);
				mpAnimator.Play("News_Expanded_In");
			}
			StartCoroutine(RepositionItems());
		}
		else
		{
			if (CGameManager.gameType == IGame.GameType.Tutorial && TutorialSystem.IsModuleActive("26B"))
			{
				PIETutorialSystem pIETutorialSystem2 = (PIETutorialSystem)TutorialSystem.Instance;
				pIETutorialSystem2.StartCoroutine(pIETutorialSystem2.UpdateTutorial());
			}
			UnityEngine.Debug.Log("EXPAND OUT");
			mpAnimator.Play("News_Expanded_Out");
			iconContract.SetActive(value: false);
			iconExpand.SetActive(value: true);
		}
	}

	private IEnumerator RepositionItems()
	{
		yield return null;
		for (int i = 0; i < dateObjects.Count; i++)
		{
			dateObjects[i].newsParent.Reposition();
		}
		newsItemParent.Reposition();
		newsSlider.value = 0f;
		lastSliderVal = 0f;
	}

	public void SetInactivate()
	{
		Invoke("Hide", 0f);
	}

	private void Hide()
	{
		mpAnimator.StopPlayback();
		base.gameObject.SetActive(value: false);
		mbIsDisplayingNews = false;
	}

	public void AddNewsHistory(IGame.NewsItem news, string date)
	{
		lastSliderVal = newsSlider.value;
		if (currentDate == null || date != mDate)
		{
			mDate = date;
			mnDates++;
			if (currentDate != null)
			{
				currentDate.newsParent.ForceReposition();
			}
			currentDate = NGUITools.AddChild(newsItemParent.gameObject, dateTemplate).GetComponent<NewsDateObject>();
			currentDate.SetData(date);
			currentDate.transform.localScale = Vector3.one;
			currentDate.name = mnDates.ToString("D6") + "_Date";
			dateObjects.Add(currentDate);
			mnNews = 0;
		}
		GameObject gameObject = NGUITools.AddChild(currentDate.newsParent.gameObject, newsTemplate);
		gameObject.GetComponent<NewsHistoryObject>().News = news;
		gameObject.transform.localScale = Vector3.one;
		gameObject.name = (1000 - mnNews).ToString("D6") + "_News";
		newsObjects.Add(gameObject);
		mnTotalNews++;
		while (mnTotalNews > 200)
		{
			while (mnTotalNews > 200)
			{
				mnTotalNews -= dateObjects[0].newsParent.transform.childCount;
				UnityEngine.Object.Destroy(dateObjects[0].gameObject);
				dateObjects.RemoveAt(0);
			}
		}
	}

	public void Reposition()
	{
		currentDate.newsParent.ForceReposition();
		newsItemParent.Reposition();
		if (!mbIsDisplayingNews || CGameManager.game.ActualSpeed <= 0)
		{
			newsSlider.value = 0f;
		}
	}

	public void CleanUp()
	{
		for (int i = 0; i < dateObjects.Count; i++)
		{
			UnityEngine.Object.Destroy(dateObjects[i].gameObject);
		}
		dateObjects.Clear();
		newsObjects.Clear();
		mnTotalNews = 0;
		mnDates = 0;
		mnNews = 0;
	}
}
