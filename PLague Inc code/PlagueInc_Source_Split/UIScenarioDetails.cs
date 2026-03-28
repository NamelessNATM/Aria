// Extracted from Monolith
public class UIScenarioDetails : MonoBehaviour
{
	public UILabel scenarioNameTitleLabel;

	public UILabel authorNameLabel;

	public UILabel versionNumberLabel;

	public UILabel dateLabel;

	public UISprite scenarioIconSprite;

	public UITexture scenarioIconTexture;

	public UITable settingsTable;

	public UILabel scenarioDescriptionLabel;

	public GameObject settingsListPanel;

	public UIToggle rateDownToggle;

	public UIToggle rateUpToggle;

	public UIDraggablePanel scrollPanel;

	public List<GameObject> disabledObjects;

	public List<GameObject> enabledObjects;

	public ulong publishID;

	public bool isSubscribed;

	internal string authorName;

	internal string scenarioTitle;

	[Header("Description and Tag tabs")]
	public GameObject tabDescriptionGameObject;

	public GameObject tagTabGameObject;

	public UITable tagMainTable;

	public UITable languageTagsSubTable;

	public UITable categoryTagsSubTable;

	public UITable otherSubTable;

	public GameObject tagLabelPrefab;

	public UIButton showDescriptionTabButton;

	public UIButton showTagsTabButton;

	private List<GameObject> categoryTagObjects;

	private List<GameObject> languageTagObjects;

	private List<GameObject> otherTagObjects;

	public void Initialize()
	{
		categoryTagObjects = new List<GameObject>();
		languageTagObjects = new List<GameObject>();
		otherTagObjects = new List<GameObject>();
		tagTabGameObject.SetActive(value: false);
		tabDescriptionGameObject.SetActive(value: false);
		EventDelegate.Set(showDescriptionTabButton.onClick, OnDescriptionTabButtonClick);
		EventDelegate.Set(showTagsTabButton.onClick, OnTagsTabButtonClick);
	}

	public void SetVote(int vote)
	{
		if (vote > 0)
		{
			rateUpToggle.Set(state: true);
			rateDownToggle.Set(state: false);
		}
		else if (vote < 0)
		{
			rateDownToggle.Set(state: true);
			rateUpToggle.Set(state: false);
		}
		else
		{
			rateUpToggle.Set(state: false);
			rateDownToggle.Set(state: false);
		}
	}

	public void SetSubscribed(bool subscribed)
	{
		isSubscribed = subscribed;
	}

	public void SetState(bool refreshing = true)
	{
		foreach (GameObject disabledObject in disabledObjects)
		{
			disabledObject.SetActive(!refreshing);
		}
		foreach (GameObject enabledObject in enabledObjects)
		{
			enabledObject.SetActive(refreshing);
		}
		if (refreshing)
		{
			tagTabGameObject.SetActive(value: false);
			tabDescriptionGameObject.SetActive(value: false);
		}
		else
		{
			tabDescriptionGameObject.SetActive(value: true);
			tagTabGameObject.SetActive(value: false);
		}
	}

	public void SetAuthorName(string authorName)
	{
		this.authorName = authorName;
		authorNameLabel.text = authorName;
	}

	public void SetScenarioDetails(string scenarioName, string scenarioDetails, string versionNumber, string date, Texture scenarioIcon, bool isLocal, bool isNdemic, IList<string> tags = null)
	{
		scenarioTitle = scenarioName;
		scenarioNameTitleLabel.text = scenarioName;
		scenarioDescriptionLabel.text = scenarioDetails;
		scrollPanel.verticalScrollBar.value = 0f;
		versionNumberLabel.gameObject.SetActive(value: false);
		dateLabel.gameObject.SetActive(value: false);
		scenarioIconSprite.gameObject.SetActive(value: false);
		scenarioIconTexture.mainTexture = scenarioIcon;
		rateUpToggle.gameObject.SetActive(!isLocal && !isNdemic);
		rateDownToggle.gameObject.SetActive(!isLocal && !isNdemic);
		if (tags != null)
		{
			List<string> languageTags = CLocalisationManager.GetLanguages().ToList();
			List<string> list = tags.Where((string t) => CSCategoryTags.categoryTags.Contains(t, StringComparer.CurrentCultureIgnoreCase)).ToList();
			List<string> list2 = tags.Where((string t) => languageTags.Contains(t, StringComparer.CurrentCultureIgnoreCase)).ToList();
			List<string> list3 = new List<string>();
			list3.AddRange(list);
			list3.AddRange(list2);
			List<string> list4 = tags.Except(list3).ToList();
			list2.RemoveAll((string s) => string.IsNullOrEmpty(s));
			list4.RemoveAll((string s) => string.IsNullOrEmpty(s));
			list.RemoveAll((string s) => string.IsNullOrEmpty(s));
			foreach (GameObject categoryTagObject in categoryTagObjects)
			{
				UnityEngine.Object.DestroyImmediate(categoryTagObject);
			}
			foreach (GameObject languageTagObject in languageTagObjects)
			{
				UnityEngine.Object.DestroyImmediate(languageTagObject);
			}
			foreach (GameObject otherTagObject in otherTagObjects)
			{
				UnityEngine.Object.DestroyImmediate(otherTagObject);
			}
			categoryTagObjects.Clear();
			languageTagObjects.Clear();
			otherTagObjects.Clear();
			foreach (string item in list)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(tagLabelPrefab);
				gameObject.transform.parent = categoryTagsSubTable.transform;
				gameObject.transform.localScale = Vector3.one;
				categoryTagObjects.Add(gameObject);
				UILabel component = gameObject.GetComponent<UILabel>();
				component.SetText(item);
			}
			foreach (string item2 in list2)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(tagLabelPrefab);
				gameObject2.transform.parent = languageTagsSubTable.transform;
				gameObject2.transform.localScale = Vector3.one;
				languageTagObjects.Add(gameObject2);
				UILabel component2 = gameObject2.GetComponent<UILabel>();
				component2.SetText(item2);
			}
			foreach (string item3 in list4)
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate(tagLabelPrefab);
				gameObject3.transform.parent = otherSubTable.transform;
				gameObject3.transform.localScale = Vector3.one;
				otherTagObjects.Add(gameObject3);
				UILabel component3 = gameObject3.GetComponent<UILabel>();
				component3.SetText(item3);
			}
		}
		categoryTagsSubTable.repositionNow = true;
		categoryTagsSubTable.onReposition = delegate
		{
			languageTagsSubTable.repositionNow = true;
		};
		languageTagsSubTable.onReposition = delegate
		{
			otherSubTable.repositionNow = true;
		};
		otherSubTable.onReposition = delegate
		{
			tagMainTable.repositionNow = true;
		};
	}

	public void SetScenarioDetails(CustomScenarioMetadata scenario, Texture scenarioIcon)
	{
		scenarioNameTitleLabel.text = scenario.Title;
		scenarioDescriptionLabel.text = scenario.Description;
		scrollPanel.verticalScrollBar.value = 0f;
		dateLabel.text = scenario.DateUpdated.ToString("yyyy-MM-dd HH:mm");
		if (scenarioIcon == null)
		{
			scenarioIconSprite.gameObject.SetActive(value: true);
			scenarioIconTexture.gameObject.SetActive(value: false);
		}
		else
		{
			scenarioIconSprite.gameObject.SetActive(value: false);
			scenarioIconTexture.gameObject.SetActive(value: true);
			scenarioIconTexture.material.mainTexture = scenarioIcon;
		}
		if (scenario.Tags != null)
		{
			List<string> list = new List<string>(CLocalisationManager.GetLanguages());
			List<int> list2 = new List<int>();
			string[] tags = scenario.Tags;
			foreach (string item in tags)
			{
				int num = CustomScenarioMetadata.CategoryTags.IndexOf(item);
				if (num != -1)
				{
					list2.Add(num);
				}
			}
			List<string> list3 = new List<string>();
			string[] tags2 = scenario.Tags;
			string curTag;
			for (int j = 0; j < tags2.Length; j++)
			{
				curTag = tags2[j];
				string text = list.Find((string L) => L.Equals(curTag, StringComparison.InvariantCultureIgnoreCase));
				if (text != null)
				{
					list3.Add(text);
				}
			}
			foreach (GameObject categoryTagObject in categoryTagObjects)
			{
				UnityEngine.Object.DestroyImmediate(categoryTagObject);
			}
			foreach (GameObject languageTagObject in languageTagObjects)
			{
				UnityEngine.Object.DestroyImmediate(languageTagObject);
			}
			categoryTagObjects.Clear();
			languageTagObjects.Clear();
			foreach (int item2 in list2)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(tagLabelPrefab);
				gameObject.transform.parent = categoryTagsSubTable.transform;
				gameObject.transform.localScale = Vector3.one;
				categoryTagObjects.Add(gameObject);
				UILabel component = gameObject.GetComponent<UILabel>();
				component.SetText(CLocalisationManager.GetText(CustomScenarioMetadata.CategoryTagStrings[item2]));
			}
			foreach (string item3 in list3)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(tagLabelPrefab);
				gameObject2.transform.parent = languageTagsSubTable.transform;
				gameObject2.transform.localScale = Vector3.one;
				languageTagObjects.Add(gameObject2);
				UILabel component2 = gameObject2.GetComponent<UILabel>();
				component2.SetText(CLocalisationManager.GetLanguageNameLocalised(item3));
			}
		}
		categoryTagsSubTable.repositionNow = true;
		categoryTagsSubTable.onReposition = delegate
		{
			languageTagsSubTable.repositionNow = true;
		};
		languageTagsSubTable.onReposition = delegate
		{
			tagMainTable.repositionNow = true;
		};
	}

	private void OnDescriptionTabButtonClick()
	{
		tagTabGameObject.SetActive(value: false);
		tabDescriptionGameObject.SetActive(value: true);
	}

	private void OnTagsTabButtonClick()
	{
		tagTabGameObject.SetActive(value: true);
		tabDescriptionGameObject.SetActive(value: false);
	}
}
