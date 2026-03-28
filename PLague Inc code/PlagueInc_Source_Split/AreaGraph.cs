// Extracted from Monolith
public class AreaGraph : Graph
{
	[Tooltip("The prefab material to draw each area of the graph with, should respect .color changes.")]
	public Material baseMaterial;

	[Tooltip("The prefab material to draw each area of the graph with, should respect .color changes.")]
	public Material material;

	[Tooltip("The number of datapoints to use for the graph.")]
	public int datapoints = 64;

	public override bool Refresh()
	{
		return RegenerateMesh();
	}

	[Obsolete("Hiding datasets for AreaGraphs is not implemented.")]
	public override void SetDatasetHidden(string name, bool hide)
	{
		throw new NotImplementedException("Hiding datasets for AreaGraphs is not implemented.");
	}

	private bool RegenerateMesh()
	{
		Renderer component = GetComponent<MeshRenderer>();
		MeshFilter component2 = GetComponent<MeshFilter>();
		foreach (Dataseries dataset in datasets)
		{
			if (dataset.YData.Length < 2)
			{
				component.enabled = false;
				UnityEngine.Debug.LogError(base.name + " renderer disabled due to dataset ydata being less than 2 long");
				return false;
			}
			dataset.Smooth(datapoints);
		}
		component.enabled = true;
		int count = datasets.Count;
		int num = datasets[0].YData.Length;
		component2.mesh = component2.mesh ?? new Mesh();
		component2.mesh.name = "AreaGraph generated mesh";
		component2.mesh.Clear();
		component2.mesh.subMeshCount = count;
		Sides(out var vertices, out var texcoords);
		Vector3[] array = new Vector3[(count + 1) * num];
		Vector2[] array2 = new Vector2[(count + 1) * num];
		int num2 = 0;
		for (int i = 0; i < count + 1; i++)
		{
			for (int j = 0; j < num; j++)
			{
				ref Vector3 reference = ref array[num2 + j];
				reference = Vector3.Scale(vertices[i][j], base.Scale);
				ref Vector2 reference2 = ref array2[num2 + j];
				reference2 = texcoords[i][j];
			}
			num2 += num;
		}
		component2.mesh.vertices = array;
		component2.mesh.uv = array2;
		for (int k = 0; k < count; k++)
		{
			int[] array3 = new int[(num - 1) * 2 * 3];
			for (int l = 0; l < num - 1; l++)
			{
				int num3 = l + k * num;
				int num4 = l + (k + 1) * num;
				array3[l * 2 * 3 + 2] = num3;
				array3[l * 2 * 3 + 1] = num3 + 1;
				array3[l * 2 * 3] = num4;
				array3[l * 2 * 3 + 3 + 2] = num3 + 1;
				array3[l * 2 * 3 + 3 + 1] = num4 + 1;
				array3[l * 2 * 3 + 3] = num4;
			}
			component2.mesh.SetIndices(array3, MeshTopology.Triangles, k);
		}
		component2.mesh.RecalculateNormals();
		component2.mesh.RecalculateBounds();
		component2.mesh.Optimize();
		Material[] array4 = new Material[datasets.Count];
		for (int m = 0; m < array4.Length; m++)
		{
			if (m == array4.Length - 1 && baseMaterial != null)
			{
				array4[m] = new Material(baseMaterial);
			}
			else
			{
				array4[m] = new Material(material);
			}
			array4[m].color = datasets[m].Colour;
		}
		component.materials = array4;
		return true;
	}

	private void Sides(out List<Vector3[]> vertices, out List<Vector2[]> texcoords)
	{
		int count = datasets.Count;
		int num = datasets[0].YData.Length;
		float num2 = 1f;
		if (num > 1)
		{
			num2 /= (float)(num - 1);
		}
		Heights(out var heights, out var _);
		vertices = new List<Vector3[]>();
		texcoords = new List<Vector2[]>();
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector2[] array3 = new Vector2[num];
		Vector2[] array4 = new Vector2[num];
		for (int i = 0; i < num; i++)
		{
			array[i].x = (array3[i].x = (float)i * num2);
			array[i].y = (array3[i].y = 0f);
			array2[i].x = (array4[i].x = (float)i * num2);
			array2[i].y = (array4[i].y = 1f);
		}
		vertices.Add(array);
		texcoords.Add(array3);
		for (int j = 0; j < count - 1; j++)
		{
			Vector3[] array5 = new Vector3[num];
			Vector2[] array6 = new Vector2[num];
			for (int k = 0; k < num; k++)
			{
				array5[k].x = (array6[k].x = (float)k * num2);
				array5[k].y = (array6[k].y = heights[j, k]);
			}
			vertices.Add(array5);
			texcoords.Add(array6);
		}
		vertices.Add(array2);
		texcoords.Add(array4);
	}

	private void Heights(out float[,] heights, out float[] totals)
	{
		int count = datasets.Count;
		int num = datasets[0].YData.Length;
		totals = new float[num];
		foreach (Dataseries dataset in datasets)
		{
			if (!hidden.Contains(dataset))
			{
				for (int i = 0; i < num; i++)
				{
					totals[i] += dataset.YData[i];
				}
			}
		}
		heights = new float[count, num];
		for (int j = 0; j < num; j++)
		{
			float num2 = 0f;
			for (int k = 0; k < count; k++)
			{
				if (!hidden.Contains(datasets[k]))
				{
					num2 += datasets[k].YData[j] / totals[j];
					heights[k, j] = num2;
				}
			}
		}
	}
}
