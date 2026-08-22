using Sirenix.OdinInspector;

#if UNITY_EDITOR

namespace GameLogic.Kiwi.UI
{
	public partial class TMP_TypewriterEffect
	{
		[ ResponsiveButtonGroup ]
		[ Button("重播") ]
		[ EnableIf("@EditorApplication.isPlaying && this.isActiveAndEnabled") ]
		[ GUIColor(0 , 1 , 0) ]
		public void Restart()
		{
			OutputText(_textComponent.text);
		}

		[ ResponsiveButtonGroup ]
		[ Button("结束") ]
		[ EnableIf("@EditorApplication.isPlaying && this.isActiveAndEnabled") ]
		[ GUIColor(1 , 0 , 0) ]
		public void Complete()
		{
			CompleteOutput();
		}
	}
}

#endif
