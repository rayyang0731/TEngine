namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 点击类型
	/// </summary>
	public enum POINTER_TYPE : byte
	{
		/// <summary>
		/// 按下
		/// </summary>
		DOWN,

		/// <summary>
		/// 抬起
		/// </summary>
		UP,

		/// <summary>
		/// 点击
		/// </summary>
		CLICK,

		/// <summary>
		/// 重复响应
		/// </summary>
		REPEAT_RESPONSE,
	}
}