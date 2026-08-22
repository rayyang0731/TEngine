namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 可灰态接口
	/// </summary>
	public interface IGrayable
	{
		bool isGrayState { get; }
		void SetGray(bool isGray);
	}
}