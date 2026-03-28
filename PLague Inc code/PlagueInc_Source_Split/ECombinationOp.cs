// Extracted from Monolith
	public enum ECombinationOp
	{
		NONE,
		AND,
		OR,
		NOT,
		PLUS,
		MINUS,
		MULTIPLY,
		DIVIDE,
		LESS_THAN,
		GREATER_THAN,
		LESS_THAN_OR_EQUAL,
		GREATER_THAN_OR_EQUAL,
		NOT_EQUAL,
		EQUALS,
		MIN,
		MAX
	}

	[XmlElement(typeof(TechVal))]
	[XmlElement(typeof(LiteralVal))]
	[XmlElement(typeof(BaseArgument))]
	[XmlElement(typeof(FieldVal))]
	[XmlElement(typeof(RandomVal))]
	[XmlElement(typeof(EventVal))]
	public BaseArgument[] arguments;

	[XmlIgnore]
	public FieldInfo fieldInfo;

	[XmlIgnore]
	public PropertyInfo propInfo;

	[XmlIgnore]
	public IComparable targetOb;

	[XmlAttribute("Target")]
	public EReflectionTarget target { get; set; }

	[XmlAttribute("Field")]
	public string fieldName { get; set; }

	[XmlAttribute("Comp")]
	public EComparison comparison { get; set; }

	[XmlAttribute("CombineOp")]
	public ECombinationOp combinationOperation { get; set; }

	[XmlAttribute("MapOp")]
	public EMapOp mapOperation { get; set; }

	[XmlAttribute("SumOp")]
	public EMapOp sumOperation { get; set; }

	[XmlAttribute("MapReference")]
	public string mapReference { get; set; }

	[XmlAttribute("Val")]
	public string val { get; set; }

	[XmlElement("Cond", typeof(ParameterCondition))]
	public ParameterCondition[] parameterConditions { get; set; }

	[XmlIgnore]
	public RandomVal random
	{
		get
		{
			if (arguments == null)
			{
				return null;
			}
			BaseArgument baseArgument = arguments.Where((BaseArgument a) => a is RandomVal).FirstOrDefault();
			if (baseArgument != null)
			{
				return baseArgument as RandomVal;
			}
			return null;
		}
	}

	[XmlIgnore]
	public FieldVal field
	{
		get
		{
			if (arguments == null)
			{
				return null;
			}
			BaseArgument baseArgument = arguments.Where((BaseArgument a) => a is FieldVal).FirstOrDefault();
			if (baseArgument != null)
			{
				return baseArgument as FieldVal;
			}
			return null;
		}
	}

	[XmlIgnore]
	public LiteralVal literal
	{
		get
		{
			if (arguments == null)
			{
				return null;
			}
			for (int i = 0; i < arguments.Length; i++)
			{
				if (arguments[i] is LiteralVal)
				{
					return arguments[i] as LiteralVal;
				}
			}
			return null;
		}
	}

	[XmlIgnore]
	public EventVal eventTrigger
	{
		get
		{
			if (arguments == null)
			{
				return null;
			}
			for (int i = 0; i < arguments.Length; i++)
			{
				if (arguments[i] is EventVal)
				{
					return arguments[i] as EventVal;
				}
			}
			return null;
		}
		set
		{
			for (int i = 0; i < arguments.Length; i++)
			{
				if (arguments[i] is EventVal)
				{
					arguments[i] = value;
					return;
				}
			}
			List<BaseArgument> list = new List<BaseArgument>(arguments);
			list.Add(value);
			arguments = list.ToArray();
		}
	}

	[XmlIgnore]
	public TechVal techTrigger
	{
		get
		{
			if (arguments == null)
			{
				return null;
			}
			for (int i = 0; i < arguments.Length; i++)
			{
				if (arguments[i] is TechVal)
				{
					return arguments[i] as TechVal;
				}
			}
			return null;
		}
		set
		{
			for (int i = 0; i < arguments.Length; i++)
			{
				if (arguments[i] is TechVal)
				{
					arguments[i] = value;
					return;
				}
			}
			List<BaseArgument> list = new List<BaseArgument>(arguments);
			list.Add(value);
			arguments = list.ToArray();
		}
	}

	public string ToXMLString()
	{
		//Discarded unreachable code: IL_003c
		using MemoryStream memoryStream = new MemoryStream();
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(ParameterCondition));
		xmlSerializer.Serialize(memoryStream, this);
		memoryStream.Position = 0L;
		return Encoding.ASCII.GetString(memoryStream.ToArray());
	}
}
public abstract class BaseArgument
{
}
