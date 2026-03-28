// Extracted from Monolith
	public class PopulationPipe
	{
		public bool reverse;

		private double _val;

		public double val => (!reverse) ? _val : (0.0 - _val);

		public void Set(double v)
		{
			_val = ((!reverse) ? v : (0.0 - v));
		}

		public void Add(double v)
		{
			_val += ((!reverse) ? v : (0.0 - v));
		}
	}

