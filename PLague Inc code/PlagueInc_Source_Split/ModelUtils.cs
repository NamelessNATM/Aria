// Extracted from Monolith
public class ModelUtils
{
	public static bool WithinGameTurn;

	public static bool WithinEventTurn;

	public static void PrintCounter(string tag = "")
	{
	}

	public static void ClearCounter()
	{
	}

	public static int IntRand(int min, int max)
	{
		return UnityEngine.Random.Range(min, max + 1);
	}

	public static float FloatRand(float min, float max)
	{
		return min + UnityEngine.Random.value * (max - min);
	}

	public static double Log(double f, double p)
	{
		return Mathf.Log((float)f, (float)p);
	}

	public static double Log(double f)
	{
		return Mathf.Log((float)f);
	}

	public static double Log10(double f)
	{
		return Mathf.Log10((float)f);
	}

	public static double Round(double d)
	{
		return Mathf.Round((float)d);
	}

	public static long RoundToLong(double d)
	{
		long num = (long)d;
		if (d > 0.0 && d >= (double)num + 0.5)
		{
			return num + 1;
		}
		if (d < 0.0 && d <= (double)num - 0.5)
		{
			return num - 1;
		}
		return num;
	}

	public static int RoundToInt(double d)
	{
		return Mathf.RoundToInt((float)d);
	}

	public static int FloorToInt(double d)
	{
		return Mathf.FloorToInt((float)d);
	}

	public static int CeilToInt(double d)
	{
		return Mathf.CeilToInt((float)d);
	}

	public static double Max(double a, double b)
	{
		if (a > b)
		{
			return a;
		}
		return b;
	}

	public static int Max(int a, int b)
	{
		if (a > b)
		{
			return a;
		}
		return b;
	}

	public static double Min(double a, double b)
	{
		if (a > b)
		{
			return b;
		}
		return a;
	}

	public static int Min(int a, int b)
	{
		if (a > b)
		{
			return b;
		}
		return a;
	}

	public static double Clamp(double val, double min, double max)
	{
		if (val < min)
		{
			return min;
		}
		if (val > max)
		{
			return max;
		}
		return val;
	}

	public static int Clamp(int val, int min, int max)
	{
		if (val < min)
		{
			return min;
		}
		if (val > max)
		{
			return max;
		}
		return val;
	}

	public static double Lerp(double start, double end, double progress)
	{
		if (progress > 1.0)
		{
			return end;
		}
		if (progress < 0.0)
		{
			return start;
		}
		return start + progress * (end - start);
	}

	public static double DoubleRand(double min, double max)
	{
		return min + (double)UnityEngine.Random.value * (max - min);
	}
}
