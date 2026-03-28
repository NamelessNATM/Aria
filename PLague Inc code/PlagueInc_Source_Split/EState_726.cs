// Extracted from Monolith
	public enum EState
	{
		AVAILABLE,
		USED,
		INSERTED,
		DISABLED
	}

	public UISprite bgSpr;

	public UISprite iconSpr;

	public CControllerCursorAnchor cursorAnchor;

	public EState state { get; private set; }

	public Gene gene { get; private set; }

	public int slotId { get; private set; }

	public void Init(int slotId, Gene gene)
	{
		this.gene = gene;
		this.slotId = slotId;
		RefreshInfo();
	}

	public void UpdateState(EState state)
	{
		this.state = state;
		RefreshState();
	}

	private void RefreshInfo()
	{
		nameLbl.text = CLocalisationManager.GetText(gene.geneName);
		bgSpr.spriteName = CGameManager.GetGeneBackgroundSprite(gene.id, state == EState.DISABLED);
		if (gene.id == "_empty")
		{
			iconSpr.gameObject.SetActive(value: false);
			return;
		}
		if (gene.id == "_indev")
		{
			iconSpr.spriteName = "gene_in_development_0";
			iconSpr.gameObject.SetActive(value: true);
			return;
		}
		if (state == EState.DISABLED)
		{
			iconSpr.spriteName = gene.geneGraphic.Replace("'", string.Empty);
		}
		else
		{
			iconSpr.spriteName = gene.geneGraphic.Replace("'", string.Empty) + "_0";
		}
		iconSpr.gameObject.SetActive(value: true);
	}

	private void RefreshState()
	{
		switch (state)
		{
		case EState.USED:
			anim.SetTrigger("MP_Toggle_Content_Used");
			break;
		case EState.DISABLED:
			anim.SetTrigger("MP_Toggle_Content_Disabled");
			break;
		case EState.INSERTED:
			anim.SetTrigger("MP_Toggle_Content_Inserted");
			break;
		default:
			anim.SetTrigger("MP_Toggle_Content_Default");
			break;
		}
	}
}
