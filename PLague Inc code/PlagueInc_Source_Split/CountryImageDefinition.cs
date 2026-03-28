// Extracted from Monolith
	public class CountryImageDefinition
	{
		public string countryID;

		public Texture[] textures;

		[Header("Camera Controls")]
		public bool useDefaultControls = true;

		public Vector2 hudScreenScale = Vector2.one;

		public Vector2 hudScreenOffset;

		public Vector2 countryScreenScale = Vector2.one;

		public Vector2 countryScreenOffset;

		public Vector3 animationSpeed;

		public Vector3 animationAmount;
	}

	[Serializable]
