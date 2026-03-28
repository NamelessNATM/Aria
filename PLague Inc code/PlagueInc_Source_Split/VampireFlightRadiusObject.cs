// Extracted from Monolith
public class VampireFlightRadiusObject : MapObject
{
	public Transform radiusObject;

	public void Remove()
	{
		Cleanup();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}

	public void Show()
	{
		base.gameObject.SetActive(value: true);
	}

	public void SetFlightRadius(float f)
	{
		radiusObject.localScale = Vector3.one * f * 1.4f;
	}

	public override void SetScaleFactor(float factor)
	{
		base.SetScaleFactor(1f);
	}

	public void Cleanup()
	{
		CInterfaceManager.instance.RemoveScaleObject(this);
	}
}
