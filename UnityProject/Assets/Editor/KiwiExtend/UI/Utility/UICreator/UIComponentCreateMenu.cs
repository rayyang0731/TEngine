using System;

using GameLogic;
using GameLogic.Kiwi;
using GameLogic.Kiwi.UI;

using TMPro;

using UnityEditor;

using UnityEditorInternal;

using UnityEngine;
using UnityEngine.UI;

using KiwiDropdown = GameLogic.Kiwi.UI.Dropdown;

namespace Kiwi.Editor.UI
{
	/// <summary>
	/// UI 组件创建目录
	/// <para>Hierarchy 右键 → KiwiUI 下创建 KiwiExtend UI 组件</para>
	/// </summary>
	internal static class UIComponentCreateMenu
	{
		private const int CONST_RICH_IMAGE_PRIORITY = 101;
		private const int CONST_IMAGE_PRIORITY = 102;
		private const int CONST_RAW_IMAGE_PRIORITY = 103;
		private const int CONST_TRANSPARENT_GRAPHIC_PRIORITY = 104;
		private const int CONST_LABEL_PRIORITY = 105;

		private const int CONST_BUTTON_PRIORITY = 201;
		private const int CONST_INPUTFIELD_PRIORITY = 202;
		private const int CONST_TOGGLE_PRIORITY = 203;
		private const int CONST_TOGGLE_GROUP_PRIORITY = 204;
		private const int CONST_SLIDER_PRIORITY = 205;
		private const int CONST_DROPDOWN_PRIORITY = 206;
		private const int CONST_FOCUSBOARD_PRIORITY = 207;


		#region 窗体与容器

		/// <summary>
		/// 创建 TEngine UIWindow 窗体对象
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Window", false, -1) ]
		public static void AddWindow(MenuCommand menuCommand)
		{
			var go = CreateUIElement("Window", typeof(Canvas), typeof(GraphicRaycaster), typeof(UIBindComponent));

			var canvas = go.GetComponent<Canvas>();
			canvas.renderMode      = RenderMode.ScreenSpaceOverlay;
			canvas.overrideSorting = true;

			MenuOption.PlaceUIElementRoot(go, menuCommand);

			var rt = go.rectTransform();
			rt.SetFullStretch();
		}

		/// <summary>
		/// 创建 TEngine UIWidget 窗体对象
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Widget", false, 0) ]
		public static void AddWidget(MenuCommand menuCommand)
		{
			var go = CreateUIElement("Widget", typeof(RectTransform), typeof(UIBindComponent));

			var bind = go.GetComponent<UIBindComponent>();
			bind.uiType = "UIWidget";

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		#endregion

		#region 渲染

		/// <summary>
		/// 创建 Rich Image
		/// <para>结构参照 Image.prefab</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Rich Image", false, CONST_RICH_IMAGE_PRIORITY) ]
		public static void AddRichImage(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_krchimg", typeof(RichImage));
			go.rectTransform().SetSize(100, 100);

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Image
		/// <para>结构参照 Image.prefab: RichImage + KImage</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Image", false, CONST_IMAGE_PRIORITY) ]
		public static void AddImage(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_kimg", typeof(RichImage), typeof(KImage));
			go.rectTransform().SetSize(100, 100);

			MoveComponentAbove(go, go.GetComponent<KImage>(), go.GetComponent<RichImage>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Raw Image
		/// <para>结构参照 RawImage.prefab: KRawImage + RawImage</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Raw Image", false, CONST_RAW_IMAGE_PRIORITY) ]
		public static void AddRawImage(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_krimg", typeof(RawImage), typeof(KRawImage));
			go.rectTransform().SetSize(100, 100);

			MoveComponentAbove(go, go.GetComponent<KRawImage>(), go.GetComponent<RawImage>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Transparent Graphic
		/// <para>结构参照 Transparent Graphic.prefab</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Transparent Graphic", false, CONST_TRANSPARENT_GRAPHIC_PRIORITY) ]
		public static void AddTransparentGraphic(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_ktgraph", typeof(TransparentGraphic));
			go.rectTransform().SetSize(100, 100);

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Label
		/// <para>结构参照 Label.prefab: KLabel + TextMeshProUGUI</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Label", false, CONST_LABEL_PRIORITY) ]
		public static void AddLabel(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_klab", typeof(TextMeshProUGUI), typeof(KLabel));
			go.rectTransform().SetSize(200, 50);

			var text = go.GetComponent<TextMeshProUGUI>();
			text.text                = "New Text";
			text.font                = DefaultFont;
			text.fontSize            = 36;
			text.color               = Color.white;
			text.horizontalAlignment = HorizontalAlignmentOptions.Left;
			text.verticalAlignment   = VerticalAlignmentOptions.Middle;
			text.raycastTarget       = false;

			MoveComponentAbove(go, go.GetComponent<KLabel>(), go.GetComponent<TextMeshProUGUI>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		#endregion

		#region 交互控件

		/// <summary>
		/// 创建 Button
		/// <para>结构参照 Button.prefab: 根(KButton + TransparentGraphic + Button), 子 Image(RichImage + KImage), 子 Text(KLabel + TextMeshProUGUI)</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Button", false, CONST_BUTTON_PRIORITY) ]
		public static void AddButton(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_kbtn", typeof(TransparentGraphic), typeof(Button));
			go.rectTransform().SetSize(160, 30);

			var image = CreateChild("Image", go, typeof(RichImage), typeof(KImage));
			image.rectTransform().SetFullStretch();
			var imageGraphic = image.GetComponent<RichImage>();
			imageGraphic.sprite = GetBuiltinSprite("UISprite");
			imageGraphic.type   = Image.Type.Sliced;

			MoveComponentAbove(image, image.GetComponent<KImage>(), image.GetComponent<RichImage>());

			var text = CreateChild("Text", go, typeof(TextMeshProUGUI), typeof(KLabel));
			text.rectTransform().SetFullStretch();
			var tmp = text.GetComponent<TextMeshProUGUI>();
			tmp.text                = "Button";
			tmp.font                = DefaultFont;
			tmp.fontSize            = 24;
			tmp.color               = new Color(0.196f, 0.196f, 0.196f);
			tmp.horizontalAlignment = HorizontalAlignmentOptions.Center;
			tmp.verticalAlignment   = VerticalAlignmentOptions.Middle;
			tmp.raycastTarget       = false;

			MoveComponentAbove(text, text.GetComponent<KLabel>(), text.GetComponent<TextMeshProUGUI>());


			var button = go.GetComponent<Button>();
			button.targetGraphic = imageGraphic;

			go.AddComponent<KButton>();

			// 绑定 KButton 的按钮图片
			BindField(go.GetComponent<KButton>(), "_buttonImage", image.GetComponent<KImage>());

			MoveComponentAbove(go, go.GetComponent<KButton>(), go.GetComponent<TransparentGraphic>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 InputField
		/// <para>结构参照 InputField.prefab: 根(KInputField + Image + TMP_InputField), 子 Text Area(RectMask2D) > Text(KLabel + TMP) / Placeholder(KLabel + TMP + LayoutElement)</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/InputField", false, CONST_INPUTFIELD_PRIORITY) ]
		public static void AddInputField(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_kinput", typeof(Image), typeof(TMP_InputField), typeof(KInputField));
			go.rectTransform().SetSize(160, 30);

			var inputField = go.GetComponent<TMP_InputField>();
			var image      = go.GetComponent<Image>();
			image.sprite = GetBuiltinSprite("InputFieldBackground");
			image.type   = Image.Type.Sliced;

			var textArea = CreateChild("Text Area", go, typeof(RectTransform), typeof(RectMask2D));
			textArea.rectTransform().SetFullStretch();
			textArea.rectTransform().SetAnchoredPosition(0, -0.5f);
			textArea.rectTransform().SetSizeDelta(-20, -13);

			var placeholder = CreateChild("Placeholder", textArea, typeof(TextMeshProUGUI), typeof(KLabel));
			placeholder.rectTransform().SetFullStretch();
			var placeholderTMP = placeholder.GetComponent<TextMeshProUGUI>();
			placeholderTMP.font                = DefaultFont;
			placeholderTMP.fontSize            = 16;
			placeholderTMP.fontStyle           = FontStyles.Italic;
			placeholderTMP.color               = new Color(0.196f, 0.196f, 0.196f, 0.5f);
			placeholderTMP.horizontalAlignment = HorizontalAlignmentOptions.Left;
			placeholderTMP.verticalAlignment   = VerticalAlignmentOptions.Middle;
			placeholderTMP.textWrappingMode    = TextWrappingModes.NoWrap;
			placeholderTMP.text                = "Enter text...";

			MoveComponentAbove(placeholder, placeholder.GetComponent<KLabel>(), placeholder.GetComponent<TextMeshProUGUI>());

			var text = CreateChild("Text", textArea, typeof(TextMeshProUGUI), typeof(KLabel));
			text.rectTransform().SetFullStretch();
			var textTMP = text.GetComponent<TextMeshProUGUI>();
			textTMP.font                = DefaultFont;
			textTMP.fontSize            = 16;
			textTMP.color               = new Color(0.196f, 0.196f, 0.196f);
			textTMP.horizontalAlignment = HorizontalAlignmentOptions.Left;
			textTMP.verticalAlignment   = VerticalAlignmentOptions.Middle;
			textTMP.textWrappingMode    = TextWrappingModes.NoWrap;

			MoveComponentAbove(text, text.GetComponent<KLabel>(), text.GetComponent<TextMeshProUGUI>());

			inputField.textViewport  = textArea.GetComponent<RectTransform>();
			inputField.textComponent = textTMP;
			inputField.placeholder   = placeholderTMP;
			inputField.fontAsset     = DefaultFont;
			inputField.pointSize     = 16;

			MoveComponentAbove(go, go.GetComponent<KInputField>(), go.GetComponent<Image>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Toggle
		/// <para>结构参照 Toggle.prefab: 根(KToggle + Toggle), 子 ToggleBG(RichImage + KImage) > Checkmark(RichImage + KImage), 子 Label(KLabel + TMP)</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Toggle", false, CONST_TOGGLE_PRIORITY) ]
		public static void AddToggle(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_ktgl", typeof(Toggle), typeof(KToggle));
			go.rectTransform().SetSize(300, 100);

			var toggle = go.GetComponent<Toggle>();

			var toggleBG = CreateChild("ToggleBG", go, typeof(RichImage), typeof(KImage));
			toggleBG.rectTransform().SetAnchorPresets(AnchorHorizontal.Center, AnchorVertical.Middle);
			toggleBG.rectTransform().SetAnchoredPosition(-125, 0);
			toggleBG.rectTransform().SetSize(50, 50);
			var toggleBGImage = toggleBG.GetComponent<RichImage>();
			toggleBGImage.sprite = GetBuiltinSprite("UISprite");
			toggleBGImage.type   = Image.Type.Sliced;

			MoveComponentAbove(toggleBG, toggleBG.GetComponent<KImage>(), toggleBG.GetComponent<RichImage>());

			var checkmark = CreateChild("Checkmark", toggleBG, typeof(RichImage), typeof(KImage));
			checkmark.rectTransform().SetFullStretch();
			var checkmarkImage = checkmark.GetComponent<RichImage>();
			checkmarkImage.sprite = GetBuiltinSprite("Checkmark");

			MoveComponentAbove(checkmark, checkmark.GetComponent<KImage>(), checkmark.GetComponent<RichImage>());

			var label = CreateChild("Label", go, typeof(TextMeshProUGUI), typeof(KLabel));
			label.rectTransform().SetStretch(new Vector2(68.5f, 1), new Vector2(-5, -2));
			var tmp = label.GetComponent<TextMeshProUGUI>();
			tmp.font                = DefaultFont;
			tmp.fontSize            = 60;
			tmp.color               = Color.white;
			tmp.horizontalAlignment = HorizontalAlignmentOptions.Left;
			tmp.verticalAlignment   = VerticalAlignmentOptions.Middle;
			tmp.text                = "Toggle";

			MoveComponentAbove(label, label.GetComponent<KLabel>(), label.GetComponent<TextMeshProUGUI>());

			toggle.targetGraphic = toggleBGImage;
			toggle.graphic       = checkmarkImage;
			toggle.isOn          = true;

			MoveComponentAbove(go, go.GetComponent<KToggle>(), go.GetComponent<Toggle>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 ToggleGroup
		/// <para>结构参照 ToggleGroup.prefab: KToggleGroup + ToggleGroup</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/ToggleGroup", false, CONST_TOGGLE_GROUP_PRIORITY) ]
		public static void AddToggleGroup(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_ktglgrp", typeof(ToggleGroup), typeof(KToggleGroup));
			go.rectTransform().SetSize(100, 100);

			MoveComponentAbove(go, go.GetComponent<KToggleGroup>(), go.GetComponent<ToggleGroup>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Slider
		/// <para>结构参照 Slider.prefab: 根(KSlider + Slider), 子 Background / Handle Slide Area > Handle > Label / Fill Area > Fill</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Slider", false, CONST_SLIDER_PRIORITY) ]
		public static void AddSlider(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_kslider", typeof(Slider));
			go.rectTransform().SetSize(200, 50);

			var slider = go.GetComponent<Slider>();

			var background = CreateChild("Background", go, typeof(RichImage), typeof(KImage));
			background.rectTransform().SetAnchorMin(0, 0.25f);
			background.rectTransform().SetAnchorMax(1, 0.75f);
			background.rectTransform().SetPivot(PivotPresets.MiddleCenter);
			background.rectTransform().SetAnchoredPosition(0, 0);
			background.rectTransform().SetSize(200, 25);
			var backgroundImage = background.GetComponent<RichImage>();
			backgroundImage.sprite = GetBuiltinSprite("Background");
			backgroundImage.type   = Image.Type.Sliced;

			MoveComponentAbove(background, background.GetComponent<KImage>(), background.GetComponent<RichImage>());

			var fillArea = CreateChild("Fill Area", go, typeof(RectTransform));
			fillArea.rectTransform().SetAnchorMin(0, 0.25f);
			fillArea.rectTransform().SetAnchorMax(1, 0.75f);
			fillArea.rectTransform().SetPivot(PivotPresets.MiddleCenter);
			fillArea.rectTransform().SetAnchoredPosition(-5, 0);
			fillArea.rectTransform().SetSize(180, 25);

			var fill = CreateChild("Fill", fillArea, typeof(RichImage), typeof(KImage));
			fill.rectTransform().SetAnchorMin(0, 0);
			fill.rectTransform().SetAnchorMax(0, 1);
			fill.rectTransform().SetPivot(PivotPresets.MiddleCenter);
			fill.rectTransform().SetAnchoredPosition(0, 0);
			fill.rectTransform().SetSize(10, 25);
			var fillImage = fill.GetComponent<RichImage>();
			fillImage.sprite        = GetBuiltinSprite("UISprite");
			fillImage.type          = Image.Type.Sliced;
			fillImage.raycastTarget = false;

			MoveComponentAbove(fill, fill.GetComponent<KImage>(), fill.GetComponent<RichImage>());

			var handleSlideArea = CreateChild("Handle Slide Area", go, typeof(RectTransform));
			handleSlideArea.rectTransform().SetFullStretch();
			handleSlideArea.rectTransform().SetSize(180, 50);

			var handle = CreateChild("Handle", handleSlideArea, typeof(RichImage), typeof(KImage));
			handle.rectTransform().SetAnchorMin(0, 0);
			handle.rectTransform().SetAnchorMax(0, 1);
			handle.rectTransform().SetPivot(PivotPresets.MiddleCenter);
			handle.rectTransform().SetAnchoredPosition(0, 0);
			handle.rectTransform().SetSize(50, 50);
			var handleImage = handle.GetComponent<RichImage>();
			handleImage.sprite = GetBuiltinSprite("Knob");

			MoveComponentAbove(handle, handle.GetComponent<KImage>(), handle.GetComponent<RichImage>());

			var text = CreateChild("Text", go, typeof(TextMeshProUGUI), typeof(KLabel));
			text.rectTransform().SetAnchorPresets(AnchorHorizontal.Center, AnchorVertical.Middle);
			text.rectTransform().SetAnchoredPosition(0, 50);
			text.rectTransform().SetSize(200, 50);
			var tmp = text.GetComponent<TextMeshProUGUI>();
			tmp.font                = DefaultFont;
			tmp.fontSize            = 36;
			tmp.color               = Color.white;
			tmp.horizontalAlignment = HorizontalAlignmentOptions.Center;
			tmp.verticalAlignment   = VerticalAlignmentOptions.Middle;
			tmp.raycastTarget       = false;
			tmp.text                = "0%";

			MoveComponentAbove(text, text.GetComponent<KLabel>(), text.GetComponent<TextMeshProUGUI>());

			slider.fillRect      = fill.GetComponent<RectTransform>();
			slider.handleRect    = handle.GetComponent<RectTransform>();
			slider.targetGraphic = backgroundImage;
			slider.direction     = Slider.Direction.LeftToRight;

			go.AddComponent<KSlider>();

			MoveComponentAbove(go, go.GetComponent<KSlider>(), go.GetComponent<Slider>());

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 Dropdown
		/// <para>结构参照 Dropdown.prefab: 根(KiwiDropdown + RichImage), 子 captionText / captionImage / Arrow / Template(ScrollRect + Viewport + Scrollbar + Content > Item)</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/Dropdown", false, CONST_DROPDOWN_PRIORITY) ]
		public static void AddDropdown(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_kdrop", typeof(RichImage), typeof(KiwiDropdown), typeof(KDropdown));
			go.rectTransform().SetSize(300, 70);
			var backgroundImage = go.GetComponent<RichImage>();
			backgroundImage.sprite = GetBuiltinSprite("UISprite");
			backgroundImage.type   = Image.Type.Sliced;

			MoveComponentAbove(go, go.GetComponent<KiwiDropdown>(), go.GetComponent<RichImage>());
			MoveComponentAbove(go, go.GetComponent<KDropdown>(), go.GetComponent<KiwiDropdown>());

			var dropdown = go.GetComponent<KiwiDropdown>();

			// 标题图片
			var captionImage = CreateChild("captionImage", go, typeof(RichImage), typeof(KImage));
			captionImage.rectTransform().SetAnchorPresets(AnchorHorizontal.Left, AnchorVertical.Middle);
			captionImage.rectTransform().SetAnchoredPosition(10, 0);
			captionImage.rectTransform().SetSize(50, 50);
			var captionRichImage = captionImage.GetComponent<RichImage>();
			captionRichImage.raycastTarget = false;

			MoveComponentAbove(captionImage, captionImage.GetComponent<KImage>(), captionImage.GetComponent<RichImage>());

			// 标题文字
			var captionText = CreateChild("captionText", go, typeof(TextMeshProUGUI), typeof(KLabel));
			captionText.rectTransform().SetFullStretch();
			captionText.rectTransform().SetAnchoredPosition(0, 0);
			captionText.rectTransform().SetSize(160f, 70);
			var captionTMP = captionText.GetComponent<TextMeshProUGUI>();
			captionTMP.font                = DefaultFont;
			captionTMP.fontSize            = 36;
			captionTMP.color               = Color.black;
			captionTMP.horizontalAlignment = HorizontalAlignmentOptions.Left;
			captionTMP.verticalAlignment   = VerticalAlignmentOptions.Middle;

			MoveComponentAbove(captionText, captionText.GetComponent<KLabel>(), captionText.GetComponent<TextMeshProUGUI>());

			// 箭头
			var arrow = CreateChild("Arrow", go, typeof(RichImage), typeof(KImage));
			arrow.rectTransform().SetAnchorPresets(AnchorHorizontal.Right, AnchorVertical.Middle);
			arrow.rectTransform().SetAnchoredPosition(-10, 0);
			arrow.rectTransform().SetSize(50, 50);
			var arrowImage = arrow.GetComponent<RichImage>();
			arrowImage.sprite = GetBuiltinSprite("DropdownArrow");
			arrowImage.raycastTarget = false;

			MoveComponentAbove(arrow, arrow.GetComponent<KImage>(), arrow.GetComponent<RichImage>());

			// 模板
			var template = CreateChild("Template", go, typeof(RichImage), typeof(ScrollRect));
			template.rectTransform().SetAnchor(AnchorPresets.HorStretchBottom);
			template.rectTransform().SetPivot(0.5f, 1);
			template.rectTransform().SetAnchoredPosition(0, 2);
			template.rectTransform().SetSizeDelta(0, 100);
			var templateImage = template.GetComponent<RichImage>();
			templateImage.sprite = GetBuiltinSprite("UISprite");
			templateImage.type   = Image.Type.Sliced;

			// 视口
			var viewport = CreateChild("Viewport", template, typeof(RectTransform), typeof(RectMask2D));
			viewport.rectTransform().SetFullStretch();
			viewport.rectTransform().SetSizeDelta(-17, 0);

			// 空数据显示
			var noData = CreateChild("NoData", viewport, typeof(TextMeshProUGUI), typeof(KLabel), typeof(LayoutElement));
			noData.rectTransform().SetAnchor(AnchorPresets.HorStretchTop);
			noData.rectTransform().SetPivot(0.5f, 1);
			noData.rectTransform().SetHeight(80);
			var noDataTMP = noData.GetComponent<TextMeshProUGUI>();
			noDataTMP.font                = DefaultFont;
			noDataTMP.fontSize            = 36;
			noDataTMP.color               = Color.black;
			noDataTMP.horizontalAlignment = HorizontalAlignmentOptions.Center;
			noDataTMP.verticalAlignment   = VerticalAlignmentOptions.Middle;
			noDataTMP.raycastTarget       = false;
			noDataTMP.text                = "No Data";
			var noDataLayout = noData.GetComponent<LayoutElement>();
			noDataLayout.minHeight = 80;

			MoveComponentAbove(noData, noData.GetComponent<KLabel>(), noData.GetComponent<TextMeshProUGUI>());

			// 内容
			var content = CreateChild("Content", viewport, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
			content.rectTransform().SetAnchor(AnchorPresets.HorStretchTop);
			content.rectTransform().SetPivot(0.5f, 1);
			content.rectTransform().SetSizeDelta(0, 80);
			var verticalLayout = content.GetComponent<VerticalLayoutGroup>();
			verticalLayout.childControlHeight = true;
			verticalLayout.childControlWidth  = true;
			verticalLayout.spacing            = 10;
			var contentFitter = content.GetComponent<ContentSizeFitter>();
			contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

			// 模板选项
			var item = CreateChild("Item", content, typeof(Toggle), typeof(KToggle), typeof(LayoutElement));
			item.rectTransform().SetAnchor(AnchorPresets.HorStretchMiddle);
			item.rectTransform().SetSizeDelta(0, 80);
			var itemLayout = item.GetComponent<LayoutElement>();
			itemLayout.minHeight = 80;

			MoveComponentAbove(item, item.GetComponent<KToggle>(), item.GetComponent<Toggle>());

			var itemBackground = CreateChild("Item Background", item, typeof(RichImage));
			itemBackground.rectTransform().SetFullStretch();
			var itemBackgroundImage = itemBackground.GetComponent<RichImage>();

			var itemCheckmark = CreateChild("Item Checkmark", item, typeof(RichImage));
			itemCheckmark.rectTransform().SetAnchor(AnchorPresets.MiddleLeft);
			itemCheckmark.rectTransform().SetPivot(0, 0.5f);
			itemCheckmark.rectTransform().SetSizeDelta(40f, 40f);
			itemCheckmark.rectTransform().SetAnchoredPosition(0, 0);
			var itemCheckmarkImage = itemCheckmark.GetComponent<RichImage>();
			itemCheckmarkImage.sprite = GetBuiltinSprite("Checkmark");
			itemCheckmarkImage.raycastTarget = false;

			var itemImage = CreateChild("Item Image", item, typeof(RichImage));
			itemImage.rectTransform().SetAnchorPresets(AnchorHorizontal.Left, AnchorVertical.Middle);
			itemImage.rectTransform().SetAnchoredPosition(40, 0);
			itemImage.rectTransform().SetSize(50, 50);
			var itemRichImage = itemImage.GetComponent<RichImage>();
			itemRichImage.raycastTarget = false;

			var itemText = CreateChild("Item Text", item, typeof(TextMeshProUGUI));
			itemText.rectTransform().SetFullStretch();
			itemText.rectTransform().SetAnchoredPosition(40, 0);
			itemText.rectTransform().SetSizeDelta(-100, 0);
			var itemTMP = itemText.GetComponent<TextMeshProUGUI>();
			itemTMP.font                = DefaultFont;
			itemTMP.fontSize            = 36;
			itemTMP.color               = Color.black;
			itemTMP.horizontalAlignment = HorizontalAlignmentOptions.Left;
			itemTMP.verticalAlignment   = VerticalAlignmentOptions.Middle;

			var itemToggle = item.GetComponent<Toggle>();
			itemToggle.targetGraphic = itemBackgroundImage;
			itemToggle.graphic       = itemCheckmarkImage;

			// 滚动条
			var scrollbar = CreateChild("Scrollbar", template, typeof(RichImage), typeof(Scrollbar));
			scrollbar.rectTransform().SetAnchorMin(1, 0);
			scrollbar.rectTransform().SetAnchorMax(1, 1);
			scrollbar.rectTransform().SetPivot(1, 1);
			scrollbar.rectTransform().SetSizeDelta(20, 0);
			var scrollbarImage = scrollbar.GetComponent<RichImage>();
			scrollbarImage.sprite = GetBuiltinSprite("Background");
			scrollbarImage.type   = Image.Type.Sliced;

			var slidingArea = CreateChild("Sliding Area", scrollbar, typeof(RectTransform));
			slidingArea.rectTransform().SetFullStretch();
			slidingArea.rectTransform().SetSizeDelta(-20, -20);

			var scrollbarHandle = CreateChild("Handle", slidingArea, typeof(RichImage));
			scrollbarHandle.rectTransform().SetAnchorMin(0, 0);
			scrollbarHandle.rectTransform().SetAnchorMax(0, 0);
			scrollbarHandle.rectTransform().SetSizeDelta(20, 20);
			var scrollbarHandleImage = scrollbarHandle.GetComponent<RichImage>();
			scrollbarHandleImage.sprite = GetBuiltinSprite("UISprite");
			scrollbarHandleImage.type   = Image.Type.Sliced;

			var scrollbarComp = scrollbar.GetComponent<Scrollbar>();
			scrollbarComp.targetGraphic = scrollbarHandleImage;
			scrollbarComp.handleRect    = scrollbarHandle.GetComponent<RectTransform>();
			scrollbarComp.direction     = Scrollbar.Direction.BottomToTop;

			var scrollRect = template.GetComponent<ScrollRect>();
			scrollRect.content                     = content.GetComponent<RectTransform>();
			scrollRect.viewport                    = viewport.GetComponent<RectTransform>();
			scrollRect.verticalScrollbar           = scrollbarComp;
			scrollRect.horizontal                  = false;
			scrollRect.movementType                = ScrollRect.MovementType.Clamped;
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
			scrollRect.verticalScrollbarSpacing    = -3;

			template.SetActive(false);

			// 绑定 Kiwi Dropdown 的私有序列化字段
			var dropdownSerialized = new SerializedObject(dropdown);
			dropdownSerialized.FindProperty("_template").objectReferenceValue     = template.GetComponent<RectTransform>();
			dropdownSerialized.FindProperty("_captionText").objectReferenceValue  = captionTMP;
			dropdownSerialized.FindProperty("_captionImage").objectReferenceValue = captionRichImage;
			dropdownSerialized.FindProperty("_noDataObj").objectReferenceValue    = noData;
			dropdownSerialized.FindProperty("_itemText").objectReferenceValue     = itemTMP;
			dropdownSerialized.FindProperty("_itemImage").objectReferenceValue    = itemRichImage;
			dropdownSerialized.FindProperty("arrow").objectReferenceValue         = arrowImage;
			dropdownSerialized.ApplyModifiedPropertiesWithoutUndo();

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		/// <summary>
		/// 创建 FocusBoard
		/// <para>结构参照 FocusBoard.prefab: KFocusBoard + TransparentGraphic</para>
		/// </summary>
		/// <param name="menuCommand"></param>
		[ MenuItem("GameObject/KiwiUI/FocusBoard", false, CONST_FOCUSBOARD_PRIORITY) ]
		public static void AddFocusBoard(MenuCommand menuCommand)
		{
			var go = CreateUIElement("m_kboard", typeof(KFocusBoard), typeof(TransparentGraphic));
			go.rectTransform().SetSize(400, 300);

			MenuOption.PlaceUIElementRoot(go, menuCommand);
		}

		#endregion

		#region 创建辅助

		/// <summary>
		/// 创建 UI 对象
		/// </summary>
		/// <param name="name">对象名称</param>
		/// <param name="components">要挂载的组件</param>
		/// <returns></returns>
		private static GameObject CreateUIElement(string name, params Type[ ] components)
		{
			var go = new GameObject(name, components);

			Undo.RegisterCreatedObjectUndo(go, $"Create {go.name}");

			return go;
		}

		/// <summary>
		/// 创建子节点
		/// </summary>
		/// <param name="name">节点名称</param>
		/// <param name="parent">父节点</param>
		/// <param name="components">要挂载的组件</param>
		/// <returns></returns>
		private static GameObject CreateChild(string name, GameObject parent, params Type[ ] components)
		{
			var child = new GameObject(name, components);
			child.transform.SetParent(parent.transform, false);

			Undo.RegisterCreatedObjectUndo(child, $"Create {child.name}");

			return child;
		}

		/// <summary>
		/// 绑定组件的私有序列化字段
		/// </summary>
		/// <param name="target">目标组件</param>
		/// <param name="fieldName">字段名称</param>
		/// <param name="value">要绑定的对象</param>
		private static void BindField(UnityEngine.Object target, string fieldName, UnityEngine.Object value)
		{
			var serialized = new SerializedObject(target);
			serialized.FindProperty(fieldName).objectReferenceValue = value;
			serialized.ApplyModifiedPropertiesWithoutUndo();
		}

		/// <summary>
		/// 将组件移动到目标组件上方
		/// <para>Inspector 中的组件显示顺序由 m_Component 序列化数组决定,与 AddComponent 顺序无关时可用此方法调整</para>
		/// </summary>
		/// <param name="go">所属对象</param>
		/// <param name="target">要移动的组件</param>
		/// <param name="reference">目标组件,移动后 target 显示在 reference 上方</param>
		private static void MoveComponentAbove(GameObject go, Component target, Component reference)
		{
			// 运行时组件顺序与 Inspector 显示顺序一致,用运行时数组定位索引
			var components = go.GetComponents<Component>();

			var targetIndex    = Array.IndexOf(components, target);
			var referenceIndex = Array.IndexOf(components, reference);

			if (targetIndex < 0 || referenceIndex < 0 || targetIndex <= referenceIndex)
				return;

			// Inspector 齿轮菜单 Move Up 同款官方 API,逐位向上移动
			for (var i = 0 ; i < targetIndex - referenceIndex ; i++)
				ComponentUtility.MoveComponentUp(target);
		}

		/// <summary>
		/// 获取 UGUI 内置精灵
		/// </summary>
		/// <param name="name">精灵名称</param>
		/// <returns></returns>
		private static Sprite GetBuiltinSprite(string name) => AssetDatabase.GetBuiltinExtraResource<Sprite>($"UI/Skin/{name}.psd");

		/// <summary>
		/// 获取 TMP 默认字体
		/// </summary>
		private static TMP_FontAsset DefaultFont
		{
			get
			{
				if (_defaultFont == null)
					_defaultFont = TMP_Settings.defaultFontAsset;

				return _defaultFont;
			}
		}

		private static TMP_FontAsset _defaultFont;

		#endregion
	}
}
