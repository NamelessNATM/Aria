// Extracted from Monolith
public class RandomTextLabel : MonoBehaviour
{
	public int length = 20;

	public float changeFrequency = 0.01f;

	internal string value;

	private UILabel label;

	private char[] characters;

	public string possibleLetters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-=+:;|.,<>{}[]~`§±   ";

	private float changeTime;

	private void Start()
	{
		label = GetComponent<UILabel>();
		characters = new char[length];
		for (int i = 0; i < length; i++)
		{
			characters[i] = ' ';
		}
		value = new string(characters);
		changeTime = changeFrequency * UnityEngine.Random.value;
		if ((bool)label)
		{
			label.text = value;
		}
	}

	private void Update()
	{
		bool flag = false;
		changeTime -= Time.deltaTime;
		while (changeTime <= 0f)
		{
			changeTime += changeFrequency;
			flag = true;
			characters[Mathf.FloorToInt(UnityEngine.Random.value * (float)length)] = possibleLetters[Mathf.FloorToInt(UnityEngine.Random.value * (float)possibleLetters.Length)];
			if (changeFrequency == 0f)
			{
				break;
			}
		}
		if (flag)
		{
			value = new string(characters);
			if ((bool)label)
			{
				label.text = value;
			}
		}
	}
}
