using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.EventSystems;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// UI 元素基类
	/// </summary>
	[ HideMonoScript ]
	[ RequireComponent(typeof(RectTransform)) ]
	[ AddComponentMenu("Kiwi UI/UIElement") ]
	public partial class UIElement : UIBehaviour
	{
		private RectTransform _rectTransform;

		public RectTransform rectTransform
		{
			get
			{
				if (_rectTransform.IsNull())
					_rectTransform = this.rectTransform();

				return _rectTransform;
			}
		}

		protected sealed override void Awake() { OnAwake(); }

		protected virtual void OnAwake() { }

		protected sealed override void Start() => OnStart();

		protected virtual void OnStart() { }
	}
}
