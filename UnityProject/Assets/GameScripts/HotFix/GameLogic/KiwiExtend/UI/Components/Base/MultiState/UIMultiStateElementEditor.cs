#if UNITY_EDITOR

using Sirenix.Utilities.Editor;

using UnityEditor;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	public abstract partial class UIMultiStateElement< T >
	{
		/// <summary>
		/// 最小状态数量
		/// </summary>
		protected const int CONST_MIN_STATE_COUNT = 0;

		/// <summary>
		/// 最大状态数量
		/// </summary>
		protected const int CONST_MAX_STATE_COUNT = 10;

		/// <summary>
		/// 所有状态的名称
		/// </summary>
		protected virtual string[ ] StateNames => new[ ]
		                                          {
			                                          "无"
		                                          };

		protected virtual void OnStateDataTitleBarGUI()
		{
			if (DefaultState >= StateNames.Length)
				DefaultState = -1;

			EditorGUILayout.BeginHorizontal();
			{
				SirenixEditorFields.SegmentedProgressBarField(stateDataStore.Count , CONST_MIN_STATE_COUNT , CONST_MAX_STATE_COUNT);

				EditorGUILayout.LabelField("默认状态" , GUILayout.Width(50));

				var targetState = EditorGUILayout.Popup(DefaultState + 1 , StateNames , GUILayout.Width(80)) - 1;

				if (DefaultState != targetState)
				{
					DefaultState = targetState;
					EditorUtility.SetDirty(this);
				}

				if (DefaultState < 0)
					CurrentState = -1;
			}
			EditorGUILayout.EndHorizontal();
		}

		protected virtual void OnStateDataBeginListElementGUI(int index)
		{
			if (Application.isPlaying && CurrentState == index)
				GUIHelper.PushColor(Color.cyan);
			else
				GUIHelper.PushColor(Color.white);

			var rect = GUIHelper.GetCurrentLayoutRect();
			rect.x    =  rect.x + rect.width - 40;
			rect.y    += 6;
			rect.size =  Vector2.one * 16;
			if (SirenixEditorGUI.IconButton(rect , EditorIcons.MagnifyingGlass , "预览状态效果"))
				SetState(index , true);

			SirenixEditorGUI.BeginIndentedVertical(SirenixGUIStyles.BoxContainer);
		}

		protected virtual void OnStateDataEndListElementGUI(int index)
		{
			SirenixEditorGUI.EndIndentedVertical();

			GUIHelper.PopColor();
		}

		protected virtual void OnStateDataRemoveElement(T data)
		{
			if (stateDataStore.Count <= CONST_MIN_STATE_COUNT)
				return;
			stateDataStore.Remove(data);
		}

		protected virtual void OnStateDataAddElement() { }

		internal override bool CheckValidity(ref string msg)
		{
			base.CheckValidity(ref msg);

			CurrentState = -1;

			return true;
		}

		protected override void OnReset()
		{
			base.OnReset();

			ResetState();
		}

		/// <summary>
		/// 代码加载后,完成初始化,为了 OnValidate 里面设置默认 State 只执行一次.
		/// </summary>
		private bool _initOnLoad;

		protected override void OnValidate()
		{
			base.OnValidate();

			if (!_initOnLoad)
			{
				if (DefaultState != -1)
				{
					if (DefaultState < 0 || DefaultState >= stateDataStore.Count)
						DefaultState = -1;
					else
						SetState(DefaultState , true);
				}

				_initOnLoad = true;
			}
		}
	}
}
#endif
