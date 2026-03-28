// Extracted from Monolith
public static class ScenarioDataExporter
{
	private static string ReplaceReturnswithLineBreak(string txt)
	{
		if (txt == null)
		{
			return string.Empty;
		}
		txt = txt.Replace("\r\n", "\n");
		txt = txt.Replace("\r", "\n");
		return txt.Replace("\n", "*ret*");
	}

	public static string StartExport(Disease plague, Country nexus, ScenarioInformation scenario)
	{
		scenario.scenDescription = ReplaceReturnswithLineBreak(scenario.scenDescription);
		scenario.scenInitPopup1Title = ReplaceReturnswithLineBreak(scenario.scenInitPopup1Title);
		scenario.scenInitPopup2Title = ReplaceReturnswithLineBreak(scenario.scenInitPopup2Title);
		scenario.scenInitPopup1Text = ReplaceReturnswithLineBreak(scenario.scenInitPopup1Text);
		scenario.scenInitPopup2Text = ReplaceReturnswithLineBreak(scenario.scenInitPopup2Text);
		scenario.scenEndMessageTitle = ReplaceReturnswithLineBreak(scenario.scenEndMessageTitle);
		scenario.scenEndMessageText = ReplaceReturnswithLineBreak(scenario.scenEndMessageText);
		scenario.scenEndGameTagline = ReplaceReturnswithLineBreak(scenario.scenEndGameTagline);
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		stringWriter.WriteLine("Scenario Information:");
		stringWriter.WriteLine(" scen_title:{0}", scenario.scenTitle);
		stringWriter.WriteLine(" scen_description:{0}", scenario.scenDescription);
		stringWriter.WriteLine(" scen_icon:{0}", scenario.scenIcon);
		stringWriter.WriteLine(" scen_created_date:{0}", scenario.scenCreatedDate);
		stringWriter.WriteLine(" scen_edited_date:{0}", scenario.scenEditedDate);
		stringWriter.WriteLine(" scen_start_date:{0}", scenario.scenStartDate);
		stringWriter.WriteLine(" scen_name:{0}", scenario.scenName);
		if (!string.IsNullOrEmpty(scenario.scenPlagueType))
		{
			stringWriter.WriteLine(" scen_plague_type:{0}", scenario.scenPlagueType);
		}
		else if (plague != null)
		{
			stringWriter.WriteLine(" scen_plague_type:{0}", plague.diseaseType);
		}
		stringWriter.WriteLine(" scen_difficulty:{0}", scenario.scenDifficulty);
		stringWriter.WriteLine(" scen_genes:{0}", scenario.scenGenes);
		if (nexus != null)
		{
			stringWriter.WriteLine(" scen_nexus:{0}", nexus.id);
			stringWriter.WriteLine("  scen_nexus_pop_infected:{0}", nexus.totalInfected);
			stringWriter.WriteLine("  scen_nexus_pop_dead:{0}", nexus.deadPopulation);
			stringWriter.WriteLine("  scen_nexus_pop_zombie:{0}", nexus.totalZombie);
		}
		stringWriter.WriteLine(" scen_auto_load:{0}", 0);
		stringWriter.WriteLine(" scen_init_popup1_title:{0}", scenario.scenInitPopup1Title);
		stringWriter.WriteLine(" scen_init_popup1_text:{0}", scenario.scenInitPopup1Text);
		stringWriter.WriteLine(" scen_init_popup2_title:{0}", scenario.scenInitPopup2Title);
		stringWriter.WriteLine(" scen_init_popup2_text:{0}", scenario.scenInitPopup2Text);
		stringWriter.WriteLine(" scen_end_message_image:{0}", scenario.scenEndMessageImage);
		stringWriter.WriteLine(" scen_end_message_title:{0}", scenario.scenEndMessageTitle);
		stringWriter.WriteLine(" scen_end_message_text:{0}", scenario.scenEndMessageText);
		stringWriter.WriteLine(" scen_end_game_tagline:{0}", scenario.scenEndGameTagline);
		return stringWriter.ToString();
	}
}
