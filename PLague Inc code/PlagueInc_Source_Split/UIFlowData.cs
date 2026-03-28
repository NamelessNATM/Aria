// Extracted from Monolith
public static class UIFlowData
{
	public static readonly IDictionary<string, IList<string>> aurochUIHistoryMap = new Dictionary<string, IList<string>>
	{
		{
			"plagueinc://screen/scenarios",
			new List<string> { "Main_Sub_Main", "Main_Sub_NewGame", "Menu_Sub_Official" }
		},
		{
			"plagueinc://screen/progress",
			new List<string>()
		},
		{
			"plagueinc://screen/diseaseSelection",
			new List<string> { "Main_Sub_Main", "Main_Sub_NewGame", "GameSetupScreen" }
		},
		{
			"plagueinc://screen/specialDiseaseSelection",
			new List<string> { "Main_Sub_Main", "Main_Sub_NewGame", "GameSetupScreen" }
		},
		{
			"plagueinc://screen/speedruns",
			new List<string> { "Main_Sub_Main", "Main_Sub_NewGame", "Menu_Sub_Speedrun" }
		}
	};
}
public sealed class CSteamIDSerializationSurrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		info.AddValue("m_SteamID", ((CSteamID)obj).m_SteamID);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		CSteamID cSteamID = (CSteamID)obj;
		cSteamID.m_SteamID = (ulong)info.GetValue("m_SteamID", cSteamID.m_SteamID.GetType());
		return cSteamID;
	}
}
namespace AurochDigital
{
