// Extracted from Monolith
public static class RouteExporter
{
	public static string StartExport(List<TravelRoute> selectedAirRoutes, List<TravelRoute> selectedSeaRoutes)
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		RouteWrite(stringWriter, selectedAirRoutes, selectedSeaRoutes);
		return stringWriter.ToString();
	}

	private static void RouteWrite(StringWriter sw, List<TravelRoute> selectedAirRoutes, List<TravelRoute> selectedSeaRoutes)
	{
		sw.WriteLine("air_routes:");
		foreach (TravelRoute selectedAirRoute in selectedAirRoutes)
		{
			sw.Write(" " + selectedAirRoute.source.id);
			sw.Write(",");
			sw.Write(selectedAirRoute.destination.id);
			sw.Write(":");
			sw.WriteLine(selectedAirRoute.frequency);
		}
		sw.WriteLine(" ");
		sw.WriteLine("ocean_routes:");
		foreach (TravelRoute selectedSeaRoute in selectedSeaRoutes)
		{
			sw.Write(" " + selectedSeaRoute.source.id);
			sw.Write(",");
			sw.Write(selectedSeaRoute.destination.id);
			sw.Write(":");
			sw.WriteLine(selectedSeaRoute.frequency);
		}
	}
}
