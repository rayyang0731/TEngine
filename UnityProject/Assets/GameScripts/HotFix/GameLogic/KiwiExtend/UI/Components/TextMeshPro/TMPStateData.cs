using System;
using System.Collections;

using Sirenix.OdinInspector;

using TMPro;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	[ Serializable ]
	public struct TMPStateData
	{
		/// <summary>
		/// 状态名称
		/// </summary>
		[ LabelText("状态名称") ]
		[ LabelWidth(60) ]
		[ HorizontalGroup("Data") ]
		[ VerticalGroup("Data/Label") ]
		[ PropertyTooltip("仅为了在Editor中备注状态名称,代码中无实际调用") ]
		public string name;

		[ LabelText("自定义文本") ]
		[ HorizontalGroup("Data/Label/use_customText") ]
		[ OnValueChanged("OnUseCustomTextChanged") ]
		public bool use_customText;

		[ HideLabel ]
		[ HorizontalGroup("Data/Label/use_customText") ]
		[ ShowIf("use_customText") ]
		public string customText;

		[ LabelText("使用i18n") ]
		[ LabelWidth(60) ]
		[ ToggleGroup("Data/Label/use_i18n", "国际化配置") ]
		[ OnValueChanged("OnUseI18NChanged") ]
		public bool use_i18n;

		/// <summary>
		/// 本地化 Key（对应语言表 Term）
		/// </summary>
		[ LabelText("本地化 Key") ]
		[ ToggleGroup("Data/Label/use_i18n", "国际化配置") ]
		[ ShowIf("use_i18n") ]
		public string i18nTerm;

		[ LabelText("重载字体") ]
		[ LabelWidth(60) ]
		[ HorizontalGroup("Data/Label/Font") ]
		public bool overrideFont;

		/// <summary>
		/// 状态所用图片
		/// </summary>
		[ HideLabel ]
		[ HorizontalGroup("Data/Label/Font") ]
		[ ShowIf("overrideFont") ]
		public TMP_FontAsset font;

		/// <summary>
		/// 是否重载颜色
		/// </summary>
		[ LabelText("重载颜色") ]
		[ LabelWidth(60) ]
		[ HorizontalGroup("Data/Label/Color") ]
		public bool overrideColor;

		/// <summary>
		/// 状态所用颜色
		/// </summary>
		[ HideLabel ]
		[ ShowIf("overrideColor") ]
		[ HorizontalGroup("Data/Label/Color") ]
		[ PropertySpace(0, 20) ]
		public Color color;

#if UNITY_EDITOR
		private void OnUseCustomTextChanged()
		{
			if (use_customText)
				use_i18n = false;
		}

		private void OnUseI18NChanged()
		{
			if (use_i18n)
				use_customText = false;
		}
#endif
	}
}
