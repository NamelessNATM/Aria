// Extracted from Monolith
	public enum EState
	{
		NONE,
		DISEASE,
		GENE_1,
		GENE_2,
		GENE_3
	}

	private const float DOUBLE_CLICK_TIME = 0.5f;

	private bool isCheatUnlockAll;

	[Header("Prefabs")]
	public LobbyPlagueEditorDiseaseItem diseaseItemPfb;

	public LobbyPlagueEditorGeneItem geneItemPfb;

	[Header("UI")]
	public LobbyPlagueEditorDiseaseDetailsUI diseaseDetailsUI;

	public LobbyPlagueEditorGeneDetailsUI geneDetailsUI;

	public UIButton acceptChangesBtn;

	public LobbyPlagueEditorMenuItem menuDiseaseItem;

	public LobbyPlagueEditorMenuItem menuGene1Item;

	public LobbyPlagueEditorMenuItem menuGene2Item;

	public LobbyPlagueEditorMenuItem menuGene3Item;

	public UILabel titleLabel;

	public UILabel unlockedLabel;

	public UILabel unlockedPerLabel;

	public UISprite unlockedProgressBar;

	public UIGrid itemGrid;

	public UIDraggablePanel itemDragPanel;

	private List<LobbyPlagueEditorBaseItem> gridItemList = new List<LobbyPlagueEditorBaseItem>();

	public Animator anim;

	private LobbyPlagueEditorDiseaseItem[] diseasePrefabPool;

	private LobbyPlagueEditorGeneItem[] genePrefabPool;

	private Transform poolHolder;

	private List<Disease.EDiseaseType> availableDiseaseTypes;

	private List<Gene> availableGenes;

	private float lastItemSelectionMark;

	private Disease.EDiseaseType lastDiseaseTypeItemSelection;

	private Gene lastGeneItemSelection;

	private int lastGeneSlotIdItemSelection;

	private bool isActive;

	private IGame.GameType gameType;

	public EState state { get; private set; }

	public Disease.EDiseaseType insertedDiseaseType { get; private set; }

	public Gene[] insertedGenes { get; private set; }

	public void Init(IGame.GameType gameType, List<Disease.EDiseaseType> diseaseTypes, List<Gene> availableGenes)
	{
		this.gameType = gameType;
		availableDiseaseTypes = diseaseTypes;
		insertedDiseaseType = (Disease.EDiseaseType)PlayerPrefs.GetInt("MP_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + "Last_Disease_Selected", (int)insertedDiseaseType);
		this.availableGenes = new List<Gene>();
		this.availableGenes.AddRange(availableGenes);
		insertedGenes = new Gene[3]
		{
			this.availableGenes[0],
			this.availableGenes[0],
			this.availableGenes[0]
		};
		for (int i = 0; i < insertedGenes.Length; i++)
		{
			string @string = PlayerPrefs.GetString("MP_" + ((gameType != IGame.GameType.CoopMP) ? string.Empty : "Coop_") + "Last_Gene_Selected_" + (i + 1), string.Empty);
			for (int j = 0; j < this.availableGenes.Count; j++)
			{
				if (@string == this.availableGenes[j].id)
				{
					insertedGenes[i] = this.availableGenes[j];
					break;
				}
			}
		}
		poolHolder = new GameObject("_PrefabPool").transform;
		poolHolder.parent = base.transform;
		diseasePrefabPool = new LobbyPlagueEditorDiseaseItem[10];
		for (int k = 0; k < diseasePrefabPool.Length; k++)
		{
			diseasePrefabPool[k] = UnityEngine.Object.Instantiate(diseaseItemPfb);
			diseasePrefabPool[k].gameObject.SetActive(value: false);
			diseasePrefabPool[k].transform.parent = poolHolder;
			diseasePrefabPool[k].cursorAnchor.panel = itemDragPanel.GetComponent<UIPanel>();
		}
		genePrefabPool = new LobbyPlagueEditorGeneItem[30];
		for (int l = 0; l < genePrefabPool.Length; l++)
		{
			genePrefabPool[l] = UnityEngine.Object.Instantiate(geneItemPfb);
			genePrefabPool[l].gameObject.SetActive(value: false);
			genePrefabPool[l].transform.parent = poolHolder;
			genePrefabPool[l].cursorAnchor.panel = itemDragPanel.GetComponent<UIPanel>();
		}
		EventDelegate.Add(menuDiseaseItem.mainTgl.onChange, delegate
		{
			if (menuDiseaseItem.mainTgl.value)
			{
				UpdateState(EState.DISEASE);
			}
		});
		EventDelegate.Add(menuGene1Item.mainTgl.onChange, delegate
		{
			if (menuGene1Item.mainTgl.value)
			{
				UpdateState(EState.GENE_1);
			}
		});
		EventDelegate.Add(menuGene2Item.mainTgl.onChange, delegate
		{
			if (menuGene2Item.mainTgl.value)
			{
				UpdateState(EState.GENE_2);
			}
		});
		EventDelegate.Add(menuGene3Item.mainTgl.onChange, delegate
		{
			if (menuGene3Item.mainTgl.value)
			{
				UpdateState(EState.GENE_3);
			}
		});
		diseaseDetailsUI.Init();
		geneDetailsUI.Init();
	}

	private void OnEnable()
	{
		LobbyPlagueEditorDiseaseDetailsUI lobbyPlagueEditorDiseaseDetailsUI = diseaseDetailsUI;
		lobbyPlagueEditorDiseaseDetailsUI.onDiseaseConfirmed = (Action<Disease.EDiseaseType>)Delegate.Combine(lobbyPlagueEditorDiseaseDetailsUI.onDiseaseConfirmed, new Action<Disease.EDiseaseType>(OnDiseaseConfirmed));
		LobbyPlagueEditorGeneDetailsUI lobbyPlagueEditorGeneDetailsUI = geneDetailsUI;
		lobbyPlagueEditorGeneDetailsUI.onGeneConfirmed = (Action<int, Gene>)Delegate.Combine(lobbyPlagueEditorGeneDetailsUI.onGeneConfirmed, new Action<int, Gene>(OnGeneConfirmed));
	}

	private void OnDisable()
	{
		LobbyPlagueEditorDiseaseDetailsUI lobbyPlagueEditorDiseaseDetailsUI = diseaseDetailsUI;
		lobbyPlagueEditorDiseaseDetailsUI.onDiseaseConfirmed = (Action<Disease.EDiseaseType>)Delegate.Remove(lobbyPlagueEditorDiseaseDetailsUI.onDiseaseConfirmed, new Action<Disease.EDiseaseType>(OnDiseaseConfirmed));
		LobbyPlagueEditorGeneDetailsUI lobbyPlagueEditorGeneDetailsUI = geneDetailsUI;
		lobbyPlagueEditorGeneDetailsUI.onGeneConfirmed = (Action<int, Gene>)Delegate.Remove(lobbyPlagueEditorGeneDetailsUI.onGeneConfirmed, new Action<int, Gene>(OnGeneConfirmed));
	}

	public void SetToDefaults()
	{
		base.gameObject.SetActive(value: false);
		menuDiseaseItem.mainTgl.value = true;
		menuGene1Item.mainTgl.value = false;
		menuGene2Item.mainTgl.value = false;
		menuGene3Item.mainTgl.value = false;
	}

	public void Show()
	{
		base.gameObject.SetActive(value: true);
		string key = "MP_Seen_Plague4";
		if (PlayerPrefs.GetInt(key, 0) == 0)
		{
			anim.SetTrigger("MP_Plague_Editor_Tutorial");
			PlayerPrefs.SetInt(key, 1);
		}
		else if (state == EState.NONE)
		{
			UpdateState(EState.DISEASE);
		}
		else
		{
			UpdateState(state);
		}
		isActive = true;
	}

	public void Hide()
	{
		isActive = false;
		base.gameObject.SetActive(value: false);
	}

	private void OnDiseaseConfirmed(Disease.EDiseaseType diseaseType)
	{
		insertedDiseaseType = diseaseType;
		RefreshMenuItems();
		DrawItems();
	}

	private void OnGeneConfirmed(int slotId, Gene gene)
	{
		if (insertedGenes[slotId] == gene)
		{
			insertedGenes[slotId] = availableGenes[0];
		}
		else
		{
			insertedGenes[slotId] = gene;
		}
		RefreshMenuItems();
		DrawItems();
	}

	private void RefreshMenuItems()
	{
		menuDiseaseItem.UpdateContent(insertedDiseaseType);
		menuGene1Item.UpdateContent(insertedGenes[0]);
		menuGene2Item.UpdateContent(insertedGenes[1]);
		menuGene3Item.UpdateContent(insertedGenes[2]);
	}

	public void UpdateState(EState state)
	{
		this.state = state;
		RefreshMenuItems();
		anim.SetTrigger("MP_Plague_Editor_Default");
		diseaseDetailsUI.gameObject.SetActive(state == EState.DISEASE);
		geneDetailsUI.gameObject.SetActive(state == EState.GENE_1 || state == EState.GENE_2 || state == EState.GENE_3);
		DrawItems();
	}

	private void DrawItems()
	{
		UnityEngine.Debug.LogWarning("DrawItems---gridItemList.Count:" + gridItemList.Count);
		RemoveItems();
		if (state == EState.DISEASE)
		{
			int num = 0;
			LobbyPlagueEditorDiseaseItem lobbyPlagueEditorDiseaseItem = null;
			for (int i = 0; i < availableDiseaseTypes.Count; i++)
			{
				Disease.EDiseaseType eDiseaseType = availableDiseaseTypes[i];
				LobbyPlagueEditorDiseaseItem item2 = diseasePrefabPool[i];
				item2.gameObject.SetActive(value: true);
				item2.Init(eDiseaseType);
				bool flag = isCheatUnlockAll || ((gameType != IGame.GameType.CoopMP) ? CNetworkManager.network.LocalPlayerInfo.GetMP_VS_DiseaseUnlocked(eDiseaseType) : CNetworkManager.network.LocalPlayerInfo.GetMP_Coop_DiseaseUnlocked(eDiseaseType));
				bool flag2 = insertedDiseaseType == eDiseaseType;
				if (flag)
				{
					num++;
				}
				item2.UpdateState((!flag) ? LobbyPlagueEditorDiseaseItem.EState.DISABLED : (flag2 ? LobbyPlagueEditorDiseaseItem.EState.INSERTED : LobbyPlagueEditorDiseaseItem.EState.AVAILABLE));
				item2.UpdateSelectedState(flag2);
				if (flag2)
				{
					lobbyPlagueEditorDiseaseItem = item2;
				}
				item2.transform.parent = itemGrid.transform;
				item2.transform.SetAsLastSibling();
				item2.transform.localScale = Vector3.one;
				item2.cursorAnchor.panel = itemDragPanel.GetComponent<UIPanel>();
				EventDelegate.Set(item2.coreBtn.onClick, delegate
				{
					SelectDiseaseItem(item2.diseaseType, item2.state);
				});
				gridItemList.Add(item2);
			}
			for (int j = 0; j < gridItemList.Count; j++)
			{
				gridItemList[j].UpdateSelectedState(lobbyPlagueEditorDiseaseItem == gridItemList[j]);
			}
			titleLabel.text = CLocalisationManager.GetText("MP_Select_Disease");
			unlockedLabel.text = CLocalisationManager.GetText("MP_Disease_Progress").Replace("%amount", num.ToString()).Replace("%total", availableDiseaseTypes.Count.ToString());
			float num2 = (float)num / (float)availableDiseaseTypes.Count;
			unlockedPerLabel.text = Mathf.RoundToInt(num2 * 100f) + "%";
			unlockedProgressBar.gameObject.SetActive(num > 0);
			unlockedProgressBar.width = Mathf.RoundToInt(256f * num2);
			diseaseDetailsUI.UpdateContent(insertedDiseaseType, LobbyPlagueEditorDiseaseItem.EState.INSERTED);
		}
		else if (state == EState.GENE_1 || state == EState.GENE_2 || state == EState.GENE_3)
		{
			int num3 = 0;
			if (state == EState.GENE_1)
			{
				num3 = 0;
			}
			if (state == EState.GENE_2)
			{
				num3 = 1;
			}
			if (state == EState.GENE_3)
			{
				num3 = 2;
			}
			int num4 = 0;
			LobbyPlagueEditorGeneItem lobbyPlagueEditorGeneItem = null;
			for (int k = 0; k < availableGenes.Count; k++)
			{
				Gene gene = availableGenes[k];
				LobbyPlagueEditorGeneItem item = genePrefabPool[k];
				item.gameObject.SetActive(value: true);
				item.Init(num3, gene);
				bool flag3 = isCheatUnlockAll || ((gameType != IGame.GameType.CoopMP) ? CNetworkManager.network.LocalPlayerInfo.GetGeneUnlocked(availableGenes[k]) : CNetworkManager.network.LocalPlayerInfo.GetMP_Coop_GeneUnlocked(availableGenes[k])) || gene.id == "_empty" || gene.id == "_indev";
				bool flag4 = insertedGenes[num3] == gene;
				item.UpdateState((!flag3) ? LobbyPlagueEditorGeneItem.EState.DISABLED : (flag4 ? LobbyPlagueEditorGeneItem.EState.INSERTED : (IsGeneUsed(availableGenes[k]) ? LobbyPlagueEditorGeneItem.EState.USED : LobbyPlagueEditorGeneItem.EState.AVAILABLE)));
				item.UpdateSelectedState(flag4);
				if (flag4)
				{
					lobbyPlagueEditorGeneItem = item;
				}
				if (flag3 && gene.id != "_empty")
				{
					num4++;
				}
				item.transform.parent = itemGrid.transform;
				item.transform.SetAsLastSibling();
				item.transform.localScale = Vector3.one;
				EventDelegate.Set(item.coreBtn.onClick, delegate
				{
					SelectGeneItem(item.slotId, item.gene, item.state);
				});
				gridItemList.Add(item);
			}
			int num5 = availableGenes.Count - 1;
			titleLabel.text = CLocalisationManager.GetText("MP_Select_A_Gene");
			unlockedLabel.text = CLocalisationManager.GetText("MP_Gene_Progress").Replace("%amount", num4.ToString()).Replace("%total", num5.ToString());
			float num6 = (float)num4 / (float)num5;
			unlockedPerLabel.text = Mathf.RoundToInt(num6 * 100f) + "%";
			unlockedProgressBar.gameObject.SetActive(num4 > 0);
			unlockedProgressBar.width = Mathf.RoundToInt(256f * num6);
			geneDetailsUI.UpdateContent(num3, insertedGenes[num3], LobbyPlagueEditorGeneItem.EState.INSERTED);
		}
		itemGrid.ForceRefresh(delegate
		{
			itemDragPanel.ResetPosition();
		});
	}

	private void RemoveItems()
	{
		while (gridItemList.Count > 0)
		{
			gridItemList[0].UpdateSelectedState(isSelected: false);
			gridItemList[0].gameObject.SetActive(value: false);
			gridItemList[0].transform.parent = poolHolder;
			gridItemList.RemoveAt(0);
		}
		itemGrid.ForceRefresh(delegate
		{
			itemDragPanel.ResetPosition();
		});
	}

	private void SelectDiseaseItem(Disease.EDiseaseType diseaseType, LobbyPlagueEditorDiseaseItem.EState state)
	{
		if (Time.time - lastItemSelectionMark < 0.5f && lastDiseaseTypeItemSelection == diseaseType)
		{
			diseaseDetailsUI.ForceConfirm();
		}
		else
		{
			diseaseDetailsUI.UpdateContent(diseaseType, state);
		}
		lastDiseaseTypeItemSelection = diseaseType;
		lastItemSelectionMark = Time.time;
	}

	private void SelectGeneItem(int slotId, Gene gene, LobbyPlagueEditorGeneItem.EState state)
	{
		if (Time.time - lastItemSelectionMark < 0.5f && lastGeneItemSelection == gene && lastGeneSlotIdItemSelection == slotId)
		{
			geneDetailsUI.ForceConfirm();
		}
		else
		{
			geneDetailsUI.UpdateContent(slotId, gene, state);
		}
		lastGeneItemSelection = gene;
		lastGeneSlotIdItemSelection = slotId;
		lastItemSelectionMark = Time.time;
	}

	public bool IsGeneUsed(Gene gene)
	{
		if (gene.id == "_empty")
		{
			return false;
		}
		for (int i = 0; i < insertedGenes.Length; i++)
		{
			if (insertedGenes[i] == gene)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsGeneInserted(Gene gene, int slotId)
	{
		return insertedGenes[slotId] == gene;
	}

	public Gene[] GetConvertedGenes()
	{
		List<Gene> list = new List<Gene>();
		for (int i = 0; i < insertedGenes.Length; i++)
		{
			if (insertedGenes[i].id != "_empty")
			{
				list.Add(insertedGenes[i]);
			}
		}
		return list.ToArray();
	}

	private void Update()
	{
	}
}
