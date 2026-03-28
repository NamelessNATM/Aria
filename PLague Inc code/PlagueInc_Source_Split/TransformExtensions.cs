// Extracted from Monolith
public static class TransformExtensions
{
	public static void SetLayer(this Transform trans, int layer)
	{
		trans.gameObject.layer = layer;
		foreach (Transform tran in trans)
		{
			tran.SetLayer(layer);
		}
	}

	public static T FindAncestor<T>(this Transform t) where T : Component
	{
		T component = t.GetComponent<T>();
		if ((UnityEngine.Object)component != (UnityEngine.Object)null)
		{
			return component;
		}
		return t.parent.FindAncestor<T>();
	}

	public static T FindChild<T>(this Transform t, string path) where T : Component
	{
		Transform transform = t;
		string[] array = path.Split('.');
		foreach (string name in array)
		{
			transform = transform.FindChild(name);
		}
		return (T)transform.GetComponent<T>();
	}

	public static T FindChildOrInject<T>(this Transform t, string path) where T : Component
	{
		Transform transform = t.FindChild<Transform>(path);
		if (transform == null)
		{
			UnityEngine.Debug.Log("Specified Game Object Not Found... " + path);
			return (T)null;
		}
		T component = transform.GetComponent<T>();
		if ((UnityEngine.Object)component == (UnityEngine.Object)null)
		{
			return transform.gameObject.AddComponent<T>();
		}
		return component;
	}

	public static Quaternion LookRotation(this Transform trans, Vector3 targetPos)
	{
		if ((targetPos - trans.position).sqrMagnitude > 0.1f)
		{
			return Quaternion.LookRotation(targetPos - trans.position, trans.up);
		}
		return Quaternion.identity;
	}

	public static void ResetToParent(this Transform trans)
	{
		trans.localPosition = Vector3.zero;
		trans.localRotation = Quaternion.identity;
		trans.localScale = Vector3.one;
	}

	public static T InstantiateChild<T>(this Transform trans, string name = null) where T : MonoBehaviour
	{
		GameObject gameObject = new GameObject();
		gameObject.name = ((name != null) ? name : typeof(T).Name);
		gameObject.transform.parent = trans;
		gameObject.transform.ResetToParent();
		return gameObject.AddComponent<T>();
	}

	public static T InstantiateChild<T>(this Transform trans, T prefab) where T : MonoBehaviour
	{
		T component = UnityEngine.Object.Instantiate(prefab.gameObject).GetComponent<T>();
		component.transform.parent = trans;
		component.transform.ResetToParent();
		return component;
	}

	public static GameObject InstantiateChild(this Transform trans, GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		gameObject.transform.parent = trans;
		gameObject.transform.ResetToParent();
		return gameObject;
	}

	public static T InstantiateAndInjectChild<T>(this Transform trans, GameObject prefab) where T : MonoBehaviour
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		T val = gameObject.GetComponent<T>();
		if ((UnityEngine.Object)val == (UnityEngine.Object)null)
		{
			val = gameObject.AddComponent<T>();
		}
		val.transform.parent = trans;
		val.transform.ResetToParent();
		return val;
	}
}
public sealed class Vector3SerializationSurrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		Vector3 vector = (Vector3)obj;
		info.AddValue("x", vector.x);
		info.AddValue("y", vector.y);
		info.AddValue("z", vector.z);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		Vector3 vector = (Vector3)obj;
		vector.x = (float)info.GetValue("x", vector.x.GetType());
		vector.y = (float)info.GetValue("y", vector.y.GetType());
		vector.z = (float)info.GetValue("z", vector.z.GetType());
		return vector;
	}
}
