// Extracted from Monolith
public class RouteBoat : MonoBehaviour
{
	[HideInInspector]
	public GameObject[] mpWaypoints;

	public string Source = string.Empty;

	public string Destination = string.Empty;

	private float[] mpDistances;

	private float mfDistanceTotal;

	private float mfDistanceFactor;

	private Spline mpSpline;

	public float Distance => mfDistanceTotal;

	public float DistanceFactor => mfDistanceFactor;

	public void SetWaypoints(GameObject[] pWaypoints)
	{
		mpWaypoints = pWaypoints;
		if (mpWaypoints == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void CalculateDistances()
	{
		int num = mpWaypoints.Length - 1;
		mpDistances = new float[num];
		mfDistanceTotal = 0f;
		for (int i = 0; i < num; i++)
		{
			float num2 = Vector3.Distance(mpWaypoints[i].transform.position, mpWaypoints[i + 1].transform.position);
			mpDistances[i] = num2;
			mfDistanceTotal += num2;
		}
		mfDistanceFactor = 1f / mfDistanceTotal;
	}

	public bool HasFinishedRoute(float fDistance)
	{
		return fDistance >= mfDistanceTotal;
	}

	public int GetCurrentSegment(float factor, bool bReverse)
	{
		return GetCurrentSegment((!bReverse) ? factor : (1f - factor));
	}

	public int GetCurrentSegment(float factor)
	{
		return mpSpline.GetSplineSegment(factor).StartNode.GetInstanceID();
	}

	public Vector3 GetPositionFromSpline(float factor, bool bReverse)
	{
		return GetPositionFromSpline((!bReverse) ? factor : (1f - factor));
	}

	public Vector3 GetPositionFromSpline(float factor)
	{
		return mpSpline.GetPositionOnSpline(factor);
	}

	private Vector3 GetPositionFromSplineInternal(float factor)
	{
		float num = factor * mfDistanceTotal;
		if (num <= 0f)
		{
			return mpWaypoints[0].transform.position;
		}
		if (num >= mfDistanceTotal)
		{
			return mpWaypoints[mpWaypoints.Length - 1].transform.position;
		}
		float num2 = 0f;
		float num3 = 0f;
		int num4 = mpDistances.Length;
		for (int i = 0; i < num4; i++)
		{
			num2 += mpDistances[i];
			if (num < num2)
			{
				float t = (num - num3) / (num2 - num3);
				Vector3 waypointPos = GetWaypointPos(i - 1);
				Vector3 waypointPos2 = GetWaypointPos(i);
				Vector3 waypointPos3 = GetWaypointPos(i + 1);
				Vector3 waypointPos4 = GetWaypointPos(i + 2);
				return PointOnCurve(waypointPos, waypointPos2, waypointPos3, waypointPos4, t);
			}
			num3 += mpDistances[i];
		}
		return Vector3.zero;
	}

	private Vector3 GetWaypointPos(int idx)
	{
		if (idx < 0)
		{
			Vector3 position = mpWaypoints[0].transform.position;
			Vector3 position2 = mpWaypoints[1].transform.position;
			Vector3 vector = position - position2;
			return position + vector;
		}
		if (idx > mpWaypoints.Length - 1)
		{
			Vector3 position3 = mpWaypoints[mpWaypoints.Length - 1].transform.position;
			Vector3 position4 = mpWaypoints[mpWaypoints.Length - 2].transform.position;
			Vector3 vector2 = position3 - position4;
			return position3 + vector2;
		}
		return mpWaypoints[idx].transform.position;
	}

	public Quaternion GetOrientationFromSpline(float factor, bool bReverse)
	{
		if (bReverse)
		{
			return Quaternion.LookRotation(-mpSpline.GetTangentToSpline(1f - factor), Vector3.back);
		}
		return GetOrientationFromSpline(factor);
	}

	private Quaternion GetOrientationFromSpline(float factor)
	{
		return mpSpline.GetOrientationOnSpline(factor);
	}

	private Quaternion GetOrientationFromSplineInternal(float factor, bool bReverse)
	{
		factor = ((!bReverse) ? factor : (1f - factor));
		Vector3 positionFromSpline = GetPositionFromSpline(factor);
		Vector3 positionFromSpline2 = GetPositionFromSpline(factor * 1.1f);
		Vector3 normalized = (positionFromSpline2 - positionFromSpline).normalized;
		if (normalized == Vector3.zero)
		{
			return Quaternion.identity;
		}
		if (bReverse)
		{
			return Quaternion.LookRotation(-normalized, Vector3.back);
		}
		return Quaternion.LookRotation(normalized, Vector3.back);
	}

	public Vector3 GetPosition(float fDistance, bool bReverse)
	{
		return (!bReverse) ? GetPosition(fDistance) : GetPositionReverse(fDistance);
	}

	private Vector3 GetPosition(float fDistance)
	{
		if (fDistance <= 0f)
		{
			return mpWaypoints[0].transform.position;
		}
		if (fDistance >= mfDistanceTotal)
		{
			return mpWaypoints[mpWaypoints.Length - 1].transform.position;
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = mpDistances.Length;
		for (int i = 0; i < num3; i++)
		{
			num += mpDistances[i];
			if (fDistance < num)
			{
				float t = (fDistance - num2) / (num - num2);
				return Vector3.Lerp(mpWaypoints[i].transform.position, mpWaypoints[i + 1].transform.position, t);
			}
			num2 += mpDistances[i];
		}
		return Vector3.zero;
	}

	private Vector3 GetPositionReverse(float fDistance)
	{
		if (fDistance <= 0f)
		{
			return mpWaypoints[mpWaypoints.Length - 1].transform.position;
		}
		if (fDistance >= mfDistanceTotal)
		{
			return mpWaypoints[0].transform.position;
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = mpDistances.Length;
		for (int num4 = num3 - 1; num4 >= 0; num4--)
		{
			num += mpDistances[num4];
			if (fDistance < num)
			{
				float t = (fDistance - num2) / (num - num2);
				return Vector3.Lerp(mpWaypoints[num4 + 1].transform.position, mpWaypoints[num4].transform.position, t);
			}
			num2 += mpDistances[num4];
		}
		return Vector3.zero;
	}

	public Vector3 GetDirection(float fDistance, bool bReverse)
	{
		return (!bReverse) ? GetDirection(fDistance) : GetDirectionReverse(fDistance);
	}

	private Vector3 GetDirection(float fDistance)
	{
		if (fDistance <= 0f)
		{
			return mpWaypoints[0].transform.position;
		}
		if (fDistance >= mfDistanceTotal)
		{
			return mpWaypoints[mpWaypoints.Length - 1].transform.position;
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = mpDistances.Length;
		for (int i = 0; i < num3; i++)
		{
			num += mpDistances[i];
			if (fDistance < num)
			{
				return Vector3.Normalize(mpWaypoints[i + 1].transform.position - mpWaypoints[i].transform.position);
			}
			num2 += mpDistances[i];
		}
		return Vector3.zero;
	}

	private Vector3 GetDirectionReverse(float fDistance)
	{
		if (fDistance <= 0f)
		{
			return mpWaypoints[mpWaypoints.Length - 1].transform.position;
		}
		if (fDistance >= mfDistanceTotal)
		{
			return mpWaypoints[0].transform.position;
		}
		float num = 0f;
		float num2 = 0f;
		int num3 = mpDistances.Length;
		for (int num4 = num3 - 1; num4 >= 0; num4--)
		{
			num += mpDistances[num4];
			if (fDistance < num)
			{
				return Vector3.Normalize(mpWaypoints[num4].transform.position - mpWaypoints[num4 + 1].transform.position);
			}
			num2 += mpDistances[num4];
		}
		return Vector3.zero;
	}

	private void Start()
	{
		if (!string.IsNullOrEmpty(Source) && !string.IsNullOrEmpty(Destination))
		{
			CalculateDistances();
			CInterfaceManager.instance.AddRoute(Source, Destination, this);
			mpSpline = GetComponent<Spline>();
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}

	private void OnDrawGizmos()
	{
	}

	private Vector3 PointOnCurve(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
	{
		Vector3 result = default(Vector3);
		float num = t * t;
		float num2 = num * t;
		result.x = 0.5f * (2f * p1.x + (0f - p0.x + p2.x) * t + (2f * p0.x - 5f * p1.x + 4f * p2.x - p3.x) * num + (0f - p0.x + 3f * p1.x - 3f * p2.x + p3.x) * num2);
		result.y = 0.5f * (2f * p1.y + (0f - p0.y + p2.y) * t + (2f * p0.y - 5f * p1.y + 4f * p2.y - p3.y) * num + (0f - p0.y + 3f * p1.y - 3f * p2.y + p3.y) * num2);
		result.z = 0.5f * (2f * p1.z + (0f - p0.z + p2.z) * t + (2f * p0.z - 5f * p1.z + 4f * p2.z - p3.z) * num + (0f - p0.z + 3f * p1.z - 3f * p2.z + p3.z) * num2);
		return result;
	}
}
