// Extracted from Monolith
	public class CubicSpline
	{
		private float[] a;

		private float[] b;

		private float[] xOrig;

		private float[] yOrig;

		private int _lastIndex;

		public CubicSpline()
		{
		}

		public CubicSpline(float[] x, float[] y, float startSlope = float.NaN, float endSlope = float.NaN, bool debug = false)
		{
			Fit(x, y, startSlope, endSlope, debug);
		}

		private void CheckAlreadyFitted()
		{
			if (a == null)
			{
				throw new Exception("Fit must be called before you can evaluate.");
			}
		}

		private int GetNextXIndex(float x)
		{
			if (x < xOrig[_lastIndex])
			{
				throw new ArgumentException("The X values to evaluate must be sorted.");
			}
			while (_lastIndex < xOrig.Length - 2 && x > xOrig[_lastIndex + 1])
			{
				_lastIndex++;
			}
			return _lastIndex;
		}

		private float EvalSpline(float x, int j, bool debug = false)
		{
			float num = xOrig[j + 1] - xOrig[j];
			float num2 = (x - xOrig[j]) / num;
			float result = (1f - num2) * yOrig[j] + num2 * yOrig[j + 1] + num2 * (1f - num2) * (a[j] * (1f - num2) + b[j] * num2);
			if (debug)
			{
				Console.WriteLine("xs = {0}, j = {1}, t = {2}", x, j, num2);
			}
			return result;
		}

		public float[] FitAndEval(float[] x, float[] y, float[] xs, float startSlope = float.NaN, float endSlope = float.NaN, bool debug = false)
		{
			Fit(x, y, startSlope, endSlope, debug);
			return Eval(xs, debug);
		}

		public void Fit(float[] x, float[] y, float startSlope = float.NaN, float endSlope = float.NaN, bool debug = false)
		{
			if (float.IsInfinity(startSlope) || float.IsInfinity(endSlope))
			{
				throw new Exception("startSlope and endSlope cannot be infinity.");
			}
			xOrig = x;
			yOrig = y;
			int num = x.Length;
			float[] array = new float[num];
			TriDiagonalMatrixF triDiagonalMatrixF = new TriDiagonalMatrixF(num);
			if (float.IsNaN(startSlope))
			{
				float num2 = x[1] - x[0];
				triDiagonalMatrixF.C[0] = 1f / num2;
				triDiagonalMatrixF.B[0] = 2f * triDiagonalMatrixF.C[0];
				array[0] = 3f * (y[1] - y[0]) / (num2 * num2);
			}
			else
			{
				triDiagonalMatrixF.B[0] = 1f;
				array[0] = startSlope;
			}
			for (int i = 1; i < num - 1; i++)
			{
				float num2 = x[i] - x[i - 1];
				float num3 = x[i + 1] - x[i];
				triDiagonalMatrixF.A[i] = 1f / num2;
				triDiagonalMatrixF.C[i] = 1f / num3;
				triDiagonalMatrixF.B[i] = 2f * (triDiagonalMatrixF.A[i] + triDiagonalMatrixF.C[i]);
				float num4 = y[i] - y[i - 1];
				float num5 = y[i + 1] - y[i];
				array[i] = 3f * (num4 / (num2 * num2) + num5 / (num3 * num3));
			}
			if (float.IsNaN(endSlope))
			{
				float num2 = x[num - 1] - x[num - 2];
				float num4 = y[num - 1] - y[num - 2];
				triDiagonalMatrixF.A[num - 1] = 1f / num2;
				triDiagonalMatrixF.B[num - 1] = 2f * triDiagonalMatrixF.A[num - 1];
				array[num - 1] = 3f * (num4 / (num2 * num2));
			}
			else
			{
				triDiagonalMatrixF.B[num - 1] = 1f;
				array[num - 1] = endSlope;
			}
			if (debug)
			{
				Console.WriteLine("Tri-diagonal matrix:\n{0}", triDiagonalMatrixF.ToDisplayString(":0.0000", "  "));
			}
			if (debug)
			{
				Console.WriteLine("r: {0}", ArrayUtil.ToString(array, string.Empty));
			}
			float[] array2 = triDiagonalMatrixF.Solve(array);
			if (debug)
			{
				Console.WriteLine("k = {0}", ArrayUtil.ToString(array2, string.Empty));
			}
			a = new float[num - 1];
			b = new float[num - 1];
			for (int j = 1; j < num; j++)
			{
				float num2 = x[j] - x[j - 1];
				float num4 = y[j] - y[j - 1];
				a[j - 1] = array2[j - 1] * num2 - num4;
				b[j - 1] = (0f - array2[j]) * num2 + num4;
			}
			if (debug)
			{
				Console.WriteLine("a: {0}", ArrayUtil.ToString(a, string.Empty));
			}
			if (debug)
			{
				Console.WriteLine("b: {0}", ArrayUtil.ToString(b, string.Empty));
			}
		}

		public float[] Eval(float[] x, bool debug = false)
		{
			CheckAlreadyFitted();
			int num = x.Length;
			float[] array = new float[num];
			_lastIndex = 0;
			for (int i = 0; i < num; i++)
			{
				int nextXIndex = GetNextXIndex(x[i]);
				array[i] = EvalSpline(x[i], nextXIndex, debug);
			}
			return array;
		}

		public float[] EvalSlope(float[] x, bool debug = false)
		{
			CheckAlreadyFitted();
			int num = x.Length;
			float[] array = new float[num];
			_lastIndex = 0;
			for (int i = 0; i < num; i++)
			{
				int nextXIndex = GetNextXIndex(x[i]);
				float num2 = xOrig[nextXIndex + 1] - xOrig[nextXIndex];
				float num3 = yOrig[nextXIndex + 1] - yOrig[nextXIndex];
				float num4 = (x[i] - xOrig[nextXIndex]) / num2;
				array[i] = num3 / num2 + (1f - 2f * num4) * (a[nextXIndex] * (1f - num4) + b[nextXIndex] * num4) / num2 + num4 * (1f - num4) * (b[nextXIndex] - a[nextXIndex]) / num2;
				if (debug)
				{
					Console.WriteLine("[{0}]: xs = {1}, j = {2}, t = {3}", i, x[i], nextXIndex, num4);
				}
			}
			return array;
		}

		public static float[] Compute(float[] x, float[] y, float[] xs, float startSlope = float.NaN, float endSlope = float.NaN, bool debug = false)
		{
			CubicSpline cubicSpline = new CubicSpline();
			return cubicSpline.FitAndEval(x, y, xs, startSlope, endSlope, debug);
		}

		public static void FitGeometric(float[] x, float[] y, int nOutputPoints, out float[] xs, out float[] ys)
		{
			int num = x.Length;
			float[] array = new float[num];
			array[0] = 0f;
			float num2 = 0f;
			for (int i = 1; i < num; i++)
			{
				float num3 = x[i] - x[i - 1];
				float num4 = y[i] - y[i - 1];
				float num5 = (float)Math.Sqrt(num3 * num3 + num4 * num4);
				num2 = (array[i] = num2 + num5);
			}
			float num6 = num2 / (float)(nOutputPoints - 1);
			float[] array2 = new float[nOutputPoints];
			array2[0] = 0f;
			for (int j = 1; j < nOutputPoints; j++)
			{
				array2[j] = array2[j - 1] + num6;
			}
			CubicSpline cubicSpline = new CubicSpline();
			xs = cubicSpline.FitAndEval(array, x, array2);
			CubicSpline cubicSpline2 = new CubicSpline();
			ys = cubicSpline2.FitAndEval(array, y, array2);
		}
	}
