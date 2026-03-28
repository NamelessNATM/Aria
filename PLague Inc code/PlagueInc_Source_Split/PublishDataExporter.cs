// Extracted from Monolith
public static class PublishDataExporter
{
	public static string StartExport(PublishData publish)
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter();
		stringWriter.WriteLine("publish:");
		stringWriter.WriteLine(" visibility:{0}", publish.visibility);
		stringWriter.WriteLine(" publish_id:{0}", publish.publishId);
		stringWriter.WriteLine(" has_published:{0}", publish.hasPublished);
		stringWriter.WriteLine(" image_counter_text:{0}", publish.imageCounterText);
		return stringWriter.ToString();
	}
}
