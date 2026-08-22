using TMPro;

using UnityEngine;
using UnityEngine.EventSystems;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 下拉对象
	/// </summary>
	[ RequireComponent(typeof(KToggle)) ]
	public class DropdownItem : UIBehaviour, IPointerEnterHandler, ICancelHandler
	{
		/// <summary>
		/// 下拉对象显示的文字组件
		/// </summary>
		[ SerializeField ]
		private TMP_Text _text;

		/// <summary>
		/// 下拉对象的 RectTransform 组件
		/// </summary>
		[ SerializeField ]
		private RectTransform _rectTransform;

		[ SerializeField ]
		private KToggle toggle;

		/// <summary>
		/// 下拉对象显示的文字组件
		/// </summary>
		public TMP_Text text
		{
			get => _text;
			set => _text = value;
		}

		/// <summary>
		/// 下拉对象被选中时的图片组件
		/// </summary>
		[ field : SerializeField ]
		public RichImage image { get; set; }

		/// <summary>
		/// 下拉对象的 RectTransform 组件
		/// </summary>
		public RectTransform rectTransform => _rectTransform;

		public KToggle Toggle
		{
			get => toggle;
			set => toggle = value;
		}

		protected override void Awake()
		{
			base.Awake();

			_rectTransform = GetComponent<RectTransform>();

			toggle = GetComponent<KToggle>();
		}

		public void OnPointerEnter(PointerEventData eventData) { EventSystem.current.SetSelectedGameObject(gameObject); }

		public void OnCancel(BaseEventData eventData)
		{
			var dropdown = GetComponentInParent<Dropdown>();

			if (dropdown)
				dropdown.Hide();
		}
	}
}
