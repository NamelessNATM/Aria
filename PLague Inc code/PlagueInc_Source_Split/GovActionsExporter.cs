// Extracted from Monolith
public static class GovActionsExporter
{
	private static StreamWriter sr;

	public static string StartExport(List<GovernmentAction> govActions)
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		stringWriter.WriteLine("government_actions:");
		foreach (GovernmentAction govAction in govActions)
		{
			stringWriter.WriteLine(" {0}", govAction.actionName);
			stringWriter.WriteLine("  action_name:{0}", govAction.actionName);
			stringWriter.WriteLine("  trigger_local_priority:{0}", govAction.triggerLocalPriority);
			stringWriter.WriteLine("  trigger_global_priority:{0}", govAction.triggerGlobalPriority);
			stringWriter.WriteLine("  condition_population_dead:{0}", govAction.conditionPopulationDead);
			stringWriter.WriteLine("  condition_population_zombie:{0}", govAction.conditionPopulationZombie);
			stringWriter.WriteLine("  condition_population_dead_or_zombie:{0}", govAction.conditionPopulationDeadOrZombie);
			stringWriter.WriteLine("  condition_disease_severity:{0}", govAction.conditionDiseaseSeverity);
			stringWriter.WriteLine("  condition_is_fort:{0}", govAction.conditionIsFort);
			stringWriter.WriteLine("  condition_zday_done:{0}", govAction.conditionZdayDone);
			stringWriter.WriteLine("  condition_zday:{0}", govAction.conditionZday);
			stringWriter.WriteLine("  condition_action_not_taken:{0}", govAction.conditionActionNotTaken);
			stringWriter.WriteLine("  condition_action_taken:{0}", govAction.conditionActionTaken);
			stringWriter.WriteLine("  condition_tech_researched:{0}", govAction.conditionTechResearched);
			stringWriter.WriteLine("  condition_has_airport:{0}", govAction.conditionHasAirport);
			stringWriter.WriteLine("  condition_has_port:{0}", govAction.conditionHasPort);
			stringWriter.WriteLine("  condition_random:{0}", govAction.conditionRandom);
			stringWriter.WriteLine("  random_increase_flag:{0}", govAction.randomIncreaseFlag);
			stringWriter.WriteLine("  change_local_infectiousness:{0}", govAction.changeLocalInfectiousness);
			stringWriter.WriteLine("  change_local_severity:{0}", govAction.changeLocalSeverity);
			stringWriter.WriteLine("  change_local_lethality:{0}", govAction.changeLocalLethality);
			stringWriter.WriteLine("  change_air_borders:{0}", govAction.changeAirBorders);
			stringWriter.WriteLine("  change_sea_borders:{0}", govAction.changeSeaBorders);
			stringWriter.WriteLine("  change_land_borders:{0}", govAction.changeLandBorders);
			stringWriter.WriteLine("  change_combat_strength:{0}", govAction.changeCombatStrength);
			stringWriter.WriteLine("  change_max_combat_strength:{0}", govAction.changeMaxCombatStrength);
			stringWriter.WriteLine("  change_corpse_transmission:{0}", govAction.changeCorpseTransmission);
			stringWriter.WriteLine("  change_public_order:{0}", govAction.changePublicOrder);
			stringWriter.WriteLine("  change_research_allocation:{0}", govAction.changeResearchAllocation);
			stringWriter.WriteLine("  change_allow_gov_action:{0}", govAction.changeAllowGovAction);
			stringWriter.WriteLine("  news_flag:{0}", govAction.newsFlag);
			stringWriter.WriteLine("  news_priority:{0}", govAction.newsPriority);
			stringWriter.WriteLine("  news_content:{0}", govAction.newsContent);
			stringWriter.WriteLine("  news_category:{0}", govAction.newsCategory);
			stringWriter.WriteLine();
		}
		return stringWriter.ToString();
	}
}
