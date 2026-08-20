#if UNITY_EDITOR

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	public partial class UIElement
	{
		/// <summary>
		/// 检查有效性
		/// </summary>
		internal virtual bool CheckValidity(ref string error) { return true; }

		/// <summary>
		/// 当类被加载或编辑器面板有值被修改调用
		/// </summary>
		protected override void OnValidate()
		{
			var error = string.Empty;

			if (!CheckValidity(ref error))
				Debug.LogError(error);
		}

		/// <summary>
		/// 重置
		/// </summary>
		protected virtual void OnReset() { }

		protected override void Reset() { OnReset(); }
	}
}
#endif
