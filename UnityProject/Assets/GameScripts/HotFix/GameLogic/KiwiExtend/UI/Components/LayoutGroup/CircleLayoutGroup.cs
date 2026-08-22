using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 扇形布局组件
	/// </summary>
	[ AddComponentMenu("Kiwi/UI/Layout/Circle Layout Group") ]
	public class CircleLayoutGroup : LayoutGroup
	{
		public enum LAYOUT_MODE
		{
			/// <summary>
			/// 圆形平均分布
			/// </summary>
			[ InspectorName("圆形分布") ]
			CIRCULAR = 0 ,

			/// <summary>
			/// 扇形分布
			/// </summary>
			[ InspectorName("扇形分布") ]
			SECTORIAL = 1 ,
		}

		#region 变量

		[ LabelText("分布模式") ] public LAYOUT_MODE mode = LAYOUT_MODE.CIRCULAR;

		[ LabelText("半径") ] public float radius;

		[ LabelText("初始角度") , PropertyRange(0 , 360) ]
		public float initAngle;

		[ LabelText("是否保持弧度值不变") ,
		  ShowIf("mode" , LAYOUT_MODE.SECTORIAL) ,
		  HorizontalGroup("KeepRad") ]
		public bool keepRadLen;

		[ HideLabel , ShowIf("keepRadLen") ,
		  ShowIf("mode" , LAYOUT_MODE.SECTORIAL) ,
		  HorizontalGroup("KeepRad") , SuffixLabel("rad" , true) ]
		public float keepRadLenVal;

		[ LabelText("扇形度数") ,
		  ShowIf("mode" , LAYOUT_MODE.SECTORIAL) ,
		  PropertyRange(0 , 360) ]
		public float sectorAngle;

		[ LabelText("中心对齐") ,
		  ShowIf("mode" , LAYOUT_MODE.SECTORIAL) ,
		  InfoBox("如果勾选[保持弧度值不变],是否中心对齐到扇形中心,否则两端对齐") ]
		public bool sectorAlignCenter;

		/// <summary>
		/// 逆时针方向(counter-clockwise)
		/// </summary>
		[ LabelText("逆时针") ,
		  EnableIf("sectorAlignCenter" , false) ,
		  ShowIf("mode" , LAYOUT_MODE.SECTORIAL) , ]
		public bool sectorCCW = true;

		#endregion

		protected override void OnEnable()
		{
			base.OnEnable();

			Calculate();
		}

		public override void SetLayoutHorizontal() { Calculate(); }

		public override void SetLayoutVertical() { Calculate(); }

		public override void CalculateLayoutInputHorizontal()
		{
			base.CalculateLayoutInputHorizontal();

			Calculate();
		}

		public override void CalculateLayoutInputVertical() { Calculate(); }

		/// <summary>
		/// 计算半径
		/// </summary>
		private void Calculate()
		{
			m_Tracker.Clear();

			if (transform.childCount == 0)
				return;

			switch (mode)
			{
				case LAYOUT_MODE.CIRCULAR:
					Circular();

					break;

				case LAYOUT_MODE.SECTORIAL:
					Sector();

					break;
			}
		}

		/// <summary>
		/// 圆形平均分布
		/// </summary>
		private void Circular()
		{
			// rectChildren 来自父类,在 CalculateLayoutInputHorizontal() 中进行的非 active 和 IgnoreLayout 的子节点剔除
			if (rectChildren.Count <= 0) return;

			var initRad = initAngle * Mathf.Deg2Rad;
			var perRad  = 2 * Mathf.PI / rectChildren.Count;

			SetLayout(initRad , perRad);
		}

		/// <summary>
		/// 扇形分布
		/// </summary>
		private void Sector()
		{
			if (rectChildren.Count <= 0) return;

			var perRad  = 0f;
			var initRad = initAngle * Mathf.Deg2Rad;

			// 扇形弧度
			var sectorRad = sectorAngle * Mathf.Deg2Rad;

			if (keepRadLen)
			{
				// 弧长公式为: L = (angle * PI / 180) * radius = rad * radius, 要保持弧长不变,则需要改变rad即可, rad = L / radius
				perRad = keepRadLenVal / radius;

				if (sectorAlignCenter)
				{
					// 将initRad重置到sectorRad中线上
					initRad += (sectorCCW ? sectorRad * 0.5f : -sectorRad * 0.5f);

					if (rectChildren.Count > 1)
					{
						// 根据数量重置initRad
						var radOff = perRad * ((rectChildren.Count - 1) * 0.5f);
						initRad -= (sectorCCW ? radOff : -radOff);
					}
				}
				else
				{
					perRad = keepRadLenVal / radius;
				}
			}
			else
			{
				// 居中对齐到扇形中心
				if (sectorAlignCenter)
				{
					perRad  =  sectorRad / (rectChildren.Count + 1);
					initRad += sectorCCW ? perRad : -perRad;
				}
				else
				{
					perRad = rectChildren.Count == 1 ? 0 : sectorRad / (rectChildren.Count - 1);
				}
			}

			if (!sectorCCW)
			{
				perRad *= -1;
			}

			SetLayout(initRad , perRad);
		}

		private void SetLayout(float initRad , float perRad)
		{
			// 计算最佳大小
			float totalMin       = 0;
			float totalPreferred = 0;
			float totalFlexible  = 0;

			float minX = float.MaxValue;
			float maxX = float.MinValue;
			float minY = float.MaxValue;
			float maxY = float.MinValue;

			for (int i = 0 ; i < rectChildren.Count ; i++)
			{
				var child = rectChildren[i];

				//禁用子节点recttransform相关属性
				m_Tracker.Add(this , child ,
				              DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.Pivot);

				var size = child.rect.size;
				child.pivot     = new Vector2(0.5f , 0.5f);
				child.anchorMin = new Vector2(0.5f , 0.5f);
				child.anchorMax = new Vector2(0.5f , 0.5f);
				child.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal , size.x);
				child.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical , size.y);

				size *= 0.5f * child.localScale;
				var vPos = child.localPosition;
				var rad  = initRad + perRad * i;
				vPos.x              = radius * Mathf.Cos(rad);
				vPos.y              = radius * Mathf.Sin(rad);
				child.localPosition = vPos;

				var left               = vPos.x - size.x;
				if (left < minX) minX  = left;
				var right              = vPos.x + size.x;
				if (right > maxX) maxX = right;

				var bottom              = vPos.y - size.y;
				if (bottom < minY) minY = bottom;
				var top                 = vPos.y + size.y;
				if (top > maxY) maxY    = top;
			}

			// 此处宽高计算并不是很精确
			var w = Mathf.Abs(maxX - minX);
			var h = Mathf.Abs(maxY - minY);
			totalMin       = radius;
			totalPreferred = w;

			SetLayoutInputForAxis(totalMin , totalPreferred , totalFlexible , 0);
			totalPreferred = h;

			SetLayoutInputForAxis(totalMin , totalPreferred , totalFlexible , 1);
		}

#if UNITY_EDITOR
		protected override void OnValidate()
		{
			base.OnValidate();

			Calculate();
		}
#endif
	}
}
