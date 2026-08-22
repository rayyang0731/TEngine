using UnityEngine;

namespace GameLogic.Kiwi
{
	/// <summary>
	/// Color 类方法扩展
	/// </summary>
	public static partial class Extend
	{
		/// <summary>
		/// 设置颜色，仅在值不同的情况下更新。
		/// </summary>
		/// <param name="currentValue">当前颜色值</param>
		/// <param name="newValue">要设置的颜色值</param>
		/// <returns>如果设置成功返回 true，否则返回 false</returns>
		public static bool SetValue(ref this Color currentValue, Color newValue)
			=> SetPropertyUtility.SetColor(ref currentValue, newValue);

		/// <summary>
		/// 设置颜色，仅在值不同的情况下更新。
		/// </summary>
		/// <param name="currentValue">当前颜色值</param>
		/// <param name="r">红色色值</param>
		/// <param name="g">绿色色值</param>
		/// <param name="b">蓝色色值</param>
		/// <param name="a">透明度</param>
		/// <returns>如果设置成功返回 true，否则返回 false</returns>
		public static bool SetValue(ref Color currentValue, float r, float g, float b, float a)
			=> SetPropertyUtility.SetColor(ref currentValue, r, g, b, a);
	}
}
