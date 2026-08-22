using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 箭头动画类型
	/// </summary>
	public enum DROPDOWN_ARROW_ANIMATION_TYPE
	{
		/// <summary>
		/// 无效果
		/// </summary>
		[InspectorName("无动画")]
		NONE,

		/// <summary>
		/// 修改 Sprite
		/// </summary>
		[InspectorName("切换图片")]
		CHANGE_SPRITE,

		/// <summary>
		/// 翻转类型
		/// </summary>
		[InspectorName("翻转图片")]
		FLIP,

		/// <summary>
		/// 自定义
		/// </summary>
		[InspectorName("自定义")]
		CUSTOM,
	}
}