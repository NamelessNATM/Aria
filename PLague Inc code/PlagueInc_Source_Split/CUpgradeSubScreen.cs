// Extracted from Monolith
public class CUpgradeSubScreen : IGameSubScreen, ITutorial
{
	public UIImageButton evolve;

	public UIImageButton devolve;

	public UILabel costTitle;

	public UILabel costLabel;

	public UILabel infoLabel;

	public UILabel nameLabel;

	public UITexture evolveCustom;

	public UISprite evolveSprite;

	public UISprite overlaySprite;

	public UITexture overlayCustom;

	public UISprite numberSprite;

	public UISprite backgroundSprite;

	public List<TooltipDiseaseEvolveButton> EvolveTooltips = new List<TooltipDiseaseEvolveButton>();

	public GameObject hexParent;

	public float newAlpha = 0.5f;

	private CDiseaseScreen diseaseScreen;

	private Disease disease;

	private Technology tech;

	private TechHex hex;

	private float techClickTime = -1f;

	private bool enableButtons = true;

	private CConfirmOverlay mpConfirm => CUIManager.instance.redSmallConfirmOverlay;

	public override void Initialise()
	{
		base.Initialise();
		diseaseScreen = gameScreen as CDiseaseScreen;
		UIEventListener uIEventListener = UIEventListener.Get(evolve.gameObject);
		uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnClickEvolve));
		UIEventListener uIEventListener2 = UIEventListener.Get(devolve.gameObject);
		uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, new UIEventListener.VoidDelegate(OnClickDeEvolve));
		CActionManager.instance.AddListener("SC_INPUT_EVOLVE", EvolveAction, base.gameObject);
		CActionManager.instance.AddListener("SC_INPUT_DEVOLVE", DevolveAction, base.gameObject);
		CActionManager.instance.AddListener("INPUT_CONTINUE", OnAccept, base.gameObject);
		TutorialSystem.RegisterInterface(this);
	}

	public void Reset()
	{
		tech = null;
	}

	public void SetUpgrade(TechHex h, Technology t, Disease d)
	{
		if (t == tech && Time.time - techClickTime < 0.3f)
		{
			techClickTime = -1f;
			OnAccept(CActionManager.ActionType.START);
			Refresh();
		}
		else
		{
			techClickTime = Time.time;
			hex = h;
			tech = t;
			disease = d;
			Refresh();
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		if (tech == null)
		{
			evolve.gameObject.SetActive(value: false);
			devolve.gameObject.SetActive(value: false);
			costLabel.text = string.Empty;
			infoLabel.text = string.Empty;
			nameLabel.text = string.Empty;
			hexParent.SetActive(value: false);
			return;
		}
		foreach (TooltipDiseaseEvolveButton evolveTooltip in EvolveTooltips)
		{
			evolveTooltip.Technology = tech;
		}
		int num = 0;
		bool flag = disease.IsTechEvolved(tech);
		backgroundSprite.spriteName = CGameManager.GetTechBackground(tech.techHexType, flag);
		if (flag)
		{
			evolve.gameObject.SetActive(value: false);
			num = disease.GetDeEvolveCost(tech);
			if (tech.cantDevolve || tech.devolveCostMultipler == -1f)
			{
				devolve.gameObject.SetActive(value: false);
				costTitle.gameObject.SetActive(value: false);
				costLabel.gameObject.SetActive(value: true);
			}
			else
			{
				devolve.gameObject.SetActive(value: true);
				costTitle.gameObject.SetActive(value: true);
				costLabel.gameObject.SetActive(value: true);
				if (disease.evoPoints >= disease.GetDeEvolveCost(tech) && enableButtons)
				{
					devolve.isEnabled = true;
					devolve.transform.FindChild("Background/Icon_DNA").gameObject.GetComponent<UISprite>().alpha = 1f;
					devolve.transform.FindChild("Background/Text_Evolve").gameObject.GetComponent<UILabel>().alpha = 1f;
				}
				else
				{
					devolve.isEnabled = false;
					devolve.transform.FindChild("Background/Icon_DNA").gameObject.GetComponent<UISprite>().alpha = newAlpha;
					devolve.transform.FindChild("Background/Text_Evolve").gameObject.GetComponent<UILabel>().alpha = newAlpha;
				}
			}
		}
		else
		{
			devolve.gameObject.SetActive(value: false);
			evolve.gameObject.SetActive(value: true);
			costTitle.gameObject.SetActive(value: true);
			costLabel.gameObject.SetActive(value: true);
			num = disease.GetEvolveCost(tech);
			if (disease.evoPoints >= num && enableButtons)
			{
				evolve.isEnabled = true;
				evolve.transform.FindChild("Background/Icon_DNA").gameObject.GetComponent<UISprite>().alpha = 1f;
				evolve.transform.FindChild("Background/Text_Evolve").gameObject.GetComponent<UILabel>().alpha = 1f;
			}
			else
			{
				evolve.isEnabled = false;
				evolve.transform.FindChild("Background/Icon_DNA").gameObject.GetComponent<UISprite>().alpha = newAlpha;
				evolve.transform.FindChild("Background/Text_Evolve").gameObject.GetComponent<UILabel>().alpha = newAlpha;
			}
		}
		nameLabel.text = CLocalisationManager.GetText(tech.name).ToUpper();
		infoLabel.text = "   " + CLocalisationManager.GetText(tech.description);
		if (flag && (tech.cantDevolve || tech.devolveCostMultipler == -1f))
		{
			costLabel.text = CLocalisationManager.GetText("IG_MouseOver_Help_TechHex_Evolved_Final").Replace("%name", string.Empty);
		}
		else if (num < 0)
		{
			costTitle.text = CLocalisationManager.GetText("IG_Refund");
			costLabel.text = CLocalisationManager.GetText("IG_DNA_Points").Replace("%DNA", Mathf.Abs(num).ToString());
		}
		else
		{
			costTitle.text = CLocalisationManager.GetText("IG_Cost");
			costLabel.text = CLocalisationManager.GetText("IG_DNA_Points").Replace("%DNA", Mathf.Abs(num).ToString());
		}
		hexParent.SetActive(value: true);
		string text = ((!flag) ? string.Empty : "_0");
		if (tech.customGraphic != null)
		{
			NGUITools.SetActive(evolveSprite.gameObject, state: false);
			NGUITools.SetActive(evolveCustom.gameObject, state: true);
			evolveCustom.material.SetFloat("_MaskInvert", flag ? 1 : 0);
			evolveCustom.mainTexture = tech.customGraphic;
		}
		else
		{
			NGUITools.SetActive(evolveSprite.gameObject, state: true);
			NGUITools.SetActive(evolveCustom.gameObject, state: false);
			evolveSprite.spriteName = tech.baseGraphic + text;
		}
		string number = tech.GetNumber();
		NGUITools.SetActive(numberSprite.gameObject, number != null);
		if (number != null)
		{
			numberSprite.spriteName = number;
		}
		if (tech.customOverlay != null)
		{
			NGUITools.SetActive(overlaySprite.gameObject, state: false);
			NGUITools.SetActive(overlayCustom.gameObject, state: true);
			overlayCustom.mainTexture = tech.customOverlay;
			return;
		}
		number = tech.GetOverlay();
		NGUITools.SetActive(overlaySprite.gameObject, number != null);
		NGUITools.SetActive(overlayCustom.gameObject, state: false);
		if (number != null)
		{
			overlaySprite.spriteName = number + text;
		}
	}

	private void OnAccept(CActionManager.ActionType type)
	{
		if (type == CActionManager.ActionType.START && enableButtons)
		{
			if (evolve.gameObject.activeSelf && evolve.isEnabled)
			{
				OnClickEvolve(null);
			}
			else if (devolve.gameObject.activeSelf && devolve.isEnabled)
			{
				OnClickDeEvolve(null);
			}
		}
	}

	private void EvolveAction(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START && evolve.isEnabled)
		{
			OnClickEvolve(null);
		}
	}

	private void OnClickEvolve(GameObject clicked)
	{
		if (!World.instance.gameEnded && tech != null)
		{
			diseaseScreen.EvolveDisease(hex, tech, devolve: false, CGameManager.localPlayerInfo.disease.evoPointsSpent);
			CGameManager.game.EvolveTech(tech);
		}
	}

	private void OnClickDeEvolve(GameObject clicked)
	{
		if ((CGameManager.gameType != IGame.GameType.Tutorial || !TutorialSystem.IsModuleSectionActive("Evolving a Tech")) && tech != null)
		{
			mpConfirm.ShowLocalised("IG_Disease_Devolve_Confirm_Title", "IG_Disease_Devolve_Confirm_Text", "No", "Yes", cancelDevolve, acceptDevolve);
			diseaseScreen.PreviewTechDevolve(tech);
		}
	}

	private void cancelDevolve()
	{
		diseaseScreen.PreviewTechDevolve(null);
	}

	private void DevolveAction(CActionManager.ActionType actionType)
	{
		if (actionType == CActionManager.ActionType.START && devolve.isEnabled)
		{
			acceptDevolve();
		}
	}

	private void acceptDevolve()
	{
		if (tech != null)
		{
			diseaseScreen.EvolveDisease(hex, tech, devolve: true, CGameManager.localPlayerInfo.disease.evoPointsSpent);
			CGameManager.game.DeEvolveTech(tech);
		}
		diseaseScreen.PreviewTechDevolve(null);
	}

	public void EnableEvolveButtons(bool b)
	{
		enableButtons = b;
		if (!b)
		{
			evolve.isEnabled = b;
			devolve.isEnabled = b;
		}
		Refresh();
	}

	public void OnTutorialBegin(AurochDigital.Tutorial.Module withModule)
	{
	}

	public void OnTutorialComplete(AurochDigital.Tutorial.Module completedModule)
	{
	}

	public void OnTutorialSkip(AurochDigital.Tutorial.Module skippedModule)
	{
	}

	public void OnTutorialModeExit(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialSuspend(AurochDigital.Tutorial.Module currentModule)
	{
	}

	public void OnTutorialResume(AurochDigital.Tutorial.Module currentModule)
	{
	}
}
