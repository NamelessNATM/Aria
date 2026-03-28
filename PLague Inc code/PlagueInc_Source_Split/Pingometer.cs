// Extracted from Monolith
public class Pingometer : MonoBehaviour
{
	public UISprite indicator;

	public TooltipObject tooltipObject;

	private void OnEnable()
	{
		if (CGameManager.game != null)
		{
			if (CGameManager.gameType == IGame.GameType.VersusMP)
			{
				StartCoroutine(CoVersesUpdate());
			}
			else if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				StartCoroutine(CoCoopUpdate());
			}
		}
	}

	private void OnDisable()
	{
		StopCoroutine("CoVersesUpdate");
		StopCoroutine("CoCoopUpdate");
	}

	private IEnumerator CoVersesUpdate()
	{
		while (!(CGameManager.game == null))
		{
			MultiplayerGame g = CGameManager.game as MultiplayerGame;
			double aping = g.averagePing;
			double ping = g.ping;
			if (aping >= 300.0)
			{
				indicator.color = Color.red;
			}
			else if (aping >= 200.0)
			{
				indicator.color = Color.yellow;
			}
			else
			{
				indicator.color = Color.green;
			}
			tooltipObject.Variables["ping"] = aping.ToString("F0") + "ms";
			tooltipObject.LocalisationTag = "MP_Network_Ping_Time";
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator CoCoopUpdate()
	{
		while (!(CGameManager.game == null))
		{
			CooperativeGame g = CGameManager.game as CooperativeGame;
			double aping = g.averagePing;
			double ping = g.ping;
			if (aping >= 300.0)
			{
				indicator.color = Color.red;
			}
			else if (aping >= 200.0)
			{
				indicator.color = Color.yellow;
			}
			else
			{
				indicator.color = Color.green;
			}
			tooltipObject.Variables["ping"] = aping.ToString("F0") + "ms";
			tooltipObject.LocalisationTag = "MP_Network_Ping_Time";
			yield return new WaitForSeconds(1f);
		}
	}
}
