// Extracted from Monolith
public class ScenarioLabel : MonoBehaviour
{
	public UILabel ScenarioName;

	public UISprite ScenarioPoint1;

	public UISprite ScenarioPoint2;

	public UISprite ScenarioPoint3;

	public int mnID;

	public void SetScenario(int id, string name)
	{
		mnID = id;
		ScenarioName.text = name;
	}

	public void SetCompletedState(int num)
	{
		num = Mathf.Clamp(num, 0, 3);
		if (num < 1)
		{
			ScenarioPoint1.alpha = 0.5f;
		}
		else
		{
			ScenarioPoint1.alpha = 1f;
		}
		if (num < 2)
		{
			ScenarioPoint2.alpha = 0.5f;
		}
		else
		{
			ScenarioPoint2.alpha = 1f;
		}
		if (num < 3)
		{
			ScenarioPoint3.alpha = 0.5f;
		}
		else
		{
			ScenarioPoint3.alpha = 1f;
		}
	}
}
