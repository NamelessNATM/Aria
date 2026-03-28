// Extracted from Monolith
	public enum Demographic
	{
		Healthy,
		Infected,
		Zombie,
		Dead,
		ApeWild,
		ApeIntelligent,
		ApeDead,
		Shared
	}

	public Type Type_ { get; set; }

	public ulong Total { get; private set; }

	public Dictionary<Demographic, ulong> Totals { get; private set; }

	public Dictionary<Demographic, float> Percentages { get; private set; }

	public Dictionary<Demographic, float> Fudged { get; private set; }

	public Dictionary<Demographic, string> Abbreviated { get; private set; }

	public Population(Dictionary<Demographic, ulong> population, Type type)
	{
		Initialise(population, type);
	}

	public Population(World world, Disease disease)
	{
		ulong totalPopulation = (ulong)world.totalPopulation;
		ulong currentTotalInfected = (ulong)disease.GetCurrentTotalInfected();
		ulong currentTotalKilled = (ulong)disease.GetCurrentTotalKilled();
		if (CGameManager.IsMultiplayerGame)
		{
			MPDisease mPDisease = ((World.instance.diseases[0] != disease) ? World.instance.diseases[0] : World.instance.diseases[1]) as MPDisease;
			Dictionary<Demographic, ulong> population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					totalPopulation - currentTotalInfected - currentTotalKilled
				},
				{
					Demographic.Infected,
					currentTotalInfected
				},
				{
					Demographic.Dead,
					currentTotalKilled
				},
				{
					Demographic.Shared,
					(ulong)(disease.GetCurrentTotalUncontrolledInfected() + mPDisease.GetCurrentTotalUncontrolledInfected())
				}
			};
			Initialise(population, Type.Multiplayer, totalPopulation);
		}
		else
		{
			Dictionary<Demographic, ulong> population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					totalPopulation - currentTotalInfected - currentTotalKilled
				},
				{
					Demographic.Infected,
					currentTotalInfected
				},
				{
					Demographic.Zombie,
					(ulong)disease.totalZombie
				},
				{
					Demographic.Dead,
					currentTotalKilled
				}
			};
			Initialise(population, Type.Standard);
		}
	}

	public Population(World world, Type type)
	{
		Dictionary<Demographic, ulong> population = null;
		Disease disease = CGameManager.localPlayerInfo.disease;
		switch (type)
		{
		case Type.Standard:
		{
			ulong totalPopulation3 = (ulong)world.totalPopulation;
			ulong currentTotalInfected3 = (ulong)disease.GetCurrentTotalInfected();
			ulong currentTotalKilled3 = (ulong)disease.GetCurrentTotalKilled();
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					totalPopulation3 - currentTotalInfected3 - currentTotalKilled3
				},
				{
					Demographic.Infected,
					currentTotalInfected3
				},
				{
					Demographic.Dead,
					currentTotalKilled3
				}
			};
			break;
		}
		case Type.Multiplayer:
		{
			ulong totalPopulation2 = (ulong)world.totalPopulation;
			ulong currentTotalInfected2 = (ulong)disease.GetCurrentTotalInfected();
			ulong currentTotalKilled2 = (ulong)disease.GetCurrentTotalKilled();
			MPDisease mPDisease = ((World.instance.diseases[0] != disease) ? World.instance.diseases[0] : World.instance.diseases[1]) as MPDisease;
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					totalPopulation2 - currentTotalInfected2 - currentTotalKilled2
				},
				{
					Demographic.Infected,
					currentTotalInfected2
				},
				{
					Demographic.Dead,
					currentTotalKilled2
				},
				{
					Demographic.Shared,
					(ulong)(disease.GetCurrentTotalUncontrolledInfected() + mPDisease.GetCurrentTotalUncontrolledInfected())
				}
			};
			Initialise(population, type, totalPopulation2);
			return;
		}
		case Type.Necroa:
		{
			ulong totalPopulation = (ulong)world.totalPopulation;
			ulong currentTotalInfected = (ulong)disease.GetCurrentTotalInfected();
			ulong currentTotalZombie = (ulong)disease.GetCurrentTotalZombie();
			ulong currentTotalKilled = (ulong)disease.GetCurrentTotalKilled();
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					totalPopulation - currentTotalInfected - currentTotalZombie - currentTotalKilled
				},
				{
					Demographic.Infected,
					currentTotalInfected
				},
				{
					Demographic.Zombie,
					currentTotalZombie
				},
				{
					Demographic.Dead,
					currentTotalKilled
				}
			};
			break;
		}
		case Type.Simian:
		{
			ulong apeTotalPopulation = (ulong)world.apeTotalPopulation;
			ulong currentTotalInfectedApes = (ulong)disease.GetCurrentTotalInfectedApes();
			ulong currentTotalDeadApes = (ulong)disease.GetCurrentTotalDeadApes();
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.ApeWild,
					apeTotalPopulation - currentTotalInfectedApes - currentTotalDeadApes
				},
				{
					Demographic.ApeIntelligent,
					currentTotalInfectedApes
				},
				{
					Demographic.ApeDead,
					currentTotalDeadApes
				}
			};
			break;
		}
		}
		Initialise(population, type);
	}

	public Population(Country country, Type type)
	{
		Dictionary<Demographic, ulong> population = null;
		switch (type)
		{
		case Type.Standard:
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					(ulong)country.healthyPopulation
				},
				{
					Demographic.Infected,
					(ulong)country.totalInfected
				},
				{
					Demographic.Dead,
					(ulong)country.deadPopulation
				}
			};
			break;
		case Type.Multiplayer:
		{
			Disease localPlayerDisease2 = CInterfaceManager.instance.localPlayerDisease;
			LocalDisease localDisease2 = localPlayerDisease2.GetLocalDisease(country);
			LocalDisease localDisease3 = ((World.instance.diseases[0] != localPlayerDisease2) ? World.instance.diseases[0] : World.instance.diseases[1]).GetLocalDisease(country);
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					(ulong)(country as MPCountry).myUninfected
				},
				{
					Demographic.Infected,
					(ulong)localDisease2.infectedPopulation
				},
				{
					Demographic.Zombie,
					(ulong)country.totalZombie
				},
				{
					Demographic.Dead,
					(ulong)country.deadPopulation
				},
				{
					Demographic.Shared,
					(ulong)(localDisease2.uncontrolledInfected + localDisease3.uncontrolledInfected)
				}
			};
			Initialise(population, type, (ulong)country.originalPopulation);
			return;
		}
		case Type.Necroa:
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					(ulong)country.healthyPopulation
				},
				{
					Demographic.Infected,
					(ulong)country.totalInfected
				},
				{
					Demographic.Zombie,
					(ulong)country.totalZombie
				},
				{
					Demographic.Dead,
					(ulong)country.deadPopulation
				}
			};
			break;
		case Type.Simian:
		{
			Disease localPlayerDisease = CInterfaceManager.instance.localPlayerDisease;
			LocalDisease localDisease = localPlayerDisease.GetLocalDisease(country);
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.ApeWild,
					(ulong)localDisease.apeHealthyPopulation
				},
				{
					Demographic.ApeIntelligent,
					(ulong)localDisease.apeInfectedPopulation
				},
				{
					Demographic.ApeDead,
					(ulong)localDisease.apeDeadPopulation
				}
			};
			break;
		}
		}
		Initialise(population, type);
	}

	public Population(GameStats stats, Type type)
	{
		Dictionary<Demographic, ulong> population = null;
		switch (type)
		{
		case Type.Standard:
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					stats.totalHealthy
				},
				{
					Demographic.Infected,
					stats.totalInfected
				},
				{
					Demographic.Dead,
					stats.totalDead
				}
			};
			break;
		case Type.Necroa:
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					stats.totalHealthy
				},
				{
					Demographic.Infected,
					stats.totalInfected
				},
				{
					Demographic.Zombie,
					stats.totalZombie
				},
				{
					Demographic.Dead,
					stats.totalDead
				}
			};
			break;
		case Type.Simian:
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.ApeWild,
					stats.apeTotalHealthy
				},
				{
					Demographic.ApeIntelligent,
					stats.apeTotalInfected
				},
				{
					Demographic.ApeDead,
					stats.apeTotalDead
				}
			};
			break;
		case Type.Multiplayer:
		{
			MPGameStats mPGameStats = (MPGameStats)stats;
			population = new Dictionary<Demographic, ulong>
			{
				{
					Demographic.Healthy,
					mPGameStats.totalHealthy
				},
				{
					Demographic.Infected,
					mPGameStats.totalSingleInfected
				},
				{
					Demographic.Dead,
					mPGameStats.totalDead
				},
				{
					Demographic.Shared,
					mPGameStats.totalShared
				}
			};
			Initialise(population, type, (ulong)World.instance.totalPopulation);
			return;
		}
		}
		Initialise(population, type);
	}

	private void Initialise(Dictionary<Demographic, ulong> population, Type type, ulong totalPopulation = 0)
	{
		Type_ = type;
		Totals = population;
		if (totalPopulation != 0)
		{
			Total = totalPopulation;
		}
		else
		{
			Total = 0uL;
			foreach (ulong value in Totals.Values)
			{
				Total += value;
			}
		}
		ComputePercentages();
		Fudged = FudgedPercentages(0.01f);
		Abbreviated = AbbreviatedPercentages(1);
	}

	private void ComputePercentages()
	{
		Percentages = new Dictionary<Demographic, float>();
		foreach (KeyValuePair<Demographic, ulong> total in Totals)
		{
			if (Total != 0)
			{
				Percentages[total.Key] = (float)total.Value / (float)Total;
			}
			else
			{
				Percentages[total.Key] = 0f;
			}
		}
	}

	public Dictionary<Demographic, float> FudgedPercentages(float minimum)
	{
		Dictionary<Demographic, float> dictionary = new Dictionary<Demographic, float>();
		float num = 0f;
		int num2 = 0;
		foreach (Demographic key3 in Totals.Keys)
		{
			float num3 = Percentages[key3];
			if (0f < num3 && num3 < minimum)
			{
				num += minimum - num3;
				dictionary[key3] = minimum;
			}
			else
			{
				num2++;
				dictionary[key3] = num3;
			}
		}
		foreach (Demographic key4 in Totals.Keys)
		{
			if (dictionary[key4] > minimum)
			{
				Dictionary<Demographic, float> dictionary2;
				Dictionary<Demographic, float> dictionary3 = (dictionary2 = dictionary);
				Demographic key;
				Demographic key2 = (key = key4);
				float num4 = dictionary2[key];
				dictionary3[key2] = num4 - num / (float)num2;
			}
		}
		return dictionary;
	}

	public Dictionary<Demographic, string> AbbreviatedPercentages(int decimalPlaces)
	{
		Dictionary<Demographic, string> dictionary = new Dictionary<Demographic, string>();
		float num = Mathf.Pow(10f, -decimalPlaces) / 100f;
		string format = $"{{0}}{{1:F{decimalPlaces}}}";
		foreach (Demographic key in Totals.Keys)
		{
			ulong num2 = Totals[key];
			float num3 = Percentages[key];
			string arg;
			if (Total > num2 && num3 > 1f - num)
			{
				arg = "> ";
				num3 = 1f - num;
			}
			else if (0 < num2 && num3 < num)
			{
				arg = "< ";
				num3 = num;
			}
			else
			{
				arg = string.Empty;
			}
			dictionary[key] = string.Format(format, arg, num3 * 100f);
		}
		return dictionary;
	}
}
