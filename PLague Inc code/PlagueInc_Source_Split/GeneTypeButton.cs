// Extracted from Monolith
public class GeneTypeButton : MonoBehaviour
{
	public Gene.EGeneCategory category;

	public UISprite icon;

	public UISprite iconBase;

	public UILabel nameLabel;

	public bool showAddNew = true;

	internal CGSGeneSubScreen subScreen;

	public Gene selected;

	public UILabel selectedOverlay;

	private UIImageButton imageButton;

	private string[] spriteNames = new string[15]
	{
		"Gene_Small_Base_Unselected", "Gene_Small_Base_Locked", "Gene_Small_Base_Selected", "Gene_Small_Base_Unselected", "Gene_Small_Necroa_Locked", "Gene_Small_Necroa_Selected", "Gene_Small_Base_Unselected", "Gene_Small_Human_Locked", "Gene_Small_Human_Selected", "Gene_Small_Base_Unselected",
		"Gene_Small_Ape_Locked", "Gene_Small_Ape_Selected", "Gene_Small_Base_Unselected", "Gene_Small_Vampire_Locked", "Gene_Small_Vampire_Selected"
	};

	private void Awake()
	{
		imageButton = GetComponent<UIImageButton>();
	}

	public void Clear()
	{
		SetSelected(isActive: false);
		ChooseGene(null);
	}

	public void ChooseGene(Gene gene)
	{
		int num = 0;
		if (category == Gene.EGeneCategory.zombie)
		{
			num = 3;
		}
		if (category == Gene.EGeneCategory.simian1)
		{
			num = 6;
		}
		if (category == Gene.EGeneCategory.simian2)
		{
			num = 9;
		}
		if (category == Gene.EGeneCategory.blood || category == Gene.EGeneCategory.flight || category == Gene.EGeneCategory.shadow)
		{
			num = 12;
		}
		selected = gene;
		if (gene == null)
		{
			if (showAddNew)
			{
				nameLabel.text = CLocalisationManager.GetText("Insert Gene");
				icon.enabled = false;
				iconBase.spriteName = spriteNames[num];
			}
			else
			{
				nameLabel.text = CLocalisationManager.GetText("None");
				icon.enabled = false;
				iconBase.spriteName = spriteNames[num + 1];
			}
		}
		else
		{
			iconBase.spriteName = spriteNames[num + 2];
			nameLabel.text = CLocalisationManager.GetText(gene.geneName);
			icon.spriteName = gene.geneGraphic.Replace("'", string.Empty) + "_0";
			icon.enabled = true;
		}
	}

	public void OnClick()
	{
		if (subScreen != null)
		{
			subScreen.ChooseCategory(category);
		}
	}

	public void SetSelected(bool isActive)
	{
		if ((bool)imageButton)
		{
			imageButton.OnSelected(isActive);
		}
		if (selected != null)
		{
			int num = 0;
			if (category == Gene.EGeneCategory.zombie)
			{
				num = 3;
			}
			if (category == Gene.EGeneCategory.simian1)
			{
				num = 6;
			}
			if (category == Gene.EGeneCategory.simian2)
			{
				num = 9;
			}
			if (category == Gene.EGeneCategory.blood || category == Gene.EGeneCategory.flight || category == Gene.EGeneCategory.shadow)
			{
				num = 12;
			}
			iconBase.spriteName = spriteNames[num + 2];
		}
	}
}
