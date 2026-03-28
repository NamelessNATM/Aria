// Extracted from Monolith
public class CountryLODManager : MonoBehaviour
{
	public GameObject lowPolyContainer;

	public bool useCountryLOD;

	public float LODLevel = 0.2f;

	public void Start()
	{
		if (useCountryLOD)
		{
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform child = base.transform.GetChild(i);
				Transform transform = lowPolyContainer.transform.FindChild(child.name);
				if ((bool)transform)
				{
					transform.parent = child;
					transform.name += " LOW POLY";
					transform.position = child.position;
					transform.rotation = child.rotation;
					transform.GetComponent<Renderer>().material = child.GetComponent<Renderer>().material;
					LODGroup lODGroup = child.gameObject.AddComponent<LODGroup>();
					LOD[] array = new LOD[2];
					Renderer[] renderers = new Renderer[1] { child.GetComponent<Renderer>() };
					ref LOD reference = ref array[0];
					reference = new LOD(LODLevel, renderers);
					renderers = new Renderer[1] { transform.GetComponent<Renderer>() };
					ref LOD reference2 = ref array[1];
					reference2 = new LOD(0f, renderers);
					lODGroup.SetLODS(array);
					lODGroup.RecalculateBounds();
				}
			}
		}
		else
		{
			UnityEngine.Object.Destroy(lowPolyContainer);
		}
	}
}
