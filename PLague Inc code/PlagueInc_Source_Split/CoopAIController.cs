// Extracted from Monolith
public class CoopAIController : MonoBehaviour
{
	private Technology evolveTarget;

	private CoopDisease CoopDisease;

	private Technology.ETechType targetTechType = Technology.ETechType.all;

	public void AIUpdate()
	{
		CoopDisease = (CoopDisease)World.instance.GetDisease(1);
		if (evolveTarget == null)
		{
			ChooseTargetTech();
			if (evolveTarget != null)
			{
				UnityEngine.Debug.Log("AI Chose: " + evolveTarget.name);
			}
		}
		if (evolveTarget != null && CoopDisease.GetEvolveCost(evolveTarget) <= CoopDisease.evoPoints && World.instance.DiseaseTurn > 1)
		{
			(CGameManager.game as CooperativeGame).AIEvolveTech(CoopDisease, evolveTarget);
			UnityEngine.Debug.Log("AI EVOLVING: " + evolveTarget.name + " now has " + CoopDisease.evoPoints + " evo points");
			evolveTarget = null;
		}
		else if (evolveTarget != null && GiveUpOnCurrentTech())
		{
			evolveTarget = null;
		}
	}

	private void ChooseTargetTech()
	{
		int num = CUtils.IntRand(0, 100);
		if (num <= 35)
		{
			targetTechType = Technology.ETechType.transmission;
		}
		else if (num <= 70)
		{
			targetTechType = Technology.ETechType.symptom;
		}
		else
		{
			targetTechType = Technology.ETechType.ability;
		}
		if (CoopDisease.globalInfectedPercent < 0.02f)
		{
			targetTechType = Technology.ETechType.transmission;
		}
		if (CoopDisease.turnNumber > 50 && !CoopDisease.IsTechEvolved("air_1") && !CoopDisease.IsTechEvolved("water_1"))
		{
			if (CUtils.IntRand(0, 2) < 1)
			{
				evolveTarget = CoopDisease.GetTechnology("water_1");
			}
			else
			{
				evolveTarget = CoopDisease.GetTechnology("air_1");
			}
			if (evolveTarget != null)
			{
				return;
			}
		}
		if ((double)CoopDisease.cureCompletePercent > 0.9 && (!CoopDisease.IsTechEvolved("genetic_reshuffle_1") || !CoopDisease.IsTechEvolved("genetic_reshuffle_2") || !CoopDisease.IsTechEvolved("genetic_reshuffle_3") || !CoopDisease.IsTechEvolved("genetic_reshuffle_4") || !CoopDisease.IsTechEvolved("genetic_reshuffle_5")))
		{
			for (int i = 1; i <= 5; i++)
			{
				if (!CoopDisease.IsTechEvolved("genetic_reshuffle_" + i))
				{
					evolveTarget = CoopDisease.GetTechnology("genetic_reshuffle_" + i);
					if (evolveTarget != null)
					{
						return;
					}
				}
			}
		}
		if (!CoopDisease.IsTechEvolved("heat_resistance_1") && GetInfectedCountryRatio(Country.Trait.Hot) > 0.5f && CUtils.IntRand(0, 10) < 5)
		{
			evolveTarget = CoopDisease.GetTechnology("heat_resistance_1");
			if (evolveTarget != null)
			{
				return;
			}
		}
		if (!CoopDisease.IsTechEvolved("cold_resistance_1") && GetInfectedCountryRatio(Country.Trait.Cold) > 0.5f && CUtils.IntRand(0, 10) < 5)
		{
			evolveTarget = CoopDisease.GetTechnology("cold_resistance_1");
			if (evolveTarget != null)
			{
				return;
			}
		}
		if (!CoopDisease.IsTechEvolved("drug_resistance_1") && GetInfectedCountryRatio(Country.Trait.Rich) > 0.5f && CUtils.IntRand(0, 10) < 8)
		{
			evolveTarget = CoopDisease.GetTechnology("drug_resistance_1");
			if (evolveTarget != null)
			{
				return;
			}
		}
		List<Technology> list = new List<Technology>();
		for (int j = 0; j < CoopDisease.technologies.Count; j++)
		{
			Technology technology = CoopDisease.technologies[j];
			if ((technology.gridType == targetTechType || targetTechType == Technology.ETechType.all) && CoopDisease.CanEvolve(technology) && !CoopDisease.IsTechEvolved(technology))
			{
				list.Add(technology);
			}
		}
		if (list.Count > 0)
		{
			evolveTarget = list[UnityEngine.Random.Range(0, list.Count)];
		}
	}

	private bool GiveUpOnCurrentTech()
	{
		if (CUtils.IntRand(0, 100) < 1)
		{
			return true;
		}
		if (CoopDisease.GetEvolveCost(evolveTarget) > 12 && CUtils.IntRand(0, 100) < 10)
		{
			return true;
		}
		if (CoopDisease.globalDeadPercent == 0f && (evolveTarget.id == "corpse_decomposition_1" || evolveTarget.id == "corpse_decomposition_2"))
		{
			return true;
		}
		return false;
	}

	public float GetInfectedCountryRatio(Country.Trait trait)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < CoopDisease.localDiseases.Count; i++)
		{
			LocalDisease localDisease = CoopDisease.localDiseases[i];
			Country country = localDisease.country;
			if (localDisease.allInfected > 0)
			{
				num++;
				if (country.hasTrait(trait))
				{
					num2++;
				}
			}
		}
		if (num > 0)
		{
			return (float)num2 * 1f / (float)num;
		}
		return 0f;
	}

	public float GetUninfectedCountryRatio(Country.Trait trait)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < World.instance.countries.Count; i++)
		{
			Country country = World.instance.countries[i];
			LocalDisease localDisease = country.localDiseases.Find((LocalDisease a) => a.diseaseID == CoopDisease.id);
			if (localDisease == null || localDisease.allInfected < 1)
			{
				num++;
				if (country.hasTrait(trait))
				{
					num2++;
				}
			}
		}
		if (num > 0)
		{
			return (float)num2 * 1f / (float)num;
		}
		return 0f;
	}
}
