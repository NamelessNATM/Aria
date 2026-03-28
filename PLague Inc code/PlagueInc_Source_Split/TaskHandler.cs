// Extracted from Monolith
public class TaskHandler : MonoBehaviour
{
	private static TaskHandler instance;

	private Dictionary<string, IEnumerator> tasks;

	public static TaskHandler Instance => instance;

	private void Awake()
	{
		instance = this;
		tasks = new Dictionary<string, IEnumerator>();
	}

	private void OnDisable()
	{
		StopAllCoroutines();
		if (tasks != null)
		{
			tasks.Clear();
		}
	}

	public void AddTask(Action invokeAction, string actionName, float withDelay = 0f, bool repeating = false)
	{
		if (tasks.ContainsKey(actionName))
		{
			CancelTask(actionName);
		}
		IEnumerator value;
		StartCoroutine(value = InvokeWithDelay(actionName, invokeAction, withDelay, repeating));
		tasks[actionName] = value;
	}

	public void CancelTask(string actionName)
	{
		if (tasks.ContainsKey(actionName))
		{
			IEnumerator routine = tasks[actionName];
			StopCoroutine(routine);
			tasks.Remove(actionName);
		}
	}

	private IEnumerator InvokeWithDelay(string actionName, Action invokeAction, float withDelay, bool repeating = false)
	{
		do
		{
			yield return new WaitForSeconds(withDelay);
			invokeAction();
		}
		while (repeating);
		if (tasks.ContainsKey(actionName))
		{
			tasks.Remove(actionName);
		}
	}
}
