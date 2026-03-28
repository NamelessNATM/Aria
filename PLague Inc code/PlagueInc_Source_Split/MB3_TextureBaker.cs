// Extracted from Monolith
public class MB3_TextureBaker : MB3_MeshBakerRoot
{
	public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;

	[SerializeField]
	protected MB2_TextureBakeResults _textureBakeResults;

	[SerializeField]
	protected int _atlasPadding = 1;

	[SerializeField]
	protected bool _resizePowerOfTwoTextures;

	[SerializeField]
	protected bool _fixOutOfBoundsUVs;

	[SerializeField]
	protected int _maxTilingBakeSize = 1024;

	[SerializeField]
	protected MB2_PackingAlgorithmEnum _packingAlgorithm = MB2_PackingAlgorithmEnum.MeshBakerTexturePacker;

	[SerializeField]
	protected List<string> _customShaderPropNames = new List<string>();

	[SerializeField]
	protected bool _doMultiMaterial;

	[SerializeField]
	protected Material _resultMaterial;

	public MB_MultiMaterial[] resultMaterials = new MB_MultiMaterial[0];

	public List<GameObject> objsToMesh;

	public override MB2_TextureBakeResults textureBakeResults
	{
		get
		{
			return _textureBakeResults;
		}
		set
		{
			_textureBakeResults = value;
		}
	}

	public virtual int atlasPadding
	{
		get
		{
			return _atlasPadding;
		}
		set
		{
			_atlasPadding = value;
		}
	}

	public virtual bool resizePowerOfTwoTextures
	{
		get
		{
			return _resizePowerOfTwoTextures;
		}
		set
		{
			_resizePowerOfTwoTextures = value;
		}
	}

	public virtual bool fixOutOfBoundsUVs
	{
		get
		{
			return _fixOutOfBoundsUVs;
		}
		set
		{
			_fixOutOfBoundsUVs = value;
		}
	}

	public virtual int maxTilingBakeSize
	{
		get
		{
			return _maxTilingBakeSize;
		}
		set
		{
			_maxTilingBakeSize = value;
		}
	}

	public virtual MB2_PackingAlgorithmEnum packingAlgorithm
	{
		get
		{
			return _packingAlgorithm;
		}
		set
		{
			_packingAlgorithm = value;
		}
	}

	public virtual List<string> customShaderPropNames
	{
		get
		{
			return _customShaderPropNames;
		}
		set
		{
			_customShaderPropNames = value;
		}
	}

	public virtual bool doMultiMaterial
	{
		get
		{
			return _doMultiMaterial;
		}
		set
		{
			_doMultiMaterial = value;
		}
	}

	public virtual Material resultMaterial
	{
		get
		{
			return _resultMaterial;
		}
		set
		{
			_resultMaterial = value;
		}
	}

	public override List<GameObject> GetObjectsToCombine()
	{
		if (objsToMesh == null)
		{
			objsToMesh = new List<GameObject>();
		}
		return objsToMesh;
	}

	public MB_AtlasesAndRects[] CreateAtlases()
	{
		return CreateAtlases(null);
	}

	public MB_AtlasesAndRects[] CreateAtlases(ProgressUpdateDelegate progressInfo, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null)
	{
		MB_AtlasesAndRects[] array = null;
		try
		{
			array = _CreateAtlases(progressInfo, saveAtlasesAsAssets, editorMethods);
		}
		catch (Exception message)
		{
			UnityEngine.Debug.LogError(message);
		}
		finally
		{
			if (saveAtlasesAsAssets && array != null)
			{
				foreach (MB_AtlasesAndRects mB_AtlasesAndRects in array)
				{
					if (mB_AtlasesAndRects == null || mB_AtlasesAndRects.atlases == null)
					{
						continue;
					}
					for (int j = 0; j < mB_AtlasesAndRects.atlases.Length; j++)
					{
						if (mB_AtlasesAndRects.atlases[j] != null)
						{
							if (editorMethods != null)
							{
								editorMethods.Destroy(mB_AtlasesAndRects.atlases[j]);
							}
							else
							{
								MB_Utility.Destroy(mB_AtlasesAndRects.atlases[j]);
							}
						}
					}
				}
			}
		}
		return array;
	}

	private MB_AtlasesAndRects[] _CreateAtlases(ProgressUpdateDelegate progressInfo, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null)
	{
		if (saveAtlasesAsAssets && editorMethods == null)
		{
			UnityEngine.Debug.LogError("Error in CreateAtlases If saveAtlasesAsAssets = true then editorMethods cannot be null.");
			return null;
		}
		if (saveAtlasesAsAssets && !Application.isEditor)
		{
			UnityEngine.Debug.LogError("Error in CreateAtlases If saveAtlasesAsAssets = true it must be called from the Unity Editor.");
			return null;
		}
		if (!MB3_MeshBakerRoot.DoCombinedValidate(this, MB_ObjsToCombineTypes.dontCare, editorMethods))
		{
			return null;
		}
		if (_doMultiMaterial && !_ValidateResultMaterials())
		{
			return null;
		}
		if (!_doMultiMaterial)
		{
			if (_resultMaterial == null)
			{
				UnityEngine.Debug.LogError("Combined Material is null please create and assign a result material.");
				return null;
			}
			Shader shader = _resultMaterial.shader;
			for (int i = 0; i < objsToMesh.Count; i++)
			{
				Material[] gOMaterials = MB_Utility.GetGOMaterials(objsToMesh[i]);
				foreach (Material material in gOMaterials)
				{
					if (material != null && material.shader != shader)
					{
						UnityEngine.Debug.LogWarning(string.Concat("Game object ", objsToMesh[i], " does not use shader ", shader, " it may not have the required textures. If not 2x2 clear textures will be generated."));
					}
				}
			}
		}
		for (int k = 0; k < objsToMesh.Count; k++)
		{
			Material[] gOMaterials2 = MB_Utility.GetGOMaterials(objsToMesh[k]);
			foreach (Material material2 in gOMaterials2)
			{
				if (material2 == null)
				{
					UnityEngine.Debug.LogError(string.Concat("Game object ", objsToMesh[k], " has a null material. Can't build atlases"));
					return null;
				}
			}
		}
		MB3_TextureCombiner mB3_TextureCombiner = new MB3_TextureCombiner();
		mB3_TextureCombiner.LOG_LEVEL = LOG_LEVEL;
		mB3_TextureCombiner.atlasPadding = _atlasPadding;
		mB3_TextureCombiner.customShaderPropNames = _customShaderPropNames;
		mB3_TextureCombiner.fixOutOfBoundsUVs = _fixOutOfBoundsUVs;
		mB3_TextureCombiner.maxTilingBakeSize = _maxTilingBakeSize;
		mB3_TextureCombiner.packingAlgorithm = _packingAlgorithm;
		mB3_TextureCombiner.resizePowerOfTwoTextures = _resizePowerOfTwoTextures;
		mB3_TextureCombiner.saveAtlasesAsAssets = saveAtlasesAsAssets;
		if (!Application.isPlaying)
		{
			Material[] array;
			if (!_doMultiMaterial)
			{
				array = new Material[1] { _resultMaterial };
			}
			else
			{
				array = new Material[resultMaterials.Length];
				for (int m = 0; m < array.Length; m++)
				{
					array[m] = resultMaterials[m].combinedMaterial;
				}
			}
			mB3_TextureCombiner.SuggestTreatment(objsToMesh, array, mB3_TextureCombiner.customShaderPropNames);
		}
		int num = 1;
		if (_doMultiMaterial)
		{
			num = resultMaterials.Length;
		}
		MB_AtlasesAndRects[] array2 = new MB_AtlasesAndRects[num];
		for (int n = 0; n < array2.Length; n++)
		{
			array2[n] = new MB_AtlasesAndRects();
		}
		for (int num2 = 0; num2 < array2.Length; num2++)
		{
			Material material3 = null;
			List<Material> allowedMaterialsFilter = null;
			if (_doMultiMaterial)
			{
				allowedMaterialsFilter = resultMaterials[num2].sourceMaterials;
				material3 = resultMaterials[num2].combinedMaterial;
			}
			else
			{
				material3 = _resultMaterial;
			}
			UnityEngine.Debug.Log("Creating atlases for result material " + material3);
			if (!mB3_TextureCombiner.CombineTexturesIntoAtlases(progressInfo, array2[num2], material3, objsToMesh, allowedMaterialsFilter, editorMethods))
			{
				return null;
			}
		}
		textureBakeResults.combinedMaterialInfo = array2;
		textureBakeResults.doMultiMaterial = _doMultiMaterial;
		textureBakeResults.resultMaterial = _resultMaterial;
		textureBakeResults.resultMaterials = resultMaterials;
		textureBakeResults.fixOutOfBoundsUVs = mB3_TextureCombiner.fixOutOfBoundsUVs;
		unpackMat2RectMap(textureBakeResults);
		MB3_MeshBakerCommon component = GetComponent<MB3_MeshBakerCommon>();
		if (component != null)
		{
			component.textureBakeResults = textureBakeResults;
		}
		if (LOG_LEVEL >= MB2_LogLevel.info)
		{
			UnityEngine.Debug.Log("Created Atlases");
		}
		return array2;
	}

	private void unpackMat2RectMap(MB2_TextureBakeResults resultAtlasesAndRects)
	{
		List<Material> list = new List<Material>();
		List<Rect> list2 = new List<Rect>();
		for (int i = 0; i < resultAtlasesAndRects.combinedMaterialInfo.Length; i++)
		{
			MB_AtlasesAndRects mB_AtlasesAndRects = resultAtlasesAndRects.combinedMaterialInfo[i];
			Dictionary<Material, Rect> mat2rect_map = mB_AtlasesAndRects.mat2rect_map;
			foreach (Material key in mat2rect_map.Keys)
			{
				list.Add(key);
				list2.Add(mat2rect_map[key]);
			}
		}
		resultAtlasesAndRects.materials = list.ToArray();
		resultAtlasesAndRects.prefabUVRects = list2.ToArray();
	}

	public static void ConfigureNewMaterialToMatchOld(Material newMat, Material original)
	{
		if (original == null)
		{
			UnityEngine.Debug.LogWarning(string.Concat("Original material is null, could not copy properties to ", newMat, ". Setting shader to ", newMat.shader));
			return;
		}
		newMat.shader = original.shader;
		newMat.CopyPropertiesFromMaterial(original);
		string[] shaderTexPropertyNames = MB3_TextureCombiner.shaderTexPropertyNames;
		for (int i = 0; i < shaderTexPropertyNames.Length; i++)
		{
			Vector2 one = Vector2.one;
			Vector2 zero = Vector2.zero;
			if (newMat.HasProperty(shaderTexPropertyNames[i]))
			{
				newMat.SetTextureOffset(shaderTexPropertyNames[i], zero);
				newMat.SetTextureScale(shaderTexPropertyNames[i], one);
			}
		}
	}

	private string PrintSet(HashSet<Material> s)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Material item in s)
		{
			stringBuilder.Append(string.Concat(item, ","));
		}
		return stringBuilder.ToString();
	}

	private bool _ValidateResultMaterials()
	{
		HashSet<Material> hashSet = new HashSet<Material>();
		for (int i = 0; i < objsToMesh.Count; i++)
		{
			if (!(objsToMesh[i] != null))
			{
				continue;
			}
			Material[] gOMaterials = MB_Utility.GetGOMaterials(objsToMesh[i]);
			for (int j = 0; j < gOMaterials.Length; j++)
			{
				if (gOMaterials[j] != null)
				{
					hashSet.Add(gOMaterials[j]);
				}
			}
		}
		HashSet<Material> hashSet2 = new HashSet<Material>();
		for (int k = 0; k < resultMaterials.Length; k++)
		{
			MB_MultiMaterial mB_MultiMaterial = resultMaterials[k];
			if (mB_MultiMaterial.combinedMaterial == null)
			{
				UnityEngine.Debug.LogError("Combined Material is null please create and assign a result material.");
				return false;
			}
			Shader shader = mB_MultiMaterial.combinedMaterial.shader;
			for (int l = 0; l < mB_MultiMaterial.sourceMaterials.Count; l++)
			{
				if (mB_MultiMaterial.sourceMaterials[l] == null)
				{
					UnityEngine.Debug.LogError("There are null entries in the list of Source Materials");
					return false;
				}
				if (shader != mB_MultiMaterial.sourceMaterials[l].shader)
				{
					UnityEngine.Debug.LogWarning(string.Concat("Source material ", mB_MultiMaterial.sourceMaterials[l], " does not use shader ", shader, " it may not have the required textures. If not empty textures will be generated."));
				}
				if (hashSet2.Contains(mB_MultiMaterial.sourceMaterials[l]))
				{
					UnityEngine.Debug.LogError(string.Concat("A Material ", mB_MultiMaterial.sourceMaterials[l], " appears more than once in the list of source materials in the source material to combined mapping. Each source material must be unique."));
					return false;
				}
				hashSet2.Add(mB_MultiMaterial.sourceMaterials[l]);
			}
		}
		if (hashSet.IsProperSubsetOf(hashSet2))
		{
			hashSet2.ExceptWith(hashSet);
			UnityEngine.Debug.LogWarning("There are materials in the mapping that are not used on your source objects: " + PrintSet(hashSet2));
		}
		if (hashSet2.IsProperSubsetOf(hashSet))
		{
			hashSet.ExceptWith(hashSet2);
			UnityEngine.Debug.LogError("There are materials on the objects to combine that are not in the mapping: " + PrintSet(hashSet));
			return false;
		}
		return true;
	}
}
namespace DigitalOpus.MB.Core
{
	[Serializable]
