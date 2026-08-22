using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	[ RequireComponent(typeof(Toggle)) ]
	public partial class KToggle : UIElement , IPointerDownHandler , IPointerUpHandler , IPointerClickHandler
	{
		#region Toggle 属性

		private Toggle _toggle;

		public Toggle toggle
		{
			get
			{
				if (_toggle == null)
					_toggle = GetComponent<Toggle>();

				return _toggle;
			}
		}

		#endregion

		#region 可用状态

		/// <summary>
		/// 是否为可用状态
		/// </summary>
		[ LabelText("是否可用") ]
		[ ShowInInspector ]
		[ PropertyOrder(-1) ]
		public bool interactable
		{
			get => toggle.interactable;
			set
			{
				if (!canGray)
					toggle.interactable = value;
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

			toggle.interactable = state || invalidCanClick;

			SetGray(!state);
		}

		#endregion

		#region isOn 属性

		[ ShowInInspector ]
		public bool isOn
		{
			get => toggle != null && toggle.isOn;
			set
			{
				if (toggle != null)
				{
					toggle.isOn = value;

#if UNITY_EDITOR
					if (!Application.isPlaying)
					{
						OnValueChanged(value);
						UnityEditor.EditorUtility.SetDirty(gameObject);
					}
#endif
				}
			}
		}

		#endregion

		#region ToggleGroup

		[ SerializeField ]
		[ HideInInspector ]
		private KToggleGroup _group;

		[ LabelText("开关组") ]
		[ ShowInInspector ]
		public KToggleGroup group
		{
			get => _group;
			set
			{
				_group       = value;
				toggle.group = _group != null ? _group.toggleGroup : null;
			}
		}

		#endregion

		#region 开关效果

		[ SerializeField ]
		[ LabelText("效果类型") ]
		[ PropertyOrder(2) ]
		[ BoxGroup("开关属性" , CenterLabel = true) ]
		private ToggleType _toggleType = ToggleType.Native;

		/// <summary>
		/// 多状态图片组件
		/// </summary>
		[ SerializeField ]
		[ Indent ]
		[ LabelText("状态图对象") ]
		[ ShowIf("_toggleType" , ToggleType.SwitchStatue) ]
		[ PropertyOrder(2) ]
		[ BoxGroup("开关属性") ]
		private KImage[ ] _images;

		/// <summary>
		/// 多状态文字组件
		/// </summary>
		[ SerializeField ]
		[ Indent ]
		[ LabelText("状态图文字") ]
		[ ShowIf("_toggleType" , ToggleType.SwitchStatue) ]
		[ PropertyOrder(2) ]
		[ BoxGroup("开关属性") ]
		private KLabel[ ] _tmps;

		/// <summary>
		/// 开关的ON对象
		/// </summary>
		[ SerializeField ]
		[ Indent ]
		[ LabelText("ON 对象") ]
		[ ShowIf("_toggleType" , ToggleType.SwitchObjects) ]
		[ PropertyOrder(2) ]
		[ BoxGroup("开关属性") ]
		private GameObject[ ] _on;

		/// <summary>
		/// 开关的OFF对象
		/// </summary>
		[ SerializeField ]
		[ Indent ]
		[ LabelText("OFF 对象") ]
		[ ShowIf("_toggleType" , ToggleType.SwitchObjects) ]
		[ PropertyOrder(2) ]
		[ BoxGroup("开关属性") ]
		private GameObject[ ] _off;

		#endregion

		#region 音效

		/// <summary>
		/// 按钮点击是否播放音效
		/// </summary>
		[ SerializeField ]
		[ ToggleGroup("usePlaySound" , ToggleGroupTitle = "音效" , Order = 9) ]
		[ PropertyOrder(7) ]
		private bool usePlaySound = true;

		[ SerializeField ]
		[ ToggleGroup("usePlaySound") ]
		[ HideLabel ]
		private UISoundHelper soundHelper;

		#endregion

		#region 无效与置灰

		/// <summary>
		/// 是否可以使用按钮置灰状态
		/// </summary>
		[ SerializeField ]
		[ LabelText("是否允许置灰") ]
		[ ToggleGroup("canGray" , ToggleGroupTitle = "无效置灰" , Order = 8) ]
		[ PropertyOrder(6) ]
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
				UIEffectHelper.SetGrayRecursion(gameObject , isGray);
			else
			{
				if (toggle.image != null)
					UIEffectHelper.SetGray(toggle.image , isGray);
			}
		}

		#endregion

		#region OnValueChanged 事件

		/// <summary>
		/// 值发生改变事件
		/// </summary>
		[ SerializeField ]
		[ FoldoutGroup("Event" , Order = 11) ]
		private Toggle.ToggleEvent _onValueChanged = new Toggle.ToggleEvent();

		/// <summary>
		/// 值发生改变事件
		/// </summary>
		public Toggle.ToggleEvent onValueChanged => _onValueChanged;

		#endregion

		/// <summary>
		/// 设置 isOn 不调用 ValueChange
		/// </summary>
		/// <param name="value"></param>
		public void SetIsOnWithoutNotify(bool value) { toggle.SetIsOnWithoutNotify(value); }

		private void PointerDown()
		{
			if (!toggle.IsActive() || !toggle.IsInteractable())
				return;

			UISystemProfilerApi.AddMarker("UIToggleProxy.onPointerDown" , this);

			if (usePlaySound)
				soundHelper.Play(POINTER_TYPE.DOWN);
		}

		private void PointerUp()
		{
			if (!toggle.IsActive())
				return;

			UISystemProfilerApi.AddMarker("UIToggleProxy.onPointerUp" , this);

			if (usePlaySound)
				soundHelper.Play(POINTER_TYPE.UP);
		}

		private void OnValueChanged(bool value)
		{
			switch (_toggleType)
			{
				case ToggleType.SwitchStatue:
				{
					if (_images != null && _images.Length > 0)
					{
						foreach (var image in _images)
						{
							image.SetState(value ? 1 : 0);
						}
					}

					if (_tmps != null && _tmps.Length > 0)
					{
						foreach (var tmp in _tmps)
						{
							tmp.SetState(value ? 1 : 0);
						}
					}

					break;
				}

				case ToggleType.SwitchObjects:
					if (_on != null && _on.Length > 0)
					{
						foreach (var go in _on)
						{
							go.SetActive(value);
						}
					}

					if (_off != null && _off.Length > 0)
					{
						foreach (var go in _off)
						{
							go.SetActive(!value);
						}
					}

					break;

				case ToggleType.Native:
				default:
					break;
			}

			_onValueChanged?.Invoke(value);
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
				return;

			PointerDown();
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
				return;

			PointerUp();
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
				return;
			if (usePlaySound)
				soundHelper.Play(POINTER_TYPE.CLICK);
		}

		protected override void OnAwake()
		{
			base.OnAwake();

			if (group != null)
				toggle.group = group.toggleGroup;

			OnValueChanged(toggle.isOn);

			toggle.onValueChanged.AddListener(OnValueChanged);
		}

		/// <summary>
		/// 开关效果类型
		/// </summary>
		private enum ToggleType
		{
			/// <summary>
			/// Unity Toggle 类型
			/// </summary>
			[ InspectorName("Unity Toggle") ]
			Native ,

			/// <summary>
			/// 切换对象类型
			/// </summary>
			[ InspectorName("切换对象") ]
			SwitchObjects ,

			/// <summary>
			/// 切换状态类型
			/// </summary>
			[ InspectorName("切换状态") ]
			SwitchStatue ,
		}
	}
}
