// Extracted from Monolith
	public static class ProcessChecker
	{
		public static Proc CheckIfProcessIsRunning(string processName)
		{
			Process[] processes = Process.GetProcesses();
			List<Proc> list = new List<Proc>();
			for (int i = 0; i < processes.Length; i++)
			{
				try
				{
					list.Add(new Proc
					{
						name = processes[i].ProcessName,
						pid = processes[i].Id,
						process = processes[i]
					});
				}
				catch
				{
				}
			}
			return list.FirstOrDefault((Proc p) => p.name.Contains(processName));
		}
	}
}
public sealed class ColorSerializationSurrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		Color color = (Color)obj;
		info.AddValue("b", color.b);
		info.AddValue("a", color.a);
		info.AddValue("r", color.r);
		info.AddValue("g", color.g);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		Color color = (Color)obj;
		color.b = (float)info.GetValue("b", color.b.GetType());
		color.a = (float)info.GetValue("a", color.a.GetType());
		color.r = (float)info.GetValue("r", color.r.GetType());
		color.g = (float)info.GetValue("g", color.g.GetType());
		return color;
	}
}
