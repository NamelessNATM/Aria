// Extracted from Monolith
	public enum EOperator
	{
		SET,
		PLUS,
		MINUS,
		TIMES,
		DIVIDED_BY
	}

	[XmlElement("Random")]
	public RandomVal random;

	[XmlElement("FieldVal")]
	public FieldVal field;

	[NonSerialized]
	public FieldInfo fieldInfo;

	[NonSerialized]
	public PropertyInfo propInfo;

	[XmlAttribute("MapOp")]
	public EMapOp mapOperation { get; set; }

	[XmlAttribute("MapReference")]
	public string mapReference { get; set; }

	[XmlAttribute("Target")]
	public EReflectionTarget target { get; set; }

	[XmlAttribute("PopulationFrom")]
	public Country.EPopulationType? popFrom { get; set; }

	[XmlAttribute("PopulationTo")]
	public Country.EPopulationType? popTo { get; set; }

	[XmlElement("Parameter", typeof(ParameterCondition))]
	public ParameterCondition[] parameters { get; set; }

	[XmlElement("Effect", typeof(ParameterEffect))]
	public ParameterEffect[] effects { get; set; }

	[XmlAttribute("Field")]
	public string fieldName { get; set; }

	[XmlAttribute("Op")]
	public EOperator op { get; set; }

	[XmlAttribute("Val")]
	public string val { get; set; }
}
[AttributeUsage(AttributeTargets.Method)]
