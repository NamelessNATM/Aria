// Extracted from Monolith
public class NewsHistoryObject : MonoBehaviour
{
	public UILabel newsText;

	public UISprite newsSprite;

	private IGame.NewsItem news;

	private Dictionary<int, string> prioritySprites = new Dictionary<int, string>
	{
		{ 0, "News_Bar_Realistic" },
		{ 1, "News_Bar_Normal" },
		{ 2, "News_Bar_Medium" },
		{ 3, "News_Bar_Important" }
	};

	public IGame.NewsItem News
	{
		get
		{
			return news;
		}
		set
		{
			news = value;
			if (!prioritySprites.TryGetValue(news.priority, out var value2))
			{
				value2 = prioritySprites[0];
			}
			newsSprite.spriteName = value2;
			newsSprite.MarkAsChanged();
			ChangeLanguage();
		}
	}

	public void Awake()
	{
		CLocalisationManager.languageChangeEvent += ChangeLanguage;
	}

	public void OnDestroy()
	{
		CLocalisationManager.languageChangeEvent -= ChangeLanguage;
	}

	private void ChangeLanguage(string language = null, string code = null)
	{
		string text = CLocalisationManager.GetParameterisedText(News.news, News.diseases, News.countries);
		string tagName = null;
		if (News.disease != null && News.disease.techEvolved.Count > 0)
		{
			if (News.disease.history[News.disease.history.Count - 1] is TechHistory techHistory)
			{
				Technology technology = News.disease.GetTechnology(techHistory.id);
				tagName = CLocalisationManager.GetText(technology.name);
			}
		}
		else
		{
			tagName = CLocalisationManager.GetText("IG_No_Evolution");
		}
		if (News.country != null)
		{
			text = text.Replace("%C", CLocalisationManager.GetText(News.country.name));
		}
		if (News.disease != null)
		{
			text = text.Replace("%D", News.disease.name);
		}
		text = text.Replace("%E", CLocalisationManager.GetText(tagName));
		newsText.text = text;
	}
}
