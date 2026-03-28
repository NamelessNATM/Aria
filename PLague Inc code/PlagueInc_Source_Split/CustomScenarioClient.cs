// Extracted from Monolith
public static class CustomScenarioClient
{
	public const string BaseUrl = "http://s.ndemiccreations.com/plague/scenarios";

	public static WWW MakeDownloadRequest(long scenarioId)
	{
		return new WWW("http://s.ndemiccreations.com/plague/scenarios_download?id=" + scenarioId);
	}

	public static WWW MakeUpdateRequest(long scenarioId, string dateUpdated)
	{
		return new WWW("http://s.ndemiccreations.com/plague/scenarios_play?id=" + scenarioId + "&dateUpdated=" + WWW.EscapeURL(dateUpdated));
	}

	public static WWW MakeVoteRequest(long scenarioId, int vote)
	{
		return new WWW("http://s.ndemiccreations.com/plague/scenarios_rate?id=" + scenarioId + "&rating=" + vote);
	}

	public static WWW MakeQueryRequest(CustomScenarioBrowserMode mode, int currentPage, int pageSize, string search = null, string category = null, string language = null)
	{
		string text = "http://s.ndemiccreations.com/plague/scenarios";
		text = text + "?count=" + pageSize;
		if (!string.IsNullOrEmpty(search))
		{
			text = text + "&search=" + WWW.EscapeURL(search);
		}
		if (currentPage > 1)
		{
			text = text + "&from=" + (currentPage - 1) * pageSize;
		}
		string text2 = "windows";
		text = text + "&platform=" + text2;
		switch (mode)
		{
		case CustomScenarioBrowserMode.Featured:
			text += "&tab=featured";
			break;
		case CustomScenarioBrowserMode.New:
			text += "&tab=new";
			break;
		case CustomScenarioBrowserMode.All:
			text += "&tab=all";
			break;
		}
		if (!string.IsNullOrEmpty(category))
		{
			text = text + "&category=" + WWW.EscapeURL(category);
		}
		if (!string.IsNullOrEmpty(language))
		{
			text = text + "&language=" + WWW.EscapeURL(language);
		}
		return new WWW(text);
	}

	public static WWW MakeFixedListRequest(int currentPage, int pageSize, IEnumerable<long> ids)
	{
		string text = "http://s.ndemiccreations.com/plague/scenarios";
		text = text + "?count=" + pageSize;
		if (currentPage > 1)
		{
			text = text + "&from=" + (currentPage - 1) * pageSize;
		}
		text += "&ids=";
		foreach (long id in ids)
		{
			text = text + id.ToString() + ',';
		}
		text = text.TrimEnd(',');
		return new WWW(text);
	}
}
