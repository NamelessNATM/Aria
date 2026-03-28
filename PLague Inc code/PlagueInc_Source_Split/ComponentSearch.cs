// Extracted from Monolith
public static class ComponentSearch
{
	public static T GetFirstComp<T>(GameObject go, string goName) where T : Component
	{
		Transform transform = RecursiveFind(go.transform, goName);
		if (!transform)
		{
			UnityEngine.Debug.LogError("*** couldn't find: transform " + goName + " from " + go);
			return (T)null;
		}
		Component[] componentsInChildren = transform.GetComponentsInChildren(typeof(T), includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			UnityEngine.Debug.LogError("*** couldn't find: " + typeof(T).ToString() + " on " + goName + " from " + go);
			return (T)null;
		}
		return (T)componentsInChildren[0];
	}

	public static Transform RecursiveFind(Transform start, string name)
	{
		Transform transform = null;
		if (start.name == name)
		{
			return start;
		}
		if (start.childCount > 0)
		{
			for (int i = 0; i < start.childCount; i++)
			{
				transform = RecursiveFind(start.GetChild(i), name);
				if (transform != null)
				{
					break;
				}
			}
		}
		return transform;
	}
}
