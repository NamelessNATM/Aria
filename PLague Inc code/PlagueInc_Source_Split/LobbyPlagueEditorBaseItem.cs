// Extracted from Monolith
public class LobbyPlagueEditorBaseItem : MonoBehaviour
{
	public UIButton coreBtn;

	public UIToggle coreTgl;

	public Animator anim;

	public UILabel nameLbl;

	public bool isSelected { get; private set; }

	public void UpdateSelectedState(bool isSelected)
	{
		this.isSelected = isSelected;
		coreTgl.value = isSelected;
	}
}
