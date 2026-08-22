using System;

using Sirenix.OdinInspector;

using TMPro;

using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.Kiwi.UI
{
	[ RequireComponent(typeof(TMP_InputField)) ]
	public partial class KInputField : UIElement
	{
		/// <summary>
		/// 输入有效性检测事件
		/// </summary>
		[ Serializable ]
		public class InputValidateEvent : UnityEvent<string, int, char>
		{
		}

		#region InputField 属性

		[ SerializeField ]
		[ HideInInspector ] private TMP_InputField _tmpInputField;

		public TMP_InputField TMPInputField
		{
			get
			{
				if (_tmpInputField == null)
					_tmpInputField = GetComponent<TMP_InputField>();

				return _tmpInputField;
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
			get => TMPInputField.interactable;
			set => TMPInputField.interactable = value;
		}

		#endregion

		#region 是否检测输入有效性

		/// <summary>
		/// 是否检测输入有效性
		/// </summary>
		[ LabelText("是否检测输入有效性") ]
		[ SerializeField ]
		private bool _checkValidate = false;

		/// <summary>
		/// 是否检测输入有效性
		/// </summary>
		public bool checkValidate
		{
			get => _checkValidate;
			set
			{
				_checkValidate = value;

				if (_checkValidate)
					TMPInputField.onValidateInput += OnValidateInput;
				else
					TMPInputField.onValidateInput -= OnValidateInput;
			}
		}

		#endregion

		#region text 属性

		public string text
		{
			get => TMPInputField == null ? string.Empty : TMPInputField.text;
			set
			{
				if (TMPInputField == null) return;

				TMPInputField.text = value;
			}
		}

		#endregion

		#region OnValueChange 事件

		/// <summary>
		/// 值发生改变事件
		/// </summary>
		[ field : SerializeField ]
		[ field : FoldoutGroup("Event", Order = 11) ]
		public TMP_InputField.OnChangeEvent onValueChange { get; set; } = new();

		#endregion

		#region OnEndEdit 事件

		/// <summary>
		/// 当输入法点击提交或点击其他地方执行该事件
		/// </summary>
		[ field : SerializeField ]
		[ field : FoldoutGroup("Event", Order = 11) ]
		public TMP_InputField.SubmitEvent onEndEdit { get; set; } = new();

		#endregion

		#region OnSubmit 事件

		/// <summary>
		/// 当输入法点击提交按钮事件
		/// </summary>
		[ field : SerializeField ]
		[ field : FoldoutGroup("Event", Order = 11) ]
		public TMP_InputField.SubmitEvent onSubmit { get; set; } = new();

		#endregion

		#region OnSelect 事件

		/// <summary>
		/// 当被选中时的事件
		/// </summary>
		[ field : SerializeField ]
		[ field : FoldoutGroup("Event", Order = 11) ]
		public TMP_InputField.SelectionEvent onSelect { get; set; } = new();

		#endregion

		#region OnDeselect 事件

		/// <summary>
		/// 当取消选中时的事件
		/// </summary>
		[ field : SerializeField ]
		[ field : FoldoutGroup("Event", Order = 11) ]
		public TMP_InputField.SelectionEvent onDeselect { get; set; } = new();

		#endregion

		#region onValidateInput 事件

		/// <summary>
		/// 检测输入有效性事件
		/// </summary>
		public Func<string, int, char, char> onValidateInput { get; set; }

		/// <summary>
		/// 当检测输入有效性
		/// </summary>
		/// <param name="beforeInputContent">在此次输入之前,输入框中的内容</param>
		/// <param name="charIndex">当前输入 char 的索引位置</param>
		/// <param name="addedChar">此次添加的 char</param>
		/// <returns></returns>
		private char OnValidateInput(string beforeInputContent, int charIndex, char addedChar)
		{
			return onValidateInput?.Invoke(beforeInputContent, charIndex, addedChar) ?? addedChar;
		}

		#endregion

		#region OnTouchScreenKeyboardStatusChanged 事件

		/// <summary>
		/// 当屏幕键盘状态发生变化时的事件
		/// </summary>
		[ field : SerializeField ]
		[ field : FoldoutGroup("Event", Order = 11) ]
		public TMP_InputField.TouchScreenKeyboardEvent onTouchScreenKeyboardStatusChanged { get; set; } = new();

		#endregion

		/// <summary>
		/// 激活输入状态
		/// </summary>
		public void ActivateInputField()
		{
			TMPInputField?.ActivateInputField();
		}

		/// <summary>
		/// 停止输入状态
		/// </summary>
		public void DeactivateInputField()
		{
			TMPInputField?.DeactivateInputField();
		}

		protected override void OnAwake()
		{
			base.OnAwake();

			TMPInputField.onValueChanged                     = onValueChange;
			TMPInputField.onEndEdit                          = onEndEdit;
			TMPInputField.onSubmit                           = onSubmit;
			TMPInputField.onSelect                           = onSelect;
			TMPInputField.onDeselect                         = onDeselect;
			TMPInputField.onTouchScreenKeyboardStatusChanged = onTouchScreenKeyboardStatusChanged;

			if (checkValidate)
				TMPInputField.onValidateInput += OnValidateInput;
		}

		protected override void OnDestroy()
		{
			TMPInputField.onValueChanged.RemoveAllListeners();
			TMPInputField.onEndEdit.RemoveAllListeners();
			TMPInputField.onSubmit.RemoveAllListeners();
			TMPInputField.onSelect.RemoveAllListeners();
			TMPInputField.onDeselect.RemoveAllListeners();
			TMPInputField.onTouchScreenKeyboardStatusChanged.RemoveAllListeners();

			TMPInputField.onValidateInput = null;

			base.OnDestroy();
		}
	}
}
