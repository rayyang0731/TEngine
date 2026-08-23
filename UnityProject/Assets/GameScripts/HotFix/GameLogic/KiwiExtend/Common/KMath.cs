using System;

namespace GameLogic.Kiwi
{
	/// <summary>
	/// 数学公式库
	/// </summary>
	public static class KMath
	{
		/// <summary>
		/// 比较两个 float 是否近似相等。
		/// <para>不用 Mathf.Approximately:其容差随数值量级缩放且固定,无法自定义。</para>
		/// </summary>
		/// <param name="tolerance">容差,默认 1e-6</param>
		public static bool Approximately(float a, float b, float tolerance = 1e-6f) { return MathF.Abs(a - b) < tolerance; }

		/// <summary>
		/// 是否为奇数
		/// </summary>
		public static bool IsOdd(int num) => (num & 1) == 1;
	}
}
