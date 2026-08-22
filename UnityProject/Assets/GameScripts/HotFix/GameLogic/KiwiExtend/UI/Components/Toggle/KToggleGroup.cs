using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	[ RequireComponent(typeof(ToggleGroup)) ]
	public class KToggleGroup : UIElement
	{
		#region ToggleGroup 属性

		private ToggleGroup _toggleGroup;

		public ToggleGroup toggleGroup
		{
			get
			{
				if (_toggleGroup == null)
					_toggleGroup = GetComponent<ToggleGroup>();

				return _toggleGroup;
			}
		}

		#endregion

		#region AllowSwitchOff 属性

		[ SerializeField ]
		[ HideInInspector ]
		private bool _allowSwitchOff;

		[ LabelText("是否允许全部为 OFF") ]
		[ ShowInInspector ]
		public bool allowSwitchOff
		{
			get => _allowSwitchOff;
			set
			{
				_allowSwitchOff            = value;
				toggleGroup.allowSwitchOff = _allowSwitchOff;
			}
		}

		#endregion

		protected override void OnAwake()
		{
			base.OnAwake();

			toggleGroup.allowSwitchOff = allowSwitchOff;
		}

		/// <summary>
		/// 通知指定 Toggle 勾选
		/// </summary>
		/// <param name="toggle">要通知的 toggle 对象</param>
		/// <param name="sendCallback">是否需要 toggle 执行 OnValueChanged 事件</param>
		public void NotifyToggleOn(Toggle toggle , bool sendCallback = true)
		{
			if (toggleGroup != null && toggle != null)
				toggleGroup.NotifyToggleOn(toggle , sendCallback);
		}

		/// <summary>
		/// 通知指定 Toggle 勾选
		/// </summary>
		/// <param name="proxy">要通知的 toggleProxy 对象</param>
		/// <param name="sendCallback">是否需要 toggle 执行 OnValueChanged 事件</param>
		public void NotifyToggleOn(KToggle proxy , bool sendCallback = true)
		{
			if (toggleGroup != null && proxy != null && proxy.toggle != null)
				toggleGroup.NotifyToggleOn(proxy.toggle , sendCallback);
		}

		/// <summary>
		/// 添加 Toggle 到组中
		/// </summary>
		/// <param name="proxy">要添加的 ToggleProxy 对象</param>
		public void RegisterToggle(KToggle proxy)
		{
			if (toggleGroup != null && proxy != null)
			{
				proxy.group = this;
				toggleGroup.RegisterToggle(proxy.toggle);
			}
		}

		/// <summary>
		/// 移除 Toggle
		/// </summary>
		/// <param name="proxy">要移除的 ToggleProxy</param>
		public void UnregisterToggle(KToggle proxy)
		{
			if (toggleGroup != null && proxy != null)
			{
				proxy.group = null;
				toggleGroup.UnregisterToggle(proxy.toggle);
			}
		}

		/// <summary>
		/// 确认有效状态
		/// </summary>
		public void EnsureValidState()
		{
			if (toggleGroup != null)
				toggleGroup.EnsureValidState();
		}

		/// <summary>
		/// 是否有任意一个 Toggle 的状态为 On
		/// </summary>
		/// <returns></returns>
		public bool AnyTogglesOn() { return toggleGroup.AnyTogglesOn(); }

		/// <summary>
		/// 设置全部 Toggle 为 Off
		/// </summary>
		/// <param name="sendCallback">是否需要 toggle 执行 OnValueChanged 事件</param>
		public void SetAllTogglesOff(bool sendCallback = true) { toggleGroup.SetAllTogglesOff(sendCallback); }
	}
}
