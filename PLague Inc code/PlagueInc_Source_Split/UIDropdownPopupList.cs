// Extracted from Monolith
public class UIDropdownPopupList : MonoBehaviour
{
	public UIDropdownPopupElement prefabElement;

	public UIDropdownPopupHeader prefabHeader;

	public UILabel titleLabel;

	public UILabelAutotranslate titleLabelTranslate;

	public UITable containerTable;

	public UIDraggablePanel dragPanel;

	public UIPanel panel;

	public GameObject dropdownContainer;

	public UIButton toggleButton;

	public bool autoTranslate;

	private bool isInitialised;

	private int ids;

	private List<UIDropdownPopupElement> elements = new List<UIDropdownPopupElement>();

	private List<UIDropdownPopupHeader> headers = new List<UIDropdownPopupHeader>();

	private List<GameObject> contents = new List<GameObject>();

	public List<EventDelegate> onSelect = new List<EventDelegate>();

	public static UIDropdownPopupElement current;

	private static List<UIDropdownPopupList> popups = new List<UIDropdownPopupList>();

	private void Awake()
	{
		Init();
	}

	private void OnEnable()
	{
		SetActive(b: false);
	}

	private void Init()
	{
		if (isInitialised)
		{
			return;
		}
		isInitialised = true;
		if (titleLabelTranslate == null)
		{
			UnityEngine.Debug.LogWarning($"titleLabelTranslate=null on {base.name}", this);
		}
		else
		{
			titleLabelTranslate.enabled = autoTranslate;
		}
		AddToList(this);
		if ((bool)prefabElement)
		{
			prefabElement.gameObject.SetActive(value: false);
		}
		else
		{
			UIDropdownPopupElement[] componentsInChildren = GetComponentsInChildren<UIDropdownPopupElement>();
			if (componentsInChildren.Length > 0)
			{
				prefabElement = componentsInChildren[0];
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (i == 0)
				{
					componentsInChildren[i].gameObject.SetActive(value: false);
					componentsInChildren[i].gameObject.name = "Prefab Element";
				}
				else
				{
					UnityEngine.Object.Destroy(componentsInChildren[i].gameObject);
				}
			}
		}
		if ((bool)prefabHeader)
		{
			prefabHeader.gameObject.SetActive(value: false);
		}
		else
		{
			UIDropdownPopupHeader[] componentsInChildren2 = GetComponentsInChildren<UIDropdownPopupHeader>();
			if (componentsInChildren2.Length > 0)
			{
				prefabHeader = componentsInChildren2[0];
			}
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				if (j == 0)
				{
					componentsInChildren2[j].gameObject.SetActive(value: false);
					componentsInChildren2[j].gameObject.name = "Prefab Header";
				}
				else
				{
					UnityEngine.Object.Destroy(componentsInChildren2[j].gameObject);
				}
			}
		}
		EventDelegate.Add(toggleButton.onClick, OnClickToggle);
		NGUITools.SetActive(dropdownContainer, state: false);
	}

	public void AddHeader(string title)
	{
		Init();
		GameObject gameObject = NGUITools.AddChild(containerTable.gameObject, prefabHeader.gameObject);
		gameObject.name = contents.Count + 1 + " - Header - " + title;
		gameObject.SetActive(value: true);
		UIDropdownPopupHeader component = gameObject.GetComponent<UIDropdownPopupHeader>();
		component.SetTitle(title, autoTranslate);
		component.name = ids.ToString("00");
		contents.Add(component.gameObject);
		headers.Add(component);
		ids++;
	}

	public void AddElement(string name, bool active = true, string value = null)
	{
		if (value == null)
		{
			value = name;
		}
		Init();
		GameObject gameObject = NGUITools.AddChild(containerTable.gameObject, prefabElement.gameObject);
		gameObject.name = contents.Count + 1 + " - Element - " + value;
		gameObject.SetActive(value: true);
		UIDropdownPopupElement component = gameObject.GetComponent<UIDropdownPopupElement>();
		component.SetName(name, autoTranslate);
		component.SetValue(value);
		component.SetActive(active);
		component.list = this;
		component.name = ids.ToString("00");
		contents.Add(component.gameObject);
		elements.Add(component);
		ids++;
	}

	public void OnClickToggle()
	{
		SetActive(!dropdownContainer.activeInHierarchy);
	}

	public void SetActive(bool b)
	{
		if (b)
		{
			CloseLists();
			containerTable.Reposition();
		}
		NGUITools.SetActive(dropdownContainer, b);
		UITooltip.Suppressed = b;
	}

	public void Clear()
	{
		for (int i = 0; i < contents.Count; i++)
		{
			UnityEngine.Object.Destroy(contents[i].gameObject);
		}
	}

	public void Reposition()
	{
		containerTable.Reposition();
		NGUITools.SetActive(dropdownContainer, state: false);
	}

	public void OnSelectElement(UIDropdownPopupElement element)
	{
		current = element;
		EventDelegate.Execute(onSelect);
		if (autoTranslate)
		{
			titleLabelTranslate.SetInitialText(element.elementText);
		}
		else
		{
			titleLabel.text = element.elementText;
		}
		current = null;
		NGUITools.SetActive(dropdownContainer, state: false);
	}

	public void AddListElements(string header, List<string> elementNames, List<string> elementValues = null)
	{
		if (elementNames != null && elementNames.Count != 0)
		{
			if (!string.IsNullOrEmpty(header))
			{
				AddHeader(header);
			}
			for (int i = 0; i < elementNames.Count; i++)
			{
				AddElement(elementNames[i], active: true, elementValues?[i]);
			}
		}
	}

	public void SetByValue(string elementValue)
	{
		int num = elements.FindIndex((UIDropdownPopupElement e) => e.value == elementValue);
		if (num >= 0)
		{
			OnSelectElement(elements[num]);
		}
	}

	public static void AddToList(UIDropdownPopupList list)
	{
		popups.Add(list);
	}

	public static void CloseLists()
	{
		for (int i = 0; i < popups.Count; i++)
		{
			popups[i].SetActive(b: false);
		}
	}

	public static bool GetOpenDropdownList(out UIDropdownPopupList dropdownList)
	{
		for (int i = 0; i < popups.Count; i++)
		{
			if (popups[i].dropdownContainer.activeInHierarchy)
			{
				dropdownList = popups[i];
				return true;
			}
		}
		dropdownList = null;
		return false;
	}

	public void CreatePopupListFromEnum<EnumType, ValueType>(string enumPrefix)
	{
		string[] names = Enum.GetNames(typeof(EnumType));
		if (autoTranslate)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			for (int i = 0; i < names.Length; i++)
			{
				list.Add(enumPrefix + names[i]);
				list2.Add(names[i].ToString());
			}
			AddListElements(null, list, list2);
			return;
		}
		ValueType[] array = Enum.GetValues(typeof(EnumType)) as ValueType[];
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		for (int j = 0; j < names.Length; j++)
		{
			list3.Add(array[j].ToString());
			list4.Add(names[j]);
		}
		AddListElements(null, list3, list4);
	}

	public void CreateNameListFromEnum<EnumType>(string enumPrefix)
	{
		string[] names = Enum.GetNames(typeof(EnumType));
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < names.Length; i++)
		{
			list.Add(enumPrefix + names[i]);
			list2.Add(names[i].ToString());
		}
		AddListElements(null, list, list2);
	}

	public void CreateValueListFromEnum<EnumType, ValueType>()
	{
		string[] names = Enum.GetNames(typeof(EnumType));
		ValueType[] array = Enum.GetValues(typeof(EnumType)) as ValueType[];
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < names.Length; i++)
		{
			list.Add(array[i].ToString());
			list2.Add(names[i]);
		}
		AddListElements(null, list, list2);
	}
}
