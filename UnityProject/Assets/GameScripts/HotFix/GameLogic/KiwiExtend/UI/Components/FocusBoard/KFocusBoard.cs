using System.Collections.Generic;

using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 聚焦面板组件
	/// </summary>
	public class KFocusBoard : UIElement
	{
		#region Private Variables

		/// <summary>
		/// 当前焦点是否在面板内
		/// </summary>
#if UNITY_EDITOR
		[ ShowInInspector ]
		[ BoxGroup ]
		[ LabelText("当前焦点是否在面板内") ]
		[ ToggleLeft ]
		[ ReadOnly ]
		[ GUIColor("@_focusInBoard ? UnityEngine.Color.green : UnityEngine.Color.red") ]
#endif
		private bool _focusInBoard;

		/// <summary>
		/// 子面板列表 —— 点击这些对象的 RectTransform 范围内也算"在面板内"
		/// </summary>
#if UNITY_EDITOR
		[ ShowInInspector ]
		[ LabelText("子面板列表") ]
#endif
		[ SerializeField ]
		private List<GameObject> _boardOfChildren = new();

		/// <summary>
		/// 聚焦时触发的事件
		/// </summary>
		[ SerializeField ]
		private Button.ButtonClickedEvent _onFocusedEvent = new();

		/// <summary>
		/// 聚焦时触发的事件（外部访问）
		/// </summary>
		public Button.ButtonClickedEvent OnFocusedEvent => _onFocusedEvent;

		/// <summary>
		/// 失焦时触发的事件
		/// </summary>
		[ SerializeField ]
		private Button.ButtonClickedEvent _onUnfocusedEvent = new();

		/// <summary>
		/// 失焦时触发的事件（外部访问）
		/// </summary>
		public Button.ButtonClickedEvent OnUnfocusedEvent => _onUnfocusedEvent;

		/// <summary>
		/// Canvas 渲染相机（ScreenSpaceCamera 模式非 null，Overlay 模式为 null）
		/// </summary>
		private Camera _canvasCamera;

		#endregion

		/// <summary>
		/// 当前焦点是否在面板内（只读）
		/// </summary>
		public bool FocusInBoard => _focusInBoard;

		#region Public Methods

		/// <summary>
		/// 聚焦 —— 触发 OnFocusedEvent，将状态置为聚焦中。
		/// 若已聚焦则不做任何事（避免重复触发回调）。
		/// </summary>
		public void Focus()
		{
			if (!_focusInBoard)
			{
				_onFocusedEvent.Invoke();
				_focusInBoard = true;
			}
		}

		/// <summary>
		/// 失焦 —— 触发 OnUnfocusedEvent，将状态置为非聚焦。
		/// 若已失焦则不做任何事。
		/// </summary>
		public void Unfocus()
		{
			if (_focusInBoard)
			{
				_onUnfocusedEvent.Invoke();
				_focusInBoard = false;
			}
		}

		/// <summary>
		/// 添加子面板。点击该子面板的 RectTransform 范围时不会触发失焦。
		/// </summary>
		/// <param name="child">子面板 GameObject</param>
		public void AddChildBoard(GameObject child)
		{
			if (child == null) return;

			if (!_boardOfChildren.Contains(child))
				_boardOfChildren.Add(child);
		}

		/// <summary>
		/// 添加子面板（Component 重载）
		/// </summary>
		/// <param name="child">子面板上的任意 Component</param>
		public void AddChildBoard(Component child)
		{
			if (child != null) AddChildBoard(child.gameObject);
		}

		/// <summary>
		/// 移除子面板
		/// </summary>
		/// <param name="child">要移除的子面板 GameObject</param>
		public void RemoveChildBoard(GameObject child)
		{
			if (child == null) return;
			_boardOfChildren.Remove(child);
		}

		/// <summary>
		/// 移除子面板（Component 重载）
		/// </summary>
		/// <param name="child">子面板上的任意 Component</param>
		public void RemoveChildBoard(Component child)
		{
			if (child != null) RemoveChildBoard(child.gameObject);
		}

		/// <summary>
		/// 清空所有子面板
		/// </summary>
		public void ClearChildBoard() => _boardOfChildren.Clear();

		#endregion

		#region Unity 生命周期

		protected override void OnAwake()
		{
			base.OnAwake();

			// 根据 Canvas 渲染模式确定相机参数：
			//   ScreenSpaceOverlay → null（屏幕坐标直接匹配）
			//   ScreenSpaceCamera → Canvas 绑定的渲染相机
			var canvas = GetComponentInParent<Canvas>();

			_canvasCamera = canvas != null && canvas.renderMode == RenderMode.ScreenSpaceCamera
				? canvas.worldCamera
				: null;
		}

		protected override void OnEnable()
		{
			base.OnEnable();

			// 默认启用时处于聚焦状态
			_focusInBoard = true;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();

			_onFocusedEvent.RemoveAllListeners();
			_onUnfocusedEvent.RemoveAllListeners();

			_onFocusedEvent   = null;
			_onUnfocusedEvent = null;
		}

		/// <summary>
		/// 每帧检测鼠标点击是否在面板范围内。
		/// 放在 LateUpdate 确保在 UI 事件处理完之后执行。
		/// </summary>
		private void LateUpdate()
		{
			// 已失焦 → 不再检测
			if (!_focusInBoard) return;

			// 本帧的点击位置（屏幕坐标）
			Vector2 mousePos;

#if ENABLE_INPUT_SYSTEM
			// InputSystem：优先鼠标（桌面），无鼠标设备（移动端真机）时回退到触摸屏主触摸
			var mouse = Mouse.current;

			if (mouse != null)
			{
				// 仅在鼠标左键按下的那一帧检测
				if (!mouse.leftButton.wasPressedThisFrame) return;

				mousePos = mouse.position.ReadValue();
			}
			else if (Touchscreen.current is { } touchscreen && touchscreen.primaryTouch.press.wasPressedThisFrame)
			{
				// 手机屏幕点击：取主触摸按下那一帧的位置
				mousePos = touchscreen.primaryTouch.position.ReadValue();
			}
			else
			{
				// 既无鼠标也无触摸（如纯手柄设备）→ 不检测
				return;
			}
#else
			// InputManager（旧版）：仅在鼠标左键按下的那一帧检测
			// 移动端上 Unity 会把第一次触摸模拟为鼠标左键，因此该分支同样覆盖手机点击
			if (!Input.GetMouseButtonDown(0)) return;

			mousePos = Input.mousePosition;
#endif

			// 条件一：点在自身 RectTransform 范围内 → 保持聚焦
			if (rectTransform != null && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePos, _canvasCamera))
				return;

			// 条件二：点在已注册的子面板范围内 → 保持聚焦
			if (_boardOfChildren is {Count: > 0})
			{
				foreach (var child in _boardOfChildren)
				{
					if (child == null) continue;

					var childRect = child.transform as RectTransform;

					if (childRect != null && RectTransformUtility.RectangleContainsScreenPoint(childRect, mousePos, _canvasCamera))
						return;
				}
			}

			// 两个条件都不满足 → 失焦
			Unfocus();
		}

		#endregion
	}
}
