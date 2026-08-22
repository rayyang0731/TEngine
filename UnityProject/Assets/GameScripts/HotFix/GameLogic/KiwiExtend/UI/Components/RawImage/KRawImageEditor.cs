#if UNITY_EDITOR

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	public partial class KRawImage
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
			var data = new RawImageStateData()
			           {
#if UNITY_EDITOR
				           name = $"State {stateDataStore.Count.ToString()}" ,
#endif
				           textureName       = string.Empty ,
				           textureKey        = string.Empty ,
				           textureGUID       = string.Empty ,
				           overrideColor     = false ,
				           color             = Color.white ,
				           autoUseNativeSize = false ,
				           overrideSize      = false ,
				           size              = new Vector2(100 , 100)
			           };
			stateDataStore.Add(data);
		}

		protected override void OnReset()
		{
			base.OnReset();

			stateDataStore.Clear();
		}
	}
}
#endif
