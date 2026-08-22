#if UNITY_EDITOR

using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	public sealed partial class KButton
	{
		protected override void OnReset()
		{
			base.OnReset();
			usePlaySound   = true;
			useButtonScale = true;
			uiScaleHelper  = new();
			soundHelper    = new();

			GetProperty();

			if (button.image == null)
				button.transition = Selectable.Transition.None;
		}

		#region 获得按钮的可用对象

		[ LabelText("按钮文字") ]
		[ BoxGroup("可用对象", Order = 5) ]
		[ Button("自动获取") ]
		[ GUIColor(0, 1, 0) ]
		[ DisableIf(
			"@(button.image || (button.transition != UnityEngine.UI.Selectable.Transition.ColorTint && button.transition != UnityEngine.UI.Selectable.Transition.SpriteSwap)) && buttonTMP") ]
		private void GetProperty()
		{
			var children = transform.GetComponentsInChildren<RectTransform>();

			foreach (var child in children)
			{
				if (child.GetComponent<KLabel>())
				{
					if (buttonTMP == null)
						buttonTMP = child.GetComponent<KLabel>();
				}
				else if (child.GetComponent<RichImage>())
				{
					if (button.image == null && button.transition is Selectable.Transition.ColorTint or Selectable.Transition.SpriteSwap)
						button.image = child.GetComponent<RichImage>();
				}
			}

			if (_buttonImage == null)
				button.image.TryGetComponent(out _buttonImage);
		}

		#endregion
	}
}
#endif
