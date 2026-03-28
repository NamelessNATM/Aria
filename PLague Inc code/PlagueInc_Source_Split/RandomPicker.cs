// Extracted from Monolith
public class RandomPicker<T>
{
	public List<T> objects = new List<T>();

	public List<float> weights = new List<float>();

	private float totalWeight;

	public void Add(T ob, float weight)
	{
		totalWeight += weight;
		objects.Add(ob);
		weights.Add(weight);
	}

	public T Pick()
	{
		float num = ModelUtils.FloatRand(0f, totalWeight);
		int i;
		for (i = 0; i < weights.Count && num > weights[i]; i++)
		{
			num -= weights[i];
		}
		return objects[i];
	}
}
