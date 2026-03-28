// Extracted from Monolith
public class TooltipVehicleInfo : TooltipObject
{
	public GameObject vehicle;

	public void Update()
	{
		VehicleObject component = vehicle.GetComponent<VehicleObject>();
		if (component != null && component.source != null && component.destination != null)
		{
			Country source = component.source;
			Country destination = component.destination;
			Variables["name"] = component.name;
			Variables["source"] = source.name;
			Variables["destination"] = destination.name;
		}
	}
}
