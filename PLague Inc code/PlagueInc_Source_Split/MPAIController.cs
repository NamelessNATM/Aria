// Extracted from Monolith
public class MPAIController : MonoBehaviour
{
	private Technology evolveTarget;

	private MPDisease mpDisease;

	private Technology.ETechType targetTechType = Technology.ETechType.all;

	public void AIUpdate()
	{
		mpDisease = (MPDisease)World.instance.diseases[1];
		if (evolveTarget == null)
		{
			ChooseTargetTech();
			if (evolveTarget != null)
			{
				UnityEngine.Debug.Log("AI Chose: " + evolveTarget.name);
			}
		}
		if (evolveTarget != null && mpDisease.GetEvolveCost(evolveTarget) <= mpDisease.evoPoints)
		{
			(CGameManager.game as MultiplayerGame).AIEvolveTech(mpDisease, evolveTarget);
			UnityEngine.Debug.Log("AI EVOLVING: " + evolveTarget.name + " and now has " + mpDisease.evoPoints + " evo points");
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
		if (mpDisease.globalInfectedPercent < 0.02f)
		{
			targetTechType = Technology.ETechType.transmission;
		}
		if (mpDisease.turnNumber > 50 && !mpDisease.IsTechEvolved("air_1") && !mpDisease.IsTechEvolved("water_1"))
		{
			if (CUtils.IntRand(0, 2) < 1)
			{
				evolveTarget = mpDisease.GetTechnology("water_1");
			}
			else
			{
				evolveTarget = mpDisease.GetTechnology("air_1");
			}
			if (evolveTarget != null)
			{
				return;
			}
		}
		if ((double)mpDisease.cureCompletePercent > 0.9 && (!mpDisease.IsTechEvolved("genetic_reshuffle_1") || !mpDisease.IsTechEvolved("genetic_reshuffle_2") || !mpDisease.IsTechEvolved("genetic_reshuffle_3") || !mpDisease.IsTechEvolved("genetic_reshuffle_4") || !mpDisease.IsTechEvolved("genetic_reshuffle_5")))
		{
			for (int i = 1; i <= 5; i++)
			{
				if (!mpDisease.IsTechEvolved("genetic_reshuffle_" + i))
				{
					evolveTarget = mpDisease.GetTechnology("genetic_reshuffle_" + i);
					if (evolveTarget != null)
					{
						return;
					}
				}
			}
		}
		if (!mpDisease.IsTechEvolved("heat_resistance_1") && GetInfectedCountryRatio(Country.Trait.Hot) > 0.5f && CUtils.IntRand(0, 10) < 5)
		{
			evolveTarget = mpDisease.GetTechnology("heat_resistance_1");
			if (evolveTarget != null)
			{
				return;
			}
		}
		if (!mpDisease.IsTechEvolved("cold_resistance_1") && GetInfectedCountryRatio(Country.Trait.Cold) > 0.5f && CUtils.IntRand(0, 10) < 5)
		{
			evolveTarget = mpDisease.GetTechnology("cold_resistance_1");
			if (evolveTarget != null)
			{
				return;
			}
		}
		if (!mpDisease.IsTechEvolved("drug_resistance_1") && GetInfectedCountryRatio(Country.Trait.Rich) > 0.5f && CUtils.IntRand(0, 10) < 8)
		{
			evolveTarget = mpDisease.GetTechnology("drug_resistance_1");
			if (evolveTarget != null)
			{
				return;
			}
		}
		List<Technology> list = new List<Technology>();
		for (int j = 0; j < mpDisease.technologies.Count; j++)
		{
			Technology technology = mpDisease.technologies[j];
			if ((technology.gridType == targetTechType || targetTechType == Technology.ETechType.all) && mpDisease.CanEvolve(technology) && !mpDisease.IsTechEvolved(technology))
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
		if (mpDisease.GetEvolveCost(evolveTarget) > 12 && CUtils.IntRand(0, 100) < 10)
		{
			return true;
		}
		if (mpDisease.globalDeadPercent == 0f && (evolveTarget.id == "corpse_decomposition_1" || evolveTarget.id == "corpse_decomposition_2"))
		{
			return true;
		}
		return false;
	}

	public float GetInfectedCountryRatio(Country.Trait trait)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < mpDisease.localDiseases.Count; i++)
		{
			LocalDisease localDisease = mpDisease.localDiseases[i];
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
			LocalDisease localDisease = country.localDiseases.Find((LocalDisease a) => a.diseaseID == mpDisease.id);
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
