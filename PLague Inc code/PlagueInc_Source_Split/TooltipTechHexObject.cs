// Extracted from Monolith
public class TooltipTechHexObject : TooltipBase
{
	public string evolvedTag = "IG_MouseOver_Help_TechHex_Evolved";

	public string evolvedFinalTag = "IG_MouseOver_Help_TechHex_Evolved_Final";

	public string unevolvedTag = "IG_MouseOver_Help_TechHex_Unevolved";

	public string refundTag = "IG_MouseOver_Help_TechHex_Refund";

	public TechHex hex;

	public override Dictionary<string, string> Variables
	{
		get
		{
			if (hex.technology == null)
			{
				return null;
			}
			Disease localPlayerDisease = CInterfaceManager.instance.localPlayerDisease;
			int num = ((!localPlayerDisease.techEvolved.Contains(hex.technology.id)) ? localPlayerDisease.GetEvolveCost(hex.technology) : localPlayerDisease.GetDeEvolveCost(hex.technology));
			string text = Localised(refundTag) + " ";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("tech", Localised(hex.technology.name));
			dictionary.Add("name", Localised(hex.technology.name));
			dictionary.Add("cost", Mathf.Abs(num).ToString());
			dictionary.Add("refund", (num >= 0) ? string.Empty : text);
			return dictionary;
		}
	}

	public override bool Refresh()
	{
		if (hex.technology == null)
		{
			return false;
		}
		Disease localPlayerDisease = CInterfaceManager.instance.localPlayerDisease;
		bool flag = localPlayerDisease.techEvolved.Contains(hex.technology.id);
		if (!localPlayerDisease.CanEvolve(hex.technology))
		{
			return false;
		}
		if (flag)
		{
			LocalisationTag = ((!localPlayerDisease.CanDeEvolve(hex.technology)) ? evolvedFinalTag : evolvedTag);
		}
		else
		{
			LocalisationTag = unevolvedTag;
		}
		return true;
	}
}
