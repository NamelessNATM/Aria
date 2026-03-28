// Extracted from Monolith
	public enum FriendMode
	{
		Private,
		Friends,
		Public,
		Invalid
	}

	public delegate void ChatMessageReceived(string message, IPlayerInfo sender);

	protected IPlayerInfo localPlayerInfo;

	protected List<IPlayerInfo> connectedPlayerInfos;

	protected INetworkView networkView;

	protected bool initialised;

	private Thread reachabilityThread;

	private byte maxNetworkViewID;

	private IDictionary<int, INetworkView> viewCache;

	public virtual bool IsInternetAvailable => false;

	public virtual bool IsServer { get; set; }

	public virtual bool IsOfflineGame { get; set; }

	public virtual CNetworkManager.ENetworkState NetworkState { get; set; }

	public bool Initialized
	{
		get
		{
			return initialised;
		}
		set
		{
			initialised = value;
		}
	}

	public List<IPlayerInfo> PlayerInfos => connectedPlayerInfos;

	public int NumberOfConnectedPlayers
	{
		get
		{
			if (connectedPlayerInfos != null)
			{
				return connectedPlayerInfos.Count;
			}
			return 0;
		}
	}

	public virtual IPlayerInfo LocalPlayerInfo
	{
		get
		{
			return localPlayerInfo;
		}
		set
		{
			localPlayerInfo = value;
		}
	}

	public virtual IPlayerInfo OpponentPlayerInfo
	{
		get
		{
			List<IPlayerInfo> list = connectedPlayerInfos.FindAll((IPlayerInfo playerInfo) => playerInfo.PlayerID != localPlayerInfo.PlayerID);
			if (list.Count > 0)
			{
				return list[0];
			}
			return null;
		}
		set
		{
			localPlayerInfo = value;
		}
	}

	public event ChatMessageReceived chatMessageReceived;

	public void Initialize()
	{
		if (Initialized)
		{
			UnityEngine.Debug.LogWarning("Trying to initialize " + GetType().Name + " when already initialized");
			return;
		}
		Initialized = true;
		connectedPlayerInfos = new List<IPlayerInfo>();
		viewCache = new Dictionary<int, INetworkView>();
		this.networkView = GetComponent<INetworkView>();
		INetworkView[] array = UnityEngine.Object.FindObjectsOfType(typeof(INetworkView)) as INetworkView[];
		INetworkView[] array2 = array;
		foreach (INetworkView networkView in array2)
		{
			UnityEngine.Debug.Log("Registering network view:" + networkView);
			RegisterNetworkView(networkView);
		}
		OnInitialize();
	}

	public abstract void OnInitialize();

	public void Terminate()
	{
		OnTerminate();
		if (connectedPlayerInfos != null)
		{
			connectedPlayerInfos.Clear();
		}
		if (viewCache != null)
		{
			viewCache.Clear();
		}
		networkView = null;
		initialised = false;
	}

	public void TerminateAndReinitialise()
	{
		Terminate();
		Initialize();
	}

	public abstract void SetIsOfflineGame(bool offline);

	public abstract void OnTerminate();

	public abstract void SaveLocalPlayerData();

	public abstract void SendRPC(RPCData rpcData, IPlayerInfo targetPlayerInfo = null, bool flush = false);

	public abstract IPlayerInfo GetPlayerInfo(string playerID);

	protected virtual void Update()
	{
	}

	public virtual void ConnectGameSession()
	{
	}

	public void RPC(NetworkChannel channel, INetworkView view, string method, object[] parameters, RPCTarget target, IPlayerInfo targetPlayer = null, bool flush = false)
	{
		RPCData rPCData = RPCData.Create();
		rPCData.viewID = view.viewID;
		rPCData.method = method;
		rPCData.target = target;
		rPCData.parameters = parameters;
		rPCData.channel = channel;
		SendRPC(rPCData, targetPlayer, flush);
	}

	public void RegisterNetworkView(INetworkView view)
	{
		if (view.viewID == 0)
		{
			view.viewID = (byte)(maxNetworkViewID + 1);
			UnityEngine.Debug.Log("Registering new network view: " + view.viewID);
		}
		if (view.viewID > maxNetworkViewID)
		{
			maxNetworkViewID = view.viewID;
		}
		if ((bool)FindNetworkView(view.viewID))
		{
			UnityEngine.Debug.LogError("View ID already present : " + view.viewID);
		}
		viewCache[view.viewID] = view;
	}

	public void UnregisterNetworkView(INetworkView view)
	{
		if (view.viewID != 0)
		{
			viewCache.Remove(view.viewID);
		}
	}

	public INetworkView FindNetworkView(int viewID)
	{
		if (viewCache.ContainsKey(viewID))
		{
			return viewCache[viewID];
		}
		return null;
	}
}
