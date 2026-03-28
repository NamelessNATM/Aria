// Extracted from Monolith
public class HudMPBarObject : HudBarObject
{
	public UISprite infectedP1;

	public UISprite infectedP2;

	public UISprite shared;

	public UISprite unknown;

	public UISprite healthy;

	public UISprite deadShared;

	public UISprite deadDividerSingle;

	public UISprite deadDividerBoth;

	public int size = 565;

	private int minWidth = 4;

	public override void Refresh()
	{
		CountryView countryView = CInterfaceManager.instance.HoverCountry;
		if (countryView == null)
		{
			countryView = CInterfaceManager.instance.SelectedCountryView;
		}
		if (countryView != null)
		{
			Country country = countryView.GetCountry();
			LocalDisease localDisease = null;
			LocalDisease localDisease2 = null;
			if (CGameManager.gameType == IGame.GameType.VersusMP)
			{
				MultiplayerGame multiplayerGame = (MultiplayerGame)CGameManager.game;
				localDisease = country.GetLocalDisease(multiplayerGame.GetMyDisease());
				localDisease2 = country.GetLocalDisease(multiplayerGame.GetTheirDisease());
			}
			else if (CGameManager.gameType == IGame.GameType.CoopMP)
			{
				CooperativeGame cooperativeGame = (CooperativeGame)CGameManager.game;
				localDisease = country.GetLocalDisease(cooperativeGame.GetMyDisease());
				localDisease2 = country.GetLocalDisease(cooperativeGame.GetTheirDisease());
			}
			double num = localDisease.controlledInfected + localDisease2.controlledInfected + localDisease.killedPopulation + localDisease2.killedPopulation + country.healthyPopulation;
			double num2 = country.totalHealthy;
			ulong killedPopulation = (ulong)localDisease.killedPopulation;
			ulong killedPopulation2 = (ulong)localDisease2.killedPopulation;
			ulong num3 = killedPopulation + killedPopulation2;
			if (!CGameManager.game.CanSeeDots(country))
			{
				shared.enabled = false;
				healthy.enabled = false;
				infectedP1.enabled = false;
				infectedP2.enabled = false;
				deadDividerSingle.enabled = false;
				deadDividerBoth.enabled = false;
				unknown.enabled = true;
				float num4 = (float)((double)num3 / num);
				int num5 = (int)((float)size * num4);
				deadShared.enabled = num5 > 0;
				deadShared.width = num5;
				return;
			}
			ulong controlledInfected = (ulong)localDisease.controlledInfected;
			ulong controlledInfected2 = (ulong)localDisease2.controlledInfected;
			ulong uncontrolledInfected = (ulong)localDisease.uncontrolledInfected;
			ulong uncontrolledInfected2 = (ulong)localDisease2.uncontrolledInfected;
			ulong num6 = uncontrolledInfected + uncontrolledInfected2;
			controlledInfected -= uncontrolledInfected2;
			controlledInfected2 -= uncontrolledInfected;
			float num7 = (float)((double)num3 / num);
			int num8 = 0;
			int num9 = 0;
			IDictionary<UISprite, int> dictionary = new Dictionary<UISprite, int>();
			int num10 = Mathf.CeilToInt((float)size * num7);
			if (num10 > 0 && num10 < minWidth)
			{
				num9 += num10;
				num10 = minWidth;
				num8 += minWidth;
			}
			dictionary.Add(deadShared, num10);
			int num11 = Mathf.CeilToInt((float)size * (float)((double)controlledInfected / num));
			if (num11 > 0 && num11 < minWidth)
			{
				num9 += num11;
				num11 = minWidth;
				num8 += minWidth;
			}
			dictionary.Add(infectedP1, num11);
			int num12 = Mathf.CeilToInt((float)size * (float)((double)num6 / num));
			if (num12 > 0 && num12 < minWidth)
			{
				num9 += num12;
				num12 = minWidth;
				num8 += minWidth;
			}
			dictionary.Add(shared, num12);
			int num13 = Mathf.CeilToInt((float)size * (float)((double)controlledInfected2 / num));
			if (num13 > 0 && num13 < minWidth)
			{
				num9 += num13;
				num13 = minWidth;
				num8 += minWidth;
			}
			dictionary.Add(infectedP2, num13);
			int num14 = Mathf.CeilToInt((float)size * (float)(num2 / num));
			if (num14 > 0 && num14 < minWidth)
			{
				num9 += num14;
				num8 += minWidth;
			}
			int num15 = size - num8;
			int num16 = size - num9;
			float num17 = 0f;
			foreach (KeyValuePair<UISprite, int> item in dictionary)
			{
				UISprite key = item.Key;
				int value = item.Value;
				if (value <= 0)
				{
					key.enabled = false;
					continue;
				}
				key.enabled = true;
				num17 = ((value <= minWidth) ? (num17 + (float)value) : (num17 + (float)value / (float)num16 * (float)num15));
				key.width = Mathf.Min(Mathf.FloorToInt(num17), size);
			}
			healthy.enabled = true;
			unknown.enabled = false;
			return;
		}
		World instance = World.instance;
		Disease disease = CGameManager.localPlayerInfo.disease;
		Disease disease2 = null;
		foreach (Disease disease3 in World.instance.diseases)
		{
			if (disease != disease3)
			{
				disease2 = disease3;
				break;
			}
		}
		double num18 = instance.totalPopulation;
		ulong totalHealthy = (ulong)instance.GetTotalHealthy();
		ulong currentTotalKilled = (ulong)disease.GetCurrentTotalKilled();
		ulong currentTotalKilled2 = (ulong)disease2.GetCurrentTotalKilled();
		ulong num19 = currentTotalKilled + currentTotalKilled2;
		ulong currentTotalControlledInfected = (ulong)disease.GetCurrentTotalControlledInfected();
		ulong currentTotalControlledInfected2 = (ulong)disease2.GetCurrentTotalControlledInfected();
		ulong currentTotalUncontrolledInfected = (ulong)disease.GetCurrentTotalUncontrolledInfected();
		ulong currentTotalUncontrolledInfected2 = (ulong)disease2.GetCurrentTotalUncontrolledInfected();
		ulong num20 = currentTotalUncontrolledInfected + currentTotalUncontrolledInfected2;
		currentTotalControlledInfected -= currentTotalUncontrolledInfected2;
		currentTotalControlledInfected2 -= currentTotalUncontrolledInfected;
		float num21 = (float)((double)num19 / num18);
		int num22 = 0;
		int num23 = 0;
		IDictionary<UISprite, int> dictionary2 = new Dictionary<UISprite, int>();
		int num24 = Mathf.CeilToInt((float)size * num21);
		if (num24 > 0 && num24 < minWidth)
		{
			num23 += num24;
			num24 = minWidth;
			num22 += minWidth;
		}
		dictionary2.Add(deadShared, num24);
		int num25 = Mathf.CeilToInt((float)size * (float)((double)currentTotalControlledInfected / num18));
		if (num25 > 0 && num25 < minWidth)
		{
			num23 += num25;
			num25 = minWidth;
			num22 += minWidth;
		}
		dictionary2.Add(infectedP1, num25);
		int num26 = Mathf.CeilToInt((float)size * (float)((double)num20 / num18));
		if (num26 > 0 && num26 < minWidth)
		{
			num23 += num26;
			num26 = minWidth;
			num22 += minWidth;
		}
		dictionary2.Add(shared, num26);
		int num27 = Mathf.CeilToInt((float)size * (float)((double)currentTotalControlledInfected2 / num18));
		if (num27 > 0 && num27 < minWidth)
		{
			num23 += num27;
			num27 = minWidth;
			num22 += minWidth;
		}
		dictionary2.Add(infectedP2, num27);
		int num28 = Mathf.CeilToInt((float)size * (float)((double)totalHealthy / num18));
		if (num28 > 0 && num28 < minWidth)
		{
			num23 += num28;
			num22 += minWidth;
		}
		int num29 = size - num22;
		int num30 = size - num23;
		float num31 = 0f;
		foreach (KeyValuePair<UISprite, int> item2 in dictionary2)
		{
			UISprite key2 = item2.Key;
			int value2 = item2.Value;
			key2.enabled = value2 > 0;
			num31 = ((value2 <= minWidth) ? (num31 + (float)value2) : (num31 + (float)value2 / (float)num30 * (float)num29));
			key2.width = Mathf.FloorToInt(num31);
		}
		healthy.enabled = true;
		unknown.enabled = false;
	}
}
