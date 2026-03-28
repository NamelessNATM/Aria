// Extracted from Monolith
public static class DiseaseExporter
{
	public static string StartExport(Disease currentDisease)
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		WriteDiseaseGlobals(stringWriter, currentDisease);
		WriteDiseaseTechStats(stringWriter, currentDisease);
		return stringWriter.ToString();
	}

	private static void WriteDiseaseGlobals(StringWriter sw, Disease currentDisease)
	{
		sw.WriteLine("global:");
		sw.WriteLine(" global_air_rate:{0}", currentDisease.globalAirRate);
		sw.WriteLine(" global_sea_rate:{0}", currentDisease.globalSeaRate);
		sw.WriteLine(" global_land_rate:{0}", currentDisease.globalLandRate);
		sw.WriteLine(" global_infectiousness:{0}", currentDisease.globalInfectiousness);
		sw.WriteLine(" global_infectiousness_max:{0}", currentDisease.globalInfectiousnessMax);
		sw.WriteLine(" global_severity:{0}", currentDisease.globalSeverity);
		sw.WriteLine(" global_severity_max:{0}", currentDisease.globalSeverityMax);
		sw.WriteLine(" global_lethality:{0}", currentDisease.globalLethality);
		sw.WriteLine(" global_lethality_max:{0}", currentDisease.globalLethalityMax);
		sw.WriteLine(" wealthy:{0}", currentDisease.wealthy);
		sw.WriteLine(" poverty:{0}", currentDisease.poverty);
		sw.WriteLine(" urban:{0}", currentDisease.urban);
		sw.WriteLine(" rural:{0}", currentDisease.rural);
		sw.WriteLine(" hot:{0}", currentDisease.hot);
		sw.WriteLine(" cold:{0}", currentDisease.cold);
		sw.WriteLine(" humid:{0}", currentDisease.humid);
		sw.WriteLine(" arid:{0}", currentDisease.arid);
		sw.WriteLine(" mutation:{0}", currentDisease.mutation);
		sw.WriteLine(" land_transmission:{0}", currentDisease.landTransmission);
		sw.WriteLine(" sea_transmission:{0}", currentDisease.seaTransmission);
		sw.WriteLine(" air_transmission:{0}", currentDisease.airTransmission);
		sw.WriteLine(" corpse_transmission:{0}", currentDisease.corpseTransmission);
		sw.WriteLine(" nexus_min_infect:{0}", currentDisease.nexusMinInfect);
		sw.WriteLine(" nexus_bonus_gene:{0}", currentDisease.nexusBonusGene);
		sw.WriteLine(" global_infectiousness_top_multipler:{0}", currentDisease.globalInfectiousnessTopMultipler);
		sw.WriteLine(" global_infectiousness_bottom_value:{0}", currentDisease.globalInfectiousnessBottomValue);
		sw.WriteLine(" global_severity_top_multipler:{0}", currentDisease.globalSeverityTopMultipler);
		sw.WriteLine(" global_severity_bottom_value:{0}", currentDisease.globalSeverityBottomValue);
		sw.WriteLine(" global_lethality_top_multipler:{0}", currentDisease.globalLethalityTopMultipler);
		sw.WriteLine(" global_lethality_bottom_value:{0}", currentDisease.globalLethalityBottomValue);
		sw.WriteLine(" cure_requirement_base_multipler:{0}", currentDisease.cureRequirementBaseMultipler);
		sw.WriteLine(" infected_points_pot_change:{0}", currentDisease.infectedPointsPotChange);
		sw.WriteLine();
	}

	private static List<string> CreateDiseaseTechStats()
	{
		List<string> list = new List<string>();
		list.Add("  name:{0}");
		list.Add("  grid_type:{0}");
		list.Add("  grid_position:{0}");
		list.Add("  base_graphic:{0}");
		list.Add("  graphic_overlay:{0}");
		list.Add("  tech_overlay:{0}");
		list.Add("  description:{0}");
		list.Add("  tech_requirement_or:{0}");
		list.Add("  tech_requirement_and:{0}");
		list.Add("  start_point:{0}");
		list.Add("  cost:{0}");
		list.Add("  change_to_infectiousness:{0}");
		list.Add("  change_to_severity:{0}");
		list.Add("  change_to_lethality:{0}");
		list.Add("  change_to_land_transmission:{0}");
		list.Add("  change_to_sea_transmission:{0}");
		list.Add("  change_to_air_transmission:{0}");
		list.Add("  change_to_wealthy:{0}");
		list.Add("  change_to_poverty:{0}");
		list.Add("  change_to_urban:{0}");
		list.Add("  change_to_rural:{0}");
		list.Add("  change_to_hot:{0}");
		list.Add("  change_to_cold:{0}");
		list.Add("  change_to_humid:{0}");
		list.Add("  change_to_arid:{0}");
		list.Add("  change_to_corpse_transmission:{0}");
		list.Add("  change_to_cure_base_multiplier:{0}");
		list.Add("  change_to_research_inefficiency_multiplier:{0}");
		list.Add("  preload:{0}");
		list.Add("  devolve_cost_multipler:{0}");
		list.Add("  change_to_mutation:{0}");
		list.Add("  tech_hex_type:{0}");
		return list;
	}

	private static void WriteDiseaseTechStats(StringWriter sw, Disease currentDisease)
	{
		sw.WriteLine("disease_tech:");
		foreach (Technology technology in currentDisease.technologies)
		{
			Type typeFromHandle = typeof(Technology);
			FieldInfo[] fields = typeFromHandle.GetFields();
			sw.WriteLine(" " + technology.id + ":");
			for (int i = 0; i < fields.Length; i++)
			{
				if (fields[i].FieldType == typeof(List<string>) || fields[i].FieldType == typeof(Texture2D) || fields[i].Name == "id")
				{
					continue;
				}
				string text = fields[i].Name;
				for (int j = 0; j < text.Length; j++)
				{
					char c = text.Substring(j, 1)[0];
					if (char.IsUpper(c))
					{
						text = text.Remove(j, 1).Insert(j, "_" + char.ToLower(c));
					}
				}
				object value = fields[i].GetValue(technology);
				if (value != null)
				{
					sw.WriteLine("  " + text + ":{0}", value.ToString());
				}
				else
				{
					sw.WriteLine("  " + text + ":{0}", string.Empty);
				}
			}
			sw.WriteLine();
		}
	}
}
