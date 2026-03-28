// Extracted from Monolith
public class UIStretchMultiple : UIStretch
{
	public bool targetLargest;

	public GameObject[] containers;

	public override void UpdateStretch()
	{
		if ((mAnim != null && mAnim.isPlaying) || style == Style.None)
		{
			return;
		}
		UIWidget uIWidget = ((!(container == null)) ? container.GetComponent<UIWidget>() : null);
		UIPanel uIPanel = ((!(container == null) || !(uIWidget == null)) ? container.GetComponent<UIPanel>() : null);
		float num = 1f;
		if (uIWidget != null)
		{
			Bounds bounds = uIWidget.CalculateBounds(base.transform.parent);
			mRect.x = bounds.min.x;
			mRect.y = bounds.min.y;
			mRect.width = bounds.size.x;
			mRect.height = bounds.size.y;
		}
		else if (uIPanel != null)
		{
			if (uIPanel.clipping == UIDrawCall.Clipping.None)
			{
				float num2 = ((!(mRoot != null)) ? 0.5f : ((float)mRoot.activeHeight / (float)Screen.height * 0.5f));
				mRect.xMin = (float)(-Screen.width) * num2;
				mRect.yMin = (float)(-Screen.height) * num2;
				mRect.xMax = 0f - mRect.xMin;
				mRect.yMax = 0f - mRect.yMin;
			}
			else
			{
				Vector4 clipRange = uIPanel.clipRange;
				mRect.x = clipRange.x - clipRange.z * 0.5f;
				mRect.y = clipRange.y - clipRange.w * 0.5f;
				mRect.width = clipRange.z;
				mRect.height = clipRange.w;
			}
		}
		else if (containers.Length > 0)
		{
			Transform parent = base.transform.parent;
			Bounds bounds2 = default(Bounds);
			Bounds bounds3 = default(Bounds);
			bool flag = false;
			for (int i = 0; i < containers.Length; i++)
			{
				bounds3 = ((!(parent != null)) ? NGUIMath.CalculateRelativeWidgetBounds(containers[i].transform) : NGUIMath.CalculateRelativeWidgetBounds(parent, containers[i].transform));
				if (!flag || (bounds3.size.x > bounds2.size.x && targetLargest))
				{
					flag = true;
					bounds2 = bounds3;
				}
			}
			mRect.x = bounds2.min.x;
			mRect.y = bounds2.min.y;
			mRect.width = bounds2.size.x;
			mRect.height = bounds2.size.y;
		}
		else
		{
			if (!(uiCamera != null))
			{
				return;
			}
			mRect = uiCamera.pixelRect;
			if (mRoot != null)
			{
				num = mRoot.pixelSizeAdjustment;
			}
		}
		float num3 = mRect.width;
		float num4 = mRect.height;
		if (num != 1f && num4 > 1f)
		{
			float num5 = (float)mRoot.activeHeight / num4;
			num3 *= num5;
			num4 *= num5;
		}
		Vector3 vector = ((!(mWidget != null)) ? mTrans.localScale : new Vector3(mWidget.width, mWidget.height));
		if (style == Style.BasedOnHeight)
		{
			vector.x = relativeSize.x * num4;
			vector.y = relativeSize.y * num4;
		}
		else if (style == Style.FillKeepingRatio)
		{
			float num6 = num3 / num4;
			float num7 = initialSize.x / initialSize.y;
			if (num7 < num6)
			{
				float num8 = num3 / initialSize.x;
				vector.x = num3;
				vector.y = initialSize.y * num8;
			}
			else
			{
				float num9 = num4 / initialSize.y;
				vector.x = initialSize.x * num9;
				vector.y = num4;
			}
		}
		else if (style == Style.FitInternalKeepingRatio)
		{
			float num10 = num3 / num4;
			float num11 = initialSize.x / initialSize.y;
			if (num11 > num10)
			{
				float num12 = num3 / initialSize.x;
				vector.x = num3;
				vector.y = initialSize.y * num12;
			}
			else
			{
				float num13 = num4 / initialSize.y;
				vector.x = initialSize.x * num13;
				vector.y = num4;
			}
		}
		else
		{
			if (style != Style.Vertical)
			{
				vector.x = relativeSize.x * num3;
			}
			if (style != Style.Horizontal)
			{
				vector.y = relativeSize.y * num4;
			}
		}
		if (mSprite != null)
		{
			float num14 = ((!(mSprite.atlas != null)) ? 1f : mSprite.atlas.pixelSize);
			vector.x -= borderPadding.x * num14;
			vector.y -= borderPadding.y * num14;
			if (style != Style.Vertical)
			{
				mSprite.width = Mathf.RoundToInt(vector.x);
			}
			if (style != Style.Horizontal)
			{
				mSprite.height = Mathf.RoundToInt(vector.y);
			}
			if (shouldClampBoarders)
			{
				mSprite.width = (int)Mathf.Clamp(mSprite.width, boarderMin.x, boarderMax.x);
				mSprite.height = (int)Mathf.Clamp(mSprite.height, boarderMin.y, boarderMax.y);
			}
			vector = Vector3.one;
		}
		else if (mWidget != null)
		{
			if (style != Style.Vertical)
			{
				mWidget.width = Mathf.RoundToInt(vector.x - borderPadding.x);
			}
			if (style != Style.Horizontal)
			{
				mWidget.height = Mathf.RoundToInt(vector.y - borderPadding.y);
			}
			if (shouldClampBoarders)
			{
				mWidget.width = (int)Mathf.Clamp(mWidget.width, boarderMin.x, boarderMax.x);
				mWidget.height = (int)Mathf.Clamp(mWidget.height, boarderMin.y, boarderMax.y);
			}
			vector = Vector3.one;
		}
		else if (mPanel != null)
		{
			Vector4 clipRange2 = mPanel.clipRange;
			if (style != Style.Vertical)
			{
				clipRange2.z = vector.x - borderPadding.x;
			}
			if (style != Style.Horizontal)
			{
				clipRange2.w = vector.y - borderPadding.y;
			}
			if (shouldClampBoarders)
			{
				clipRange2.z = Mathf.Clamp(clipRange2.z, boarderMin.x, boarderMax.x);
				clipRange2.w = Mathf.Clamp(clipRange2.w, boarderMin.y, boarderMax.y);
			}
			mPanel.clipRange = clipRange2;
			vector = Vector3.one;
		}
		else
		{
			if (style != Style.Vertical)
			{
				vector.x -= borderPadding.x;
			}
			if (style != Style.Horizontal)
			{
				vector.y -= borderPadding.y;
			}
			if (shouldClampBoarders)
			{
				vector.x = Mathf.Clamp(vector.x, boarderMin.x, boarderMax.x);
				vector.y = Mathf.Clamp(vector.y, boarderMin.y, boarderMax.y);
			}
		}
		if (mTrans.localScale != vector)
		{
			mTrans.localScale = vector;
		}
		if (runOnlyOnce && Application.isPlaying)
		{
			UnityEngine.Object.Destroy(this);
		}
	}
}
[AddComponentMenu("NGUI/UI/Text List")]
