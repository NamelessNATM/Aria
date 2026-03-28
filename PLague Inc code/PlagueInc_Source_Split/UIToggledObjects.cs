// Extracted from Monolith
public class UIToggledObjects : MonoBehaviour
{
	public List<GameObject> activate;

	public List<GameObject> deactivate;

	[SerializeField]
	[HideInInspector]
	private GameObject target;

	[SerializeField]
	[HideInInspector]
	private bool inverse;

	private UIToggle toggle;

	private void Awake()
	{
		if (target != null)
		{
			if (activate.Count == 0 && deactivate.Count == 0)
			{
				if (inverse)
				{
					deactivate.Add(target);
				}
				else
				{
					activate.Add(target);
				}
			}
			else
			{
				target = null;
			}
		}
		toggle = GetComponent<UIToggle>();
		EventDelegate.Add(toggle.onChange, Toggle);
	}

	public void Toggle()
	{
		if (base.enabled)
		{
			for (int i = 0; i < activate.Count; i++)
			{
				Set(activate[i], toggle.value);
			}
			for (int j = 0; j < deactivate.Count; j++)
			{
				Set(deactivate[j], !toggle.value);
			}
		}
	}

	private void Set(GameObject go, bool state)
	{
		if (go != null)
		{
			NGUITools.SetActive(go, state);
		}
	}
}
[AddComponentMenu("NGUI/Interaction/Widget Container")]
