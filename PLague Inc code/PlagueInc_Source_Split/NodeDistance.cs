// Extracted from Monolith
	public class NodeDistance
	{
		public int node;

		public float distance;

		public NodeDistance(int node, float distance)
		{
			this.node = node;
			this.distance = distance;
		}
	}

	public int status;

	private int maxNodes;

	private List<NodeDistance>[] graph;

	private int targetNode = -1;

	private float[] computeDistances;

	private int[] computePrev;

	public PathFindingDijkstra(int nodes)
	{
		maxNodes = nodes;
	}

	public void Clear()
	{
		if (graph == null)
		{
			graph = new List<NodeDistance>[maxNodes];
			return;
		}
		for (int i = 0; i < graph.Length; i++)
		{
			if (graph[i] != null)
			{
				for (int j = 0; j < graph[i].Count; j++)
				{
					graph[i][j].distance = -1f;
				}
			}
		}
	}

	public void ConnectNodes(int node1, int node2, float distance)
	{
		if (node1 >= maxNodes || node1 < 0)
		{
			UnityEngine.Debug.LogError("Node1: " + node1 + " out of range [0," + maxNodes + "]");
			return;
		}
		if (node2 >= maxNodes || node2 < 0)
		{
			UnityEngine.Debug.LogError("Node2: " + node2 + " out of range [0," + maxNodes + "]");
			return;
		}
		if (graph[node1] == null)
		{
			graph[node1] = new List<NodeDistance>();
		}
		if (graph[node2] == null)
		{
			graph[node2] = new List<NodeDistance>();
		}
		for (int i = 0; i < graph[node1].Count; i++)
		{
			if (graph[node1][i].node == node2)
			{
				if (graph[node1][i].distance < 0f || distance < graph[node1][i].distance)
				{
					graph[node1][i].distance = distance;
					graph[node2].Find((NodeDistance a) => a.node == node1).distance = distance;
					return;
				}
				break;
			}
		}
		graph[node1].Add(new NodeDistance(node2, distance));
		graph[node2].Add(new NodeDistance(node1, distance));
	}

	public void ComputeFromAllToTarget(int nodeNumber, float limit)
	{
		targetNode = nodeNumber;
		if (computeDistances == null)
		{
			computeDistances = new float[maxNodes];
		}
		if (computePrev == null)
		{
			computePrev = new int[maxNodes];
		}
		for (int i = 0; i < maxNodes; i++)
		{
			computeDistances[i] = -1f;
			computePrev[i] = -1;
		}
		Queue<NodeDistance> queue = new Queue<NodeDistance>();
		computeDistances[targetNode] = 0f;
		queue.Enqueue(new NodeDistance(targetNode, computeDistances[targetNode]));
		while (queue.Count > 0)
		{
			NodeDistance nodeDistance = queue.Dequeue();
			if (graph[nodeDistance.node] == null)
			{
				Country country = World.instance.countries[nodeDistance.node];
				string text = "NULL";
				if (country != null)
				{
					text = country.id;
				}
				UnityEngine.Debug.LogError("Graph is null at node: " + nodeDistance.node + "  = " + text + " are we initialised?");
				continue;
			}
			for (int j = 0; j < graph[nodeDistance.node].Count; j++)
			{
				NodeDistance nodeDistance2 = graph[nodeDistance.node][j];
				if (!(nodeDistance2.distance < 0f))
				{
					float num = computeDistances[nodeDistance.node] + nodeDistance2.distance;
					if ((computeDistances[nodeDistance2.node] < 0f || num < computeDistances[nodeDistance2.node]) && (num <= limit || limit <= 0f))
					{
						computeDistances[nodeDistance2.node] = num;
						computePrev[nodeDistance2.node] = nodeDistance.node;
						queue.Enqueue(new NodeDistance(nodeDistance2.node, num));
					}
				}
			}
		}
	}

	public List<NodeDistance> GetShortestPathFrom(int from)
	{
		List<NodeDistance> list = new List<NodeDistance>();
		list.Add(new NodeDistance(from, computeDistances[from]));
		int num = from;
		int num2 = 0;
		while (num != targetNode)
		{
			num = computePrev[num];
			if (num == -1)
			{
				return null;
			}
			if (num2++ > 100)
			{
				UnityEngine.Debug.LogError("Somehow took 100 paces on path");
				return null;
			}
			list.Add(new NodeDistance(num, computeDistances[num]));
		}
		return list;
	}
}
