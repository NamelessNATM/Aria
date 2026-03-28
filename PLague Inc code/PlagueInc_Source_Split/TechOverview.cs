// Extracted from Monolith
	public class TechOverview
	{
		public Technology.ETechType techType;

		public UILabel titleLabel;

		public UILabel descriptionLabel;
	}

	public TechOverview[] techOverview;

	public void SetTechType(Technology.ETechType techType)
	{
		for (int i = 0; i < techOverview.Length; i++)
		{
			if (techOverview[i].techType == techType)
			{
				NGUITools.SetActive(techOverview[i].titleLabel.gameObject, state: true);
				NGUITools.SetActive(techOverview[i].descriptionLabel.gameObject, state: true);
			}
			else
			{
				NGUITools.SetActive(techOverview[i].titleLabel.gameObject, state: false);
				NGUITools.SetActive(techOverview[i].descriptionLabel.gameObject, state: false);
			}
		}
	}
}
