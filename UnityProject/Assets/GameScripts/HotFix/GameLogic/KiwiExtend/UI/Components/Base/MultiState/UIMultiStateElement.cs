using System.Collections.Generic;

using Sirenix.OdinInspector;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 拥有多状态的 UIComponent 基类
	/// </summary>
	public abstract partial class UIMultiStateElement< T > : UIElement, IMultiState where T : struct
	{
		#region Private Variables

		/// <summary>
		/// 当前状态
		/// </summary>
		private int _currentState;

		/// <summary>
		/// 全部状态数据
		/// </summary>
		[ SerializeField ]
		[ LabelText("状态数据") ]
		[ PropertySpace ]
		[ ListDrawerSettings(
			ShowIndexLabels = true,
			ListElementLabelName = "name",
			OnTitleBarGUI = "OnStateDataTitleBarGUI",
			OnBeginListElementGUI = "OnStateDataBeginListElementGUI",
			OnEndListElementGUI = "OnStateDataEndListElementGUI",
			CustomRemoveElementFunction = "OnStateDataRemoveElement",
			CustomAddFunction = "OnStateDataAddElement") ]
		[ PropertyOrder(3) ]
		protected List<T> stateDataStore = new List<T>();

		#endregion

		#region Public Properties

		/// <summary>
		/// 默认状态,如果为-1,则为无默认状态
		/// </summary>
		[ field : SerializeField ]
		[ field : HideInInspector ]
		public int DefaultState { get; protected set; } = -1;


		/// <summary>
		/// 本地状态是否受到父物体状态影响
		/// </summary>
		[ field : SerializeField ]
		[ field : LabelText("是否受到父物体状态影响") ]
		[ field : BoxGroup("状态属性", CenterLabel = true) ]
		[ field : PropertyOrder(4) ]
		public bool AffectedByParent { get; set; } = true;

		/// <summary>
		/// 当前状态
		/// </summary>
		[ ShowInInspector ]
		[ HideInEditorMode ]
		[ LabelText("当前状态") ]
		[ PropertyOrder(9) ]
		[ DisableInPlayMode ]
		[ DisplayAsString ]
		public int CurrentState
		{
			get => _currentState;
			protected set => _currentState = Mathf.Clamp(value, -1, stateDataStore.Count - 1);
		}

		/// <summary>
		/// 状态数量
		/// </summary>
		public int StateCount => stateDataStore.Count;

		#endregion

		#region Public Methods

		/// <summary>
		/// 添加状态
		/// </summary>
		/// <param name="data">要添加/插入的状态数据</param>
		/// <param name="insetIndex">新状态要插入的索引,可缺省,默认为-1,状态添加到末尾</param>
		public virtual bool AddState(object data, int insetIndex = -1)
		{
			if (data is T stateData)
			{
				AddState(stateData, insetIndex);

				return true;
			}

			Debug.LogError($"参数 data 的类型错误,必须为{typeof(T).FullName}类型");

			return false;
		}

		/// <summary>
		/// 添加/插入状态
		/// </summary>
		/// <param name="data">要添加/插入的状态数据</param>
		/// <param name="insetIndex">新状态要插入的索引,可缺省,默认为-1,状态添加到末尾</param>
		/// <returns>添加/插入状态是否成功</returns>
		public virtual void AddState(T data, int insetIndex = -1)
		{
			if (insetIndex < 0 || insetIndex >= stateDataStore.Count)
				stateDataStore.Add(data);
			else
				stateDataStore.Insert(insetIndex, data);
		}

		/// <summary>
		/// 移除状态
		/// </summary>
		/// <param name="index">状态索引，可缺省，缺省时移除最后一个状态</param>
		/// <returns>移除状态是否成功</returns>
		public virtual bool RemoveState(int index = -1)
		{
			if (index > stateDataStore.Count - 1)
				return false;

			if (index < 0)
				index = stateDataStore.Count - 1;

			stateDataStore.RemoveAt(index);

			return true;
		}

		/// <summary>
		/// 修改状态
		/// </summary>
		/// <param name="targetState">状态索引</param>
		/// <param name="force">是否强制设置状态索引,可缺省,默认为false</param>
		/// <returns>修改状态是否成功</returns>
		public virtual bool SetState(int targetState, bool force = false)
		{
			if (!force && CurrentState == targetState)
				return false;

			if (targetState < 0 || targetState >= stateDataStore.Count)
				return false;

			CurrentState = targetState;

			return true;
		}

		/// <summary>
		/// 获得状态
		/// </summary>
		/// <param name="index">目标状态索引值</param>
		/// <param name="data">返回状态数据</param>
		/// <returns>如果获取成功返回 true,否则返回 false</returns>
		public virtual bool GetState(int index, out T data)
		{
			if (stateDataStore.Count == 0)
			{
				data = default;

				return false;
			}

			if (index < 0 || index >= stateDataStore.Count)
			{
				data = default(T);

				return false;
			}

			data = stateDataStore[index];

			return true;
		}

		/// <summary>
		/// 修改状态数据
		/// </summary>
		/// <param name="index">目标状态索引值</param>
		/// <param name="data">要修改的状态数据</param>
		/// <returns>修改数据状态是否成功</returns>
		public virtual bool ChangeStateData(int index, object data)
		{
			if (data is T stateData) return ChangeStateData(index, stateData);

#if GAEA_FRAMEWORK_DEBUG
			GDebug.Error("参数 data 的类型错误,必须为", typeof(T).FullName, "类型");
#endif
			return false;
		}

		/// <summary>
		/// 修改状态数据
		/// </summary>
		/// <param name="index">目标状态索引值</param>
		/// <param name="data">要修改的状态数据</param>
		/// <returns>修改数据状态是否成功</returns>
		public virtual bool ChangeStateData(int index, T data)
		{
			if (stateDataStore.Count == 0 || index < 0 || index >= stateDataStore.Count)
				return false;

			stateDataStore[index] = data;

			return true;
		}

		/// <summary>
		/// 清除全部状态
		/// </summary>
		/// <returns>清除状态是否成功</returns>
		public virtual bool ClearState()
		{
			if (stateDataStore == null)
				return false;

			if (stateDataStore.Count == 0)
				return true;

			stateDataStore.Clear();

			return true;
		}

		/// <summary>
		/// 重置为默认状态
		/// </summary>
		/// <returns>重置状态是否成功</returns>
		public virtual bool ResetState()
		{
			if (DefaultState < 0 || stateDataStore == null || stateDataStore.Count == 0)
			{
				CurrentState = DefaultState;

				return false;
			}

			SetState(DefaultState, true);

			return true;
		}

		#endregion

		#region Override Methods

		protected override void OnAwake()
		{
			base.OnAwake();

			ResetState();
		}

		#endregion
	}
}
