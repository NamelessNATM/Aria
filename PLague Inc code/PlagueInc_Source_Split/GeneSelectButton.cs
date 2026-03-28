// Extracted from Monolith
public class GeneSelectButton : MonoBehaviour
{
	public Gene gene;

	public UILabel nameLabel;

	public GameObject locked;

	internal UIImageButton button;

	private Color baseColor;

	internal CGSGeneSubScreen subScreen;

	private void Awake()
	{
		button = GetComponent<UIImageButton>();
	}

	public void SetActive(bool b)
	{
		NGUITools.SetActive(base.gameObject, b);
	}

	public void SetLocked(bool b)
	{
		NGUITools.SetActive(locked, b);
	}

	public void SetGene(Gene g)
	{
		gene = g;
		nameLabel.text = CLocalisationManager.GetText(g.geneName);
	}

	public void OnClick()
	{
		if (gene != null)
		{
			subScreen.ViewGene(gene);
		}
	}

	public void SetSelected(bool b)
	{
		button.OnSelected(b);
	}
}
