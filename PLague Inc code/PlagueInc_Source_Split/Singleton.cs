// Extracted from Monolith
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static T instance;

	public static T Instance
	{
		get
		{
			if ((UnityEngine.Object)instance == (UnityEngine.Object)null)
			{
				instance = (T)UnityEngine.Object.FindObjectOfType(typeof(T));
				if ((UnityEngine.Object)instance == (UnityEngine.Object)null)
				{
					UnityEngine.Debug.LogError(string.Concat("An instance of ", typeof(T), " is needed in the scene, but there is none."));
				}
			}
			return instance;
		}
	}
}
