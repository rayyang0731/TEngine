namespace GameLogic.Kiwi {
	/// <summary>
	/// 唯一标识符生成器
	/// </summary>
	public static class GUIDHelper {
		/// <summary>
		/// 获取一个新的唯一标识符（GUID）。
		/// </summary>
		/// <returns>以标准格式（D）表示的唯一标识符字符串。</returns>
		public static string Get () {
			return System.Guid.NewGuid ().ToString ("D");
		}
	}
}