using System.Text;

using Sirenix.OdinInspector;

using TEngine.Localization;

using TMPro;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// UI文本代理脚本
	/// </summary>
	[ RequireComponent(typeof(TextMeshProUGUI)) ]
	public partial class KLabel : UIMultiStateElement<TMPStateData>, IGrayable
	{
		#region TextMeshPro 属性

		[ SerializeField ]
		[ HideInInspector ]
		private TextMeshProUGUI _textMeshPro;

		/// <summary>
		/// TMP 组件对象
		/// </summary>
		public TextMeshProUGUI textMeshPro
		{
			get
			{
				if (_textMeshPro == null)
					_textMeshPro = GetComponent<TextMeshProUGUI>();

				return _textMeshPro;
			}
		}

		#endregion

		#region Text 属性

		private string _originText;

		/// <summary>
		/// TMP 组件对象
		/// </summary>
		public string text
		{
			get => _originText;
			set
			{
				if (textMeshPro == null)
					return;

				_originText      = value;
				textMeshPro.text = value;
			}
		}

		#endregion

		#region SpriteText 属性

		public string spriteText
		{
			get => _originText;
			set
			{
				_originText = value;

				if (textMeshPro == null)
					return;

				var sb = new StringBuilder();

				for (var i = 0 ; i < value.Length ; i++)
					sb.AppendFormat("<sprite name=\"{0}\">", value.Substring(i, 1));

				textMeshPro.text = sb.ToString();
			}
		}

		#endregion

		#region Color 属性

		public Color color
		{
			get => textMeshPro == null ? Color.white : textMeshPro.color;
			set
			{
				if (textMeshPro == null) return;

				textMeshPro.color = value;
			}
		}

		#endregion

		#region 置灰属性

		/// <summary>
		/// 置灰之前的颜色
		/// </summary>
		private Color _lastColor;

		/// <summary>
		/// 置灰时的颜色
		/// </summary>
		private Color _grayColor;

		/// <summary>
		/// 是否可以置灰
		/// </summary>
		[ field : SerializeField ]
		[ field : ShowInInspector ]
		[ field : LabelText("是否可以置灰") ]
		[ field : BoxGroup("状态属性", CenterLabel = true) ]
		public bool CanGray { get; set; } = true;

		#endregion

		/// <summary>
		/// 修改状态
		/// </summary>
		/// <param name="targetState">状态索引</param>
		/// <param name="force">是否强制设置状态索引,可缺省,默认为false</param>
		/// <returns>修改状态是否成功</returns>
		public override bool SetState(int targetState, bool force = false)
		{
			if (!base.SetState(targetState, force))
				return false;

			var data = stateDataStore[targetState];

			if (data.use_i18n)
			{
				// 编辑器与运行时统一取词：
				// 编辑器下 LocalizationManager 会通过 GetEditorAsset 直接加载
				// Assets/Editor/I2Localization/I2Languages.asset，无需进入 Play 模式
				RefreshI18NText();
#if UNITY_EDITOR
				if (!Application.isPlaying)
					UnityEditor.EditorUtility.SetDirty(gameObject);
#endif
			}
			else if (data.use_customText)
			{
				text = data.customText;
#if UNITY_EDITOR
				if (!Application.isPlaying)
					UnityEditor.EditorUtility.SetDirty(gameObject);
#endif
			}

			if (data.overrideFont)
				textMeshPro.font = data.font;

			if (data.overrideColor)
				color = data.color;

			return true;
		}

		/// <summary>
		/// 当前是否是置灰状态
		/// </summary>
		public bool isGrayState { get; private set; }

		/// <summary>
		/// 设置置灰状态
		/// </summary>
		/// <param name="isGray">是否置灰</param>
		public void SetGray(bool isGray)
		{
			if (!CanGray) return;

			if (isGray)
			{
				if (isGrayState) return;

				_lastColor   = color;
				_grayColor.r = _grayColor.g = _grayColor.b = color.grayscale;
				_grayColor.a = color.a;
				color        = _grayColor;

				isGrayState = true;
			}
			else
			{
				if (!isGrayState) return;

				color = _lastColor;

				isGrayState = false;
			}
		}

		/// <summary>
		/// 刷新本地化文字显示（SetState 与语言切换事件共用）
		/// </summary>
		private void RefreshI18NText()
		{
			// 无状态或当前状态未启用本地化时跳过
			if (CurrentState < 0) return;

			var curStateData = stateDataStore[CurrentState];

			if (!curStateData.use_i18n) return;

			var value = LocalizationManager.GetTermTranslation(curStateData.i18nTerm);

			if (string.IsNullOrEmpty(value))
			{
				Debug.LogWarning($"获取本地化文字失败, Term : {curStateData.i18nTerm}");

				return;
			}

			text = value;
		}

		protected override void OnEnable()
		{
			base.OnEnable();

			// 语言切换时刷新本地化文本
			LocalizationManager.OnLocalizeEvent += RefreshI18NText;
		}

		protected override void OnDisable()
		{
			base.OnDisable();

			LocalizationManager.OnLocalizeEvent -= RefreshI18NText;
		}

		protected override void OnAwake()
		{
			base.OnAwake();

			// 记录 TMP 组件上的初始文本（原实现 _originText = text 恒为 null）
			_originText = textMeshPro.text;
			_lastColor  = color;
		}
	}
}
