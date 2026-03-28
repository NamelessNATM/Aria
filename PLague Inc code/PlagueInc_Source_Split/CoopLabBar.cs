// Extracted from Monolith
public class CoopLabBar : MonoBehaviour
{
	public int labWarningDays = 5;

	public float globalPriorityDiffForTransition = 0.15f;

	public GameObject labIcon;

	public UISprite labIconSprite;

	public GameObject labNone;

	public Animator expandAnimator;

	public Animator highlightAnimator;

	public Animator[] p1LabAnimators;

	public Animator[] p2LabAnimators;

	public Animator p1AttentionAnimator;

	public Animator p2AttentionAnimator;

	public Animator p1CuredAnimator;

	public Animator p2CuredAnimator;

	public Animator p1DeadAnimator;

	public Animator p2DeadAnimator;

	public GameObject p1DestroyedLabGameObject;

	public GameObject p2DestroyedLabGameObject;

	public UILabel p1DestroyedLabCounter;

	public UILabel p2DestroyedLabCounter;

	public UILabel p1ActiveLabCounter;

	public UILabel p2ActiveLabCounter;

	[Header("Tooltips")]
	public TooltipObject nextLabTooltip;

	public TooltipObject p1CuredLabsTooltip;

	public TooltipObject p2CuredLabsTooltip;

	public TooltipObject p1DestroyedLabsTooltip;

	public TooltipObject p2DestroyedLabsTooltip;

	private CoopDisease p1Disease;

	private CoopDisease p2Disease;

	private CoopWorld world;

	private float p1LastGlobalPriority;

	private float p2LastGlobalPriority;

	private float p1LastDiffGlobalPriority;

	private float p2LastDiffGlobalPriority;

	public void Setup()
	{
		p1Disease = (CoopDisease)CNetworkManager.network.LocalPlayerInfo.disease;
		p2Disease = ((p1Disease != World.instance.diseases[0]) ? ((CoopDisease)World.instance.diseases[0]) : ((CoopDisease)World.instance.diseases[1]));
		world = (CoopWorld)World.instance;
		p1LastGlobalPriority = 0f;
		p2LastGlobalPriority = 0f;
		p1LastDiffGlobalPriority = 0f;
		p2LastDiffGlobalPriority = 0f;
		base.gameObject.SetActive(value: true);
		Refresh();
	}

	public void Refresh()
	{
		expandAnimator.SetBool("Expanded", p1Disease.diseaseNoticed || p2Disease.diseaseNoticed);
		if (world.labPriorityDisease != null && world.coopLabCounter > world.minCountForLab - labWarningDays)
		{
			highlightAnimator.SetBool("HighlightP1", world.labPriorityDisease == p1Disease);
			highlightAnimator.SetBool("HighlightP2", world.labPriorityDisease == p2Disease);
			UpdateLabDisplay(p1Disease, p1Disease.coopLabCounter, p1Disease == world.labPriorityDisease);
			UpdateLabDisplay(p2Disease, p2Disease.coopLabCounter, p2Disease == world.labPriorityDisease);
		}
		else
		{
			highlightAnimator.SetBool("HighlightP1", value: false);
			highlightAnimator.SetBool("HighlightP2", value: false);
			UpdateLabDisplay(p1Disease, p1Disease.coopLabCounter);
			UpdateLabDisplay(p2Disease, p2Disease.coopLabCounter);
		}
		if (world.labPriorityDisease != null)
		{
			labNone.SetActive(value: false);
			labIcon.SetActive(value: true);
			labIconSprite.spriteName = ((world.labPriorityDisease != p1Disease) ? "MP_CO_Lab_P2" : "MP_CO_Lab_P1");
		}
		else
		{
			labIcon.SetActive(value: false);
			labNone.SetActive(value: true);
		}
		UpdateAttentionIndicators();
		p1CuredAnimator.SetBool("Cured", p1Disease.isDefeated && p1Disease.defeatType == Disease.EDefeatType.CURED);
		p2CuredAnimator.SetBool("Cured", p2Disease.isDefeated && p2Disease.defeatType == Disease.EDefeatType.CURED);
		p1DeadAnimator.SetBool("Dead", p1Disease.isDefeated && p1Disease.defeatType == Disease.EDefeatType.DEAD);
		p2DeadAnimator.SetBool("Dead", p2Disease.isDefeated && p2Disease.defeatType == Disease.EDefeatType.DEAD);
		if (p1DestroyedLabGameObject.activeSelf != p1Disease.coopLabsDestroyed > 0)
		{
			p1DestroyedLabGameObject.SetActive(p1Disease.coopLabsDestroyed > 0);
		}
		if (p2DestroyedLabGameObject.activeSelf != p2Disease.coopLabsDestroyed > 0)
		{
			p2DestroyedLabGameObject.SetActive(p2Disease.coopLabsDestroyed > 0);
		}
		if (p1DestroyedLabGameObject.activeInHierarchy)
		{
			p1DestroyedLabCounter.SetText(p1Disease.coopLabsDestroyed + "X");
		}
		if (p2DestroyedLabGameObject.activeInHierarchy)
		{
			p2DestroyedLabCounter.SetText(p2Disease.coopLabsDestroyed + "X");
		}
		UpdateTooltips();
	}

	private void UpdateLabDisplay(CoopDisease disease, int labCount, bool incomingLab = false)
	{
		bool flag = labCount > 3;
		for (int i = 0; i < 3; i++)
		{
			bool flag2 = ((!flag) ? (i < labCount + Convert.ToInt32(incomingLab)) : (i == 0));
			bool value = incomingLab && labCount < 3 && i == labCount;
			if (disease == p1Disease)
			{
				p1LabAnimators[i].gameObject.SetActive(flag2);
				if (flag2)
				{
					p1LabAnimators[i].SetBool("Incoming", value);
				}
			}
			else
			{
				p2LabAnimators[i].gameObject.SetActive(flag2);
				if (flag2)
				{
					p2LabAnimators[i].SetBool("Incoming", value);
				}
			}
		}
		UILabel uILabel = ((disease != p1Disease) ? p2ActiveLabCounter : p1ActiveLabCounter);
		uILabel.SetText((!flag) ? string.Empty : (labCount + "X"));
	}

	private void UpdateAttentionIndicators()
	{
		if (p1Disease.globalPriority != p1LastGlobalPriority)
		{
			p1LastDiffGlobalPriority = p1LastGlobalPriority;
			p1LastGlobalPriority = p1Disease.globalPriority;
		}
		if (p2Disease.globalPriority != p2LastGlobalPriority)
		{
			p2LastDiffGlobalPriority = p2LastGlobalPriority;
			p2LastGlobalPriority = p2Disease.globalPriority;
		}
		bool flag = p1Disease.globalPriority > p1LastDiffGlobalPriority;
		bool flag2 = p2Disease.globalPriority > p2LastDiffGlobalPriority;
		if (p1Disease.diseaseNoticed && p2Disease.diseaseNoticed)
		{
			if (p1Disease.globalPriority > p2Disease.globalPriority)
			{
				if (!p1Disease.isDefeated)
				{
					p1AttentionAnimator.SetBool("On", value: true);
					p1AttentionAnimator.SetBool("Flashing", value: false);
					if (flag2 && p2Disease.globalPriority > Mathf.Max(0f, p1Disease.globalPriority - globalPriorityDiffForTransition))
					{
						p2AttentionAnimator.SetBool("On", value: true);
						p2AttentionAnimator.SetBool("Flashing", value: true);
					}
					else
					{
						p2AttentionAnimator.SetBool("On", value: false);
					}
				}
				else
				{
					p1AttentionAnimator.SetBool("On", value: false);
					p2AttentionAnimator.SetBool("On", value: true);
					p2AttentionAnimator.SetBool("Flashing", value: false);
				}
			}
			else if (p1Disease.globalPriority < p2Disease.globalPriority)
			{
				if (!p2Disease.isDefeated)
				{
					p2AttentionAnimator.SetBool("On", value: true);
					p2AttentionAnimator.SetBool("Flashing", value: false);
					if (flag && p1Disease.globalPriority > Mathf.Max(0f, p2Disease.globalPriority - globalPriorityDiffForTransition))
					{
						p1AttentionAnimator.SetBool("On", value: true);
						p1AttentionAnimator.SetBool("Flashing", value: true);
					}
					else
					{
						p1AttentionAnimator.SetBool("On", value: false);
					}
				}
				else
				{
					p2AttentionAnimator.SetBool("On", value: false);
					p1AttentionAnimator.SetBool("On", value: true);
					p1AttentionAnimator.SetBool("Flashing", value: false);
				}
			}
			else if (world.labPriorityDisease != null)
			{
				if (world.labPriorityDisease == p1Disease)
				{
					p1AttentionAnimator.SetBool("On", value: true);
					p1AttentionAnimator.SetBool("Flashing", value: false);
					if (flag2)
					{
						p2AttentionAnimator.SetBool("On", value: true);
						p2AttentionAnimator.SetBool("Flashing", value: true);
					}
					else
					{
						p2AttentionAnimator.SetBool("On", value: false);
					}
				}
				else
				{
					p2AttentionAnimator.SetBool("On", value: true);
					p2AttentionAnimator.SetBool("Flashing", value: false);
					if (flag)
					{
						p1AttentionAnimator.SetBool("On", value: true);
						p1AttentionAnimator.SetBool("Flashing", value: true);
					}
					else
					{
						p1AttentionAnimator.SetBool("On", value: false);
					}
				}
			}
			else
			{
				p1AttentionAnimator.SetBool("On", value: false);
				p2AttentionAnimator.SetBool("On", value: false);
			}
		}
		else if (p1Disease.diseaseNoticed && !p1Disease.isDefeated)
		{
			p2AttentionAnimator.SetBool("On", value: false);
			p1AttentionAnimator.SetBool("On", value: true);
			p1AttentionAnimator.SetBool("Flashing", value: false);
		}
		else if (p2Disease.diseaseNoticed && !p2Disease.isDefeated)
		{
			p1AttentionAnimator.SetBool("On", value: false);
			p2AttentionAnimator.SetBool("On", value: true);
			p2AttentionAnimator.SetBool("Flashing", value: false);
		}
	}

	private void UpdateTooltips()
	{
		if (nextLabTooltip.gameObject.activeInHierarchy)
		{
			if (world.labPriorityDisease == null)
			{
				nextLabTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_Both_Next";
			}
			else if (world.labPriorityDisease == p1Disease)
			{
				nextLabTooltip.Variables["s"] = p1Disease.name;
				nextLabTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_One_Next";
			}
			else
			{
				nextLabTooltip.Variables["s"] = p2Disease.name;
				nextLabTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_One_Next";
			}
		}
		if (p1CuredLabsTooltip.gameObject.activeInHierarchy)
		{
			if (p1Disease.isDefeated)
			{
				p1CuredLabsTooltip.Variables["s"] = p1Disease.name;
				if (p1Disease.defeatType == Disease.EDefeatType.CURED)
				{
					p1CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cured";
				}
				else
				{
					p1CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Dead";
				}
			}
			else
			{
				p1CuredLabsTooltip.Variables["labs"] = p1Disease.coopLabCounter.ToString();
				p1CuredLabsTooltip.Variables["disease"] = p1Disease.name;
				p1CuredLabsTooltip.Variables["s"] = p1Disease.name;
				if (p1Disease.coopLabCounter == 0)
				{
					p1CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_None";
				}
				else if (p1Disease.coopLabCounter == 1)
				{
					p1CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_Singular_Now";
				}
				else
				{
					p1CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_One_Now";
				}
			}
		}
		if (p2CuredLabsTooltip.gameObject.activeInHierarchy)
		{
			if (p2Disease.isDefeated)
			{
				p2CuredLabsTooltip.Variables["s"] = p2Disease.name;
				if (p2Disease.defeatType == Disease.EDefeatType.CURED)
				{
					p2CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cured";
				}
				else
				{
					p2CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Dead";
				}
			}
			else
			{
				p2CuredLabsTooltip.Variables["labs"] = p2Disease.coopLabCounter.ToString();
				p2CuredLabsTooltip.Variables["disease"] = p2Disease.name;
				p2CuredLabsTooltip.Variables["s"] = p2Disease.name;
				if (p2Disease.coopLabCounter == 0)
				{
					p2CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_None";
				}
				else if (p2Disease.coopLabCounter == 1)
				{
					p2CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_Singular_Now";
				}
				else
				{
					p2CuredLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_One_Now";
				}
			}
		}
		if (p1CuredLabsTooltip.gameObject.activeInHierarchy)
		{
			p1DestroyedLabsTooltip.Variables["s"] = p1Disease.coopLabsDestroyed.ToString();
			p1DestroyedLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_Destroyed";
		}
		if (p2CuredLabsTooltip.gameObject.activeInHierarchy)
		{
			p2DestroyedLabsTooltip.Variables["s"] = p2Disease.coopLabsDestroyed.ToString();
			p2DestroyedLabsTooltip.LocalisationTag = "IG_MouseOver_Help_Coop_Bar_Cure_Destroyed";
		}
	}
}
