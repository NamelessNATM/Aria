// Extracted from Monolith
	public class BodyData
	{
		public EBodyParts part;

		public List<TweenAlpha> tweens;

		public float value;
	}

	public List<BodyData> bodyData;

	private bool hasOpened;

	public override void Initialise()
	{
		base.Initialise();
	}

	public override void Setup()
	{
		base.Setup();
		hasOpened = false;
		for (int i = 0; i < this.bodyData.Count; i++)
		{
			BodyData bodyData = this.bodyData[i];
			bodyData.value = 0f;
			for (int j = 0; j < this.bodyData[i].tweens.Count; j++)
			{
				bodyData.tweens[j].from = 0f;
				bodyData.tweens[j].to = 0f;
				bodyData.tweens[j].alpha = 0f;
			}
		}
	}

	public virtual void ForceRefresh()
	{
		Setup();
		Refresh();
	}

	public override void Refresh()
	{
		base.Refresh();
		if (hasOpened)
		{
			return;
		}
		hasOpened = true;
		Disease disease = CGameManager.localPlayerInfo.disease;
		foreach (string item in disease.techEvolved)
		{
			Technology technology = disease.GetTechnology(item);
			EvolveTech(disease, technology, devolve: false, disease.evoPointsSpent);
		}
	}

	public virtual float GetEvolutionAmount(EBodyParts p)
	{
		return bodyData.Find((BodyData a) => a.part == p)?.value ?? 0f;
	}

	public virtual void EvolveTech(Disease d, Technology tech, bool devolve, int cost)
	{
		EBodyParts[] array = (EBodyParts[])Enum.GetValues(typeof(EBodyParts));
		Type type = tech.GetType();
		for (int i = 0; i < array.Length; i++)
		{
			FieldInfo field = type.GetField("shading" + array[i]);
			if (field == null)
			{
				continue;
			}
			float num = (float)field.GetValue(tech) * ((!devolve) ? 1f : (-1f));
			if (num == 0f)
			{
				continue;
			}
			for (int j = 0; j < this.bodyData.Count; j++)
			{
				BodyData bodyData = this.bodyData[j];
				if (bodyData.part == array[i])
				{
					bodyData.value += num * 0.01f;
					float num2 = Mathf.Clamp(bodyData.value, 0f, 1f);
					for (int k = 0; k < bodyData.tweens.Count; k++)
					{
						bodyData.tweens[k].to = num2;
						bodyData.tweens[k].from = num2 * 0.5f;
					}
				}
			}
		}
	}
}
