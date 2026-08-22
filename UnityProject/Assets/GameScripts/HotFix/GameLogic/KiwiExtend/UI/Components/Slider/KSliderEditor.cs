#if UNITY_EDITOR

using Sirenix.OdinInspector;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	public partial class KSlider
	{
		[ ShowInInspector ]
		[ BoxGroup("滑条对象", CenterLabel = true, Order = 5) ]
		[ LabelText("背景") ]
		private Image SliderBG
		{
			get => slider.image;
			set => slider.image = value;
		}

		[ ShowInInspector ]
		[ BoxGroup("滑条对象") ]
		[ LabelText("填充") ]
		[ InfoBox("填充对象不得为 Null", InfoMessageType.Error, "@slider.fillRect == null") ]
		private RectTransform SliderFillRect
		{
			get => slider.fillRect;
			set => slider.fillRect = value;
		}

		[ ShowInInspector ]
		[ BoxGroup("滑条对象") ]
		[ LabelText("滑块") ]
		private RectTransform SliderHandleRect
		{
			get => slider.handleRect;
			set => slider.handleRect = value;
		}

		internal override bool CheckValidity(ref string msg)
		{
			base.CheckValidity(ref msg);

			if (SliderFillRect != null)
				return true;

			msg = "slider.fillRect 为 null. slider 的 fillRect 字段必须有对象.";

			return false;
		}

		protected override void OnReset()
		{
			base.OnReset();

			SliderBG         = rectTransform.Find("Background").GetComponent<RichImage>();
			SliderFillRect   = rectTransform.Find("Fill Area/Fill").rectTransform();
			SliderHandleRect = rectTransform.Find("Handle Slide Area/Handle").rectTransform();
			SliderText       = rectTransform.Find("Text").GetComponent<TextMeshProUGUI>();
		}
	}
}
#endif
