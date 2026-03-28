// Extracted from Monolith
public class UnityMenuFixTooltips : MonoBehaviour
{
	private static string ObjectPath(GameObject object_)
	{
		string text = "/" + object_.name;
		while (object_.transform.parent != null)
		{
			object_ = object_.transform.parent.gameObject;
			text = "/" + object_.name + text;
		}
		return text;
	}
}
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
