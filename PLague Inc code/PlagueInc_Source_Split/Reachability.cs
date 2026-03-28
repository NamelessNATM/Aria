// Extracted from Monolith
	public class Reachability
	{
		public volatile string hostName = "http://www.google.com";

		public volatile int pollIntervalInMilliseconds = 5000;

		public volatile bool reachabilityFailed = true;

		public void Update()
		{
			while (true)
			{
				TestConnection();
				Thread.Sleep(pollIntervalInMilliseconds);
			}
		}

		private void TestConnection()
		{
			WebClient webClient = null;
			Stream stream = null;
			try
			{
				webClient = new WebClient();
				stream = webClient.OpenRead(hostName);
				reachabilityFailed = false;
			}
			catch
			{
				reachabilityFailed = true;
			}
			finally
			{
				webClient?.Dispose();
				stream?.Dispose();
			}
		}
	}
}
namespace AurochDigital.Matchmaking
{
