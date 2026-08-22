#if UNITY_EDITOR

using Sirenix.OdinInspector;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	public partial class KImage
	{
		/// <summary>
		/// 当前全部状态的名字
		/// </summary>
		protected override string[ ] StateNames
		{
			get
			{
				var values = new string[ stateDataStore.Count + 1 ];
				values[0] = "无";
				for (var i = 1 ; i < values.Length ; i++)
					values[i] = $"{(i - 1).ToString()} : {stateDataStore[i - 1].name}";

				return values;
			}
		}

		protected override void OnStateDataAddElement()
		{
			if (stateDataStore.Count >= CONST_MAX_STATE_COUNT)
				return;
			var data = new ImageStateData
			           {
				           name              = $"State {stateDataStore.Count.ToString()}" ,
				           spriteName        = string.Empty ,
				           overrideColor     = false ,
				           color             = Color.white ,
				           autoUseNativeSize = false ,
				           overrideSize      = false ,
				           size              = new(100 , 100)
			           };
			stateDataStore.Add(data);
		}

		protected override void OnReset()
		{
			base.OnReset();

			stateDataStore.Clear();
		}

		[ Button("置灰") ,
		  BoxGroup("Debug" , CenterLabel = true , Order = 15) ]
		private void Gray() { SetGray(true); }

		[ Button("取消置灰") ,
		  BoxGroup("Debug") ]
		private void UnGray() { SetGray(false); }
	}
}
#endif
