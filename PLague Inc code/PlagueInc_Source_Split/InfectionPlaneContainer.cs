// Extracted from Monolith
public class InfectionPlaneContainer : MonoBehaviour
{
	public Material overlayMaterial;

	public static InfectionPlaneContainer instance;

	public Renderer[] planes;

	private IDictionary<string, Renderer> planeLookup;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			instance = this;
			planeLookup = new Dictionary<string, Renderer>();
			for (int i = 0; i < planes.Length; i++)
			{
				planeLookup[planes[i].name] = planes[i];
				planes[i].gameObject.SetActive(value: false);
			}
		}
	}

	private void Start()
	{
		if (!Application.isPlaying)
		{
			planes = GetComponentsInChildren<Renderer>();
			instance = null;
		}
	}

	public Renderer GetPlane(string id)
	{
		if (planeLookup.ContainsKey(id))
		{
			return planeLookup[id];
		}
		UnityEngine.Debug.LogError("No infection plane found for country: '" + id + "'");
		return null;
	}
}
