// Extracted from Monolith
	public enum EState
	{
		AVAILABLE,
		INSERTED,
		DISABLED
	}

	public UISprite iconSpr;

	public CControllerCursorAnchor cursorAnchor;

	public EState state { get; private set; }

	public Disease.EDiseaseType diseaseType { get; private set; }

	public void Init(Disease.EDiseaseType diseaseType)
	{
		this.diseaseType = diseaseType;
		RefreshInfo();
	}

	public void UpdateState(EState state)
	{
		this.state = state;
		RefreshState();
	}

	private void RefreshInfo()
	{
		nameLbl.text = CGameManager.GetDiseaseNameLoc(diseaseType);
		iconSpr.spriteName = CGameManager.GetDiseaseSprite(diseaseType);
	}

	private void RefreshState()
	{
		switch (state)
		{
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
