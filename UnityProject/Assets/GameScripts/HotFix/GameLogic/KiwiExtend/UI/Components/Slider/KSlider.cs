using Sirenix.OdinInspector;

using TMPro;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// UI文本代理脚本
	/// </summary>
	[ RequireComponent(typeof(Slider)) ]
	public partial class KSlider : UIElement, IPointerUpHandler
	{
		#region 可用状态

		/// <summary>
		/// 是否为可用状态
		/// </summary>
		[ LabelText("是否可用") ]
		[ ShowInInspector ]
		[ PropertyOrder(-1) ]
		public bool interactable
		{
			get => slider.interactable;
			set
			{
				if (!canGray)
					slider.interactable = value;
				else
					SetInteractable(value);
			}
		}

		/// <summary>
		/// 设置互动状态
		/// </summary>
		/// <param name="state">是否可以互动</param>
		private void SetInteractable(bool state)
		{
			if (!canGray)
				return;

			slider.interactable = state || invalidCanClick;

			SetGray(!state);
		}

		#endregion

		#region Slider 属性

		private Slider _slider;

		public Slider slider
		{
			get
			{
				if (_slider == null)
					_slider = GetComponent<Slider>();

				return _slider;
			}
		}

		#endregion

		#region 常用属性

		public float value
		{
			get => slider.value;
			set => slider.value = value;
		}

		public float minValue
		{
			get => slider.minValue;
			set => slider.minValue = value;
		}

		public float maxValue
		{
			get => slider.maxValue;
			set => slider.maxValue = value;
		}

		public float normalizedValue
		{
			get => slider.normalizedValue;
			set => slider.normalizedValue = value;
		}

		#endregion

		#region Text 属性

		[ SerializeField ]
		[ ShowInInspector ]
		[ BoxGroup("滑条对象") ]
		[ LabelText("文本") ]
		private TextMeshProUGUI _sliderText;

		public TextMeshProUGUI SliderText
		{
			get => _sliderText;
			private set => _sliderText = value;
		}

		/// <summary>
		/// 设置文本描述内容
		/// </summary>
		/// <param name="text">内容</param>
		public void SetText(string text)
		{
			if (_sliderText != null)
				_sliderText.text = text;
		}

		#endregion

		#region 无效与置灰

		/// <summary>
		/// 是否可以使用按钮置灰状态
		/// </summary>
		[ SerializeField ]
		[ LabelText("是否允许置灰") ]
		[ ToggleGroup("canGray", ToggleGroupTitle = "无效置灰", Order = 8) ]
		private bool canGray = true;

		/// <summary>
		/// 置灰状态是否影响子物体
		/// </summary>
		[ SerializeField ]
		[ LabelText("是否影响子物体") ]
		[ ToggleGroup("canGray") ]
		private bool grayAffectChild = true;

		/// <summary>
		/// 无效状态下是否可点击
		/// </summary>
		[ SerializeField ]
		[ LabelText("无效是否可点击") ]
		[ ToggleGroup("canGray") ]
		private bool invalidCanClick;

		/// <summary>
		/// 设置置灰状态
		/// </summary>
		/// <param name="isGray">是否置灰</param>
		private void SetGray(bool isGray)
		{
			if (grayAffectChild)
				UIEffectHelper.SetGrayRecursion(gameObject, isGray);
			else
			{
				if (slider.image != null)
					UIEffectHelper.SetGray(slider.image, isGray);
			}
		}

		#endregion

		#region OnValueChanged

		private Slider.SliderEvent _onValueChanged = new Slider.SliderEvent();

		public Slider.SliderEvent onValueChanged => _onValueChanged;

		private void OnValueChanged(float val) { onValueChanged.Invoke(val); }

		#endregion

		#region OnPointerUp

		[ SerializeField ]
		[ PropertyOrder(10) ]
		[ Space ]
		private Slider.SliderEvent _onPointerUp = new Slider.SliderEvent();

		public Slider.SliderEvent onPointerUp => _onPointerUp;

		#endregion

		/// <summary>
		/// 设置滑动条的值(和文本描述)
		/// </summary>
		/// <param name="val">滑动条数值</param>
		/// <param name="text">描述内容</param>
		public void SetValue(float val, string text = null)
		{
			value = val;

			if (text != null)
				SetText(text);
		}

		protected override void OnAwake()
		{
			base.OnAwake();

			slider.onValueChanged.AddListener(OnValueChanged);
		}

		public void OnPointerUp(PointerEventData eventData) { onPointerUp.Invoke(value); }
	}
}
