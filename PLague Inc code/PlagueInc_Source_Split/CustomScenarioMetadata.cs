// Extracted from Monolith
public class CustomScenarioMetadata
{
	public const string JsonDateFormat = "MM/dd/yyyy HH::mm::ss";

	public long Id;

	public string Title;

	public string Description;

	public string IconUrl;

	public string[] Tags;

	public string Author;

	public DateTime DateCreated;

	public DateTime DateUpdated;

	public float Score;

	public int VoteUps;

	public int VoteDowns;

	public bool IsFeatured;

	public string UploadReason;

	public CustomScenarioVisibility Visibility;

	public static readonly List<string> CategoryTags = new List<string> { "Real Disease", "Horror", "Sci-Fi", "Humour", "Fantasy", "Unusual" };

	public static readonly List<string> CategoryTagStrings = new List<string> { "FE_Tag_Real_Disease", "FE_Tag_Horror", "FE_Tag_Scifi", "FE_Tag_Humour", "FE_Tag_Fantasy", "FE_Tag_Unusual" };

	public static CustomScenarioMetadata FromJson(JSONNode json)
	{
		CustomScenarioMetadata customScenarioMetadata = new CustomScenarioMetadata();
		customScenarioMetadata.Id = long.Parse(json["uniqId"]);
		customScenarioMetadata.Title = json["title"];
		customScenarioMetadata.Description = json["description"];
		customScenarioMetadata.IconUrl = json["iconUrl"];
		JSONArray asArray = json["tags"].AsArray;
		customScenarioMetadata.Tags = new string[asArray.Count];
		for (int i = 0; i < asArray.Count; i++)
		{
			customScenarioMetadata.Tags[i] = asArray[i];
		}
		customScenarioMetadata.Author = json["author"];
		string text = json["dateCreated"];
		string text2 = json["dateUpdated"];
		if (!string.IsNullOrEmpty(text))
		{
			customScenarioMetadata.DateCreated = DateTime.ParseExact(text, "MM/dd/yyyy HH::mm::ss", CultureInfo.InvariantCulture);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			customScenarioMetadata.DateUpdated = DateTime.ParseExact(text2, "MM/dd/yyyy HH::mm::ss", CultureInfo.InvariantCulture);
		}
		customScenarioMetadata.Score = json["score"].AsFloat;
		customScenarioMetadata.VoteUps = json["voteUps"].AsInt;
		customScenarioMetadata.VoteDowns = json["voteDowns"].AsInt;
		customScenarioMetadata.IsFeatured = json["featured"].AsInt != 0;
		customScenarioMetadata.UploadReason = json["uploadReason"];
		customScenarioMetadata.Visibility = (CustomScenarioVisibility)json["visibility"].AsInt;
		return customScenarioMetadata;
	}
}
