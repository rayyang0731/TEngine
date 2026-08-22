using UnityEngine;

namespace GameLogic.Kiwi
{
	/// <summary>
	/// Unity Class 方法扩展类
	/// </summary>
	public static partial class Extend
	{
		/// <summary>
		/// 判断是否为 null
		/// </summary>
		/// <param name="target">被扩展的对象</param>
		/// <returns></returns>
		public static bool IsNull(this object target) => target == null || (target is Object obj && obj == null);

		/// <summary>
		/// 判断对象是否不为 null。
		/// </summary>
		/// <param name="target">被扩展的对象。</param>
		/// <returns>如果对象不为 null 且 UnityEngine.Object 类型的对象未被销毁，则返回 true；否则返回 false。</returns>
		public static bool IsNotNull(this object target) => !target.IsNull();
	}
}
