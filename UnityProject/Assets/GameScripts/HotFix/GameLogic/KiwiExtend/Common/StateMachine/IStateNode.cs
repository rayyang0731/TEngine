namespace GameLogic.Kiwi
{
	/// <summary>
	/// 状态节点接口
	/// </summary>
	public interface IStateNode
	{
		/// <summary>
		/// 创建时调用
		/// </summary>
		/// <param name="machine">所属状态机</param>
		void OnCreate(FiniteStateMachine machine);

		/// <summary>
		/// 进入状态时调用
		/// </summary>
		void OnEnter() { }

		/// <summary>
		/// 状态更新时调用
		/// </summary>
		void OnUpdate() { }

		/// <summary>
		/// 退出状态时调用
		/// </summary>
		void OnExit() { }
	}
}
