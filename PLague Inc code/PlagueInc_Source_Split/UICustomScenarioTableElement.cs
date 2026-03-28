// Extracted from Monolith
public class UICustomScenarioTableElement : MonoBehaviour
{
	[Header("UI elements")]
	public UIButton button;

	public UILabel scenarioNameLabel;

	public UISprite subscribedSprite;

	public UISprite featuredContentSprite;

	public GameObject emptyRatingObject;

	public GameObject ratingObject;

	public UIToggle toggle;

	public UITexture thumbnailTexture;

	public ulong publishedFileID;

	private string filename;

	public bool isMine;

	public bool isSubscribed;

	public ScenarioInformation scenarioInformation;

	public CustomScenarioMetadata metadata;

	private static List<UICustomScenarioTableElement> objectPool = new List<UICustomScenarioTableElement>();

	public Texture ThumbnailTexture
	{
		get
		{
			return thumbnailTexture.mainTexture;
		}
		set
		{
			thumbnailTexture.mainTexture = value;
		}
	}

	public UITexture ThumbnailUITexture
	{
		get
		{
			return thumbnailTexture;
		}
		set
		{
			thumbnailTexture = value;
		}
	}

	public void ShowThumbnail(Texture2D texture)
	{
		thumbnailTexture.material.mainTexture = texture;
		StartCoroutine(FadeThumbNail());
	}

	public IEnumerator FadeThumbNail()
	{
		while (ThumbnailUITexture.alpha < 0.4f)
		{
			ThumbnailUITexture.alpha += 0.01f;
			yield return null;
		}
	}

	public void PopulateWithData(ulong publishedFileID, string title, int rating, bool isSubscribed, bool isFeatured, bool isLocal, string fname = "", ScenarioInformation scenarioInformation = null)
	{
		metadata = null;
		this.scenarioInformation = scenarioInformation;
		this.publishedFileID = publishedFileID;
		thumbnailTexture.mainTexture = null;
		thumbnailTexture.alpha = 0f;
		StopAllCoroutines();
		toggle.Set(state: false);
		scenarioNameLabel.text = title;
		subscribedSprite.gameObject.SetActive(isSubscribed);
		SetSubscribed(isSubscribed);
		featuredContentSprite.gameObject.SetActive(isFeatured);
		SetRating(Mathf.CeilToInt(rating * 5));
		filename = fname;
		if (isLocal)
		{
			for (int i = 0; i < ratingObject.transform.childCount; i++)
			{
				ratingObject.transform.GetChild(i).gameObject.SetActive(value: false);
			}
			for (int j = 0; j < emptyRatingObject.transform.childCount; j++)
			{
				emptyRatingObject.transform.GetChild(j).gameObject.SetActive(value: false);
			}
			featuredContentSprite.gameObject.SetActive(value: false);
			subscribedSprite.gameObject.SetActive(value: false);
		}
		else
		{
			for (int k = 0; k < emptyRatingObject.transform.childCount; k++)
			{
				emptyRatingObject.transform.GetChild(k).gameObject.SetActive(value: true);
			}
			SetRating(rating);
		}
	}

	public void PopulateWithData(CustomScenarioMetadata metadata)
	{
		this.metadata = metadata;
		thumbnailTexture.alpha = 0f;
		StopAllCoroutines();
		toggle.Set(state: false);
		scenarioNameLabel.text = metadata.Title;
		featuredContentSprite.gameObject.SetActive(metadata.IsFeatured);
		int rating = -1;
		if (metadata.VoteUps + metadata.VoteDowns > 25)
		{
			rating = Mathf.CeilToInt(metadata.Score * 5f);
		}
		SetRating(rating);
	}

	public void SetRating(int rating)
	{
		for (int i = 0; i < ratingObject.transform.childCount; i++)
		{
			ratingObject.transform.GetChild(i).gameObject.SetActive(rating > i);
		}
	}

	public bool IsLocal()
	{
		return !string.IsNullOrEmpty(filename);
	}

	public void SetSubscribed(bool state)
	{
		subscribedSprite.gameObject.SetActive(state);
		isSubscribed = state;
	}

	public string GetFilename()
	{
		return filename;
	}

	public static void PoolObject(UICustomScenarioTableElement ob)
	{
		ob.thumbnailTexture.mainTexture = null;
		ob.thumbnailTexture.alpha = 0f;
		ob.StopAllCoroutines();
		ob.gameObject.SetActive(value: false);
		objectPool.Add(ob);
	}

	public static UICustomScenarioTableElement CreateObject(UICustomScenarioTableElement prefab)
	{
		UICustomScenarioTableElement uICustomScenarioTableElement;
		if (objectPool.Count > 0)
		{
			uICustomScenarioTableElement = objectPool[0];
			objectPool.RemoveAt(0);
			uICustomScenarioTableElement.gameObject.SetActive(value: true);
		}
		else
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab.gameObject);
			uICustomScenarioTableElement = gameObject.GetComponent<UICustomScenarioTableElement>();
		}
		return uICustomScenarioTableElement;
	}
}
