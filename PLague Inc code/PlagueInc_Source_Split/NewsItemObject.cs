// Extracted from Monolith
public class NewsItemObject : MonoBehaviour
{
	public delegate void OnFinishMovement();

	private UILabel mpNewsText;

	private float mfTarget;

	public float offset;

	public float speed = 100f;

	private IGame.NewsItem mpNewsItem;

	public OnFinishMovement onFinishMovement;

	public bool IsDisplaying => base.enabled;

	public IGame.NewsItem NewsItemData => mpNewsItem;

	private void Awake()
	{
		base.enabled = false;
		mpNewsText = GetComponent<UILabel>();
		CLocalisationManager.languageChangeEvent += LanguageChanged;
	}

	public void SetNewsItem(IGame.NewsItem news)
	{
		if (mpNewsText == null)
		{
			return;
		}
		NGUITools.SetActive(mpNewsText.gameObject, state: true);
		mpNewsItem = news;
		string tagName = null;
		if (news.disease != null && news.disease.techEvolved.Count > 0)
		{
			if (news.disease.history[news.disease.history.Count - 1] is TechHistory techHistory)
			{
				Technology technology = news.disease.GetTechnology(techHistory.id);
				tagName = CLocalisationManager.GetText(technology.name);
			}
		}
		else
		{
			tagName = CLocalisationManager.GetText("IG_No_Evolution");
		}
		string text = CLocalisationManager.GetParameterisedText(mpNewsItem.news, news.diseases, news.countries);
		if (news.country != null)
		{
			text = text.Replace("%C", CLocalisationManager.GetText(news.country.name));
		}
		if (news.disease != null)
		{
			text = text.Replace("%D", news.disease.name);
		}
		text = text.Replace("%E", CLocalisationManager.GetText(tagName));
		mpNewsText.text = text;
		base.transform.localPosition = Vector3.zero;
		mfTarget = offset - mpNewsText.localSize.x;
		base.enabled = true;
	}

	public void StopNewsItem()
	{
		base.enabled = false;
		if (mpNewsText != null)
		{
			NGUITools.SetActive(mpNewsText.gameObject, state: false);
		}
	}

	private void Update()
	{
		if ((bool)CGameManager.game)
		{
			base.transform.localPosition += Vector3.left * speed * CGameManager.game.DeltaGameTime;
			if (base.transform.localPosition.x < mfTarget && onFinishMovement != null)
			{
				base.enabled = false;
				NGUITools.SetActive(mpNewsText.gameObject, state: false);
				onFinishMovement();
			}
		}
	}

	public void Destroy()
	{
		CLocalisationManager.languageChangeEvent -= LanguageChanged;
	}

	private void LanguageChanged(string language, string code)
	{
		if (mpNewsItem != null)
		{
			SetNewsItem(mpNewsItem);
		}
	}
}
