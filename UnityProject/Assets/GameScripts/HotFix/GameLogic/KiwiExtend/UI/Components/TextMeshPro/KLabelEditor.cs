#if UNITY_EDITOR

using Sirenix.OdinInspector;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	public partial class KLabel
	{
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

			var data = new TMPStateData
			           {
#if UNITY_EDITOR
				           name = $"State {stateDataStore.Count.ToString()}",
#endif
				           use_i18n      = false,
				           i18nTerm      = string.Empty,
				           overrideFont  = false,
				           font          = null,
				           overrideColor = false,
				           color         = Color.black
			           };

			stateDataStore.Add(data);
		}

		internal override bool CheckValidity(ref string msg)
		{
			base.CheckValidity(ref msg);

			return true;
		}

		protected override void OnReset()
		{
			base.OnReset();

			stateDataStore.Clear();
		}

		[ Button("置灰") ]
		[ BoxGroup("Debug", CenterLabel = true, Order = 15) ]
		private void Gray() { SetGray(true); }

		[ Button("取消置灰") ]
		[ BoxGroup("Debug") ]
		private void UnGray() { SetGray(false); }
	}
}
#endif
