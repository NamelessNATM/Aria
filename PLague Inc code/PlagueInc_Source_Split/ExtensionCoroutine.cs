// Extracted from Monolith
	public class ExtensionCoroutine : MonoBehaviour
	{
		private static GameObject coroutineGameObject;

		private static ExtensionCoroutine coroutineController;

		private bool isEnabled;

		public static void Start(IEnumerator routine)
		{
			if (coroutineGameObject == null)
			{
				coroutineGameObject = new GameObject("Extension Coroutine");
				coroutineGameObject.hideFlags = HideFlags.HideInHierarchy;
			}
			if (coroutineController == null)
			{
				coroutineController = coroutineGameObject.AddComponent<ExtensionCoroutine>();
			}
			coroutineController.StartCoroutine(routine);
		}
	}

	public static void ForceRefresh(this UITable table, Action callback = null)
	{
		ExtensionCoroutine.Start(RefreshCo(table, null, callback));
	}

	public static void ForceRefresh(this UIGrid grid, Action callback = null)
	{
		ExtensionCoroutine.Start(RefreshCo(null, grid, callback));
	}

	private static IEnumerator RefreshCo(UITable table = null, UIGrid grid = null, Action callback = null)
	{
		float initialTime = Time.realtimeSinceStartup;
		int ticks = 2;
		for (int i = 0; i < ticks; i++)
		{
			if (table != null)
			{
				table.Reposition();
			}
			if (grid != null)
			{
				grid.Reposition();
			}
			callback?.Invoke();
			yield return null;
		}
	}
}
