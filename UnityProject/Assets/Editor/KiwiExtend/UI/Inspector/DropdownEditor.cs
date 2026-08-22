using GameLogic.Kiwi.UI;

using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;

using UnityEditor;

using UnityEngine;

namespace Kiwi.Editor.UI
{
	[CustomEditor(typeof(Dropdown), true)]
	public class DropdownEditor : OdinEditor
	{
		private SerializedProperty _templateSP;
		private SerializedProperty _captionTextSP;
		private SerializedProperty _captionImageSP;
		private SerializedProperty _noDataObjSP;
		private SerializedProperty _listMaxHeightSP;
		private SerializedProperty _itemTextSP;
		private SerializedProperty _itemImageSP;
		private SerializedProperty _onSelectionChangedSP;
		private SerializedProperty _valueSP;
		private SerializedProperty _alphaFadeSpeedSP;
		private SerializedProperty _optionsSP;

		private SerializedProperty _arrowSP;
		private SerializedProperty _arrowAnimationTypeSP;
		private SerializedProperty _showStateArrowIconSP;
		private SerializedProperty _hideStateArrowIconSP;
		private SerializedProperty _flipTypeSP;
		private SerializedProperty _onPlayArrowAnimationSP;

		protected override void OnEnable()
		{
			base.OnEnable();

			_templateSP           = serializedObject.FindProperty("_template");
			_captionTextSP        = serializedObject.FindProperty("_captionText");
			_captionImageSP       = serializedObject.FindProperty("_captionImage");
			_noDataObjSP          = serializedObject.FindProperty("_noDataObj");
			_listMaxHeightSP      = serializedObject.FindProperty("_listMaxHeight");
			_itemTextSP           = serializedObject.FindProperty("_itemText");
			_itemImageSP          = serializedObject.FindProperty("_itemImage");
			_onSelectionChangedSP = serializedObject.FindProperty("_onValueChanged");
			_valueSP              = serializedObject.FindProperty("_value");
			_alphaFadeSpeedSP     = serializedObject.FindProperty("_alphaFadeSpeed");
			_optionsSP            = serializedObject.FindProperty("_options").FindPropertyRelative("_options");

			_arrowSP                = serializedObject.FindProperty("arrow");
			_arrowAnimationTypeSP   = serializedObject.FindProperty("arrowAnimationType");
			_showStateArrowIconSP   = serializedObject.FindProperty("showStateArrowIcon");
			_hideStateArrowIconSP   = serializedObject.FindProperty("hideStateArrowIcon");
			_flipTypeSP             = serializedObject.FindProperty("arrowFlipType");
			_onPlayArrowAnimationSP = serializedObject.FindProperty("onPlayArrowAnimation");
		}

		private static readonly GUIContent TemplateGUIContent = new GUIContent("模板");
		private static readonly GUIContent ListMaxHeightGUIContent = new GUIContent("最大高度");
		private static readonly GUIContent AlphaFadeSpeedGUIContent = new GUIContent("显隐速度");

		private static readonly GUIContent CaptionTextGUIContent = new GUIContent("文本");
		private static readonly GUIContent CaptionImageGUIContent = new GUIContent("图标");

		private static readonly GUIContent ItemTextGUIContent = new GUIContent("文本");
		private static readonly GUIContent ItemImageGUIContent = new GUIContent("图标");
		private static readonly GUIContent NoDataObjGUIContent = new GUIContent("无数据显示内容");

		private static readonly GUIContent ArrowGUIContent = new GUIContent("箭头对象");
		private static readonly GUIContent ArrowAnimationTypeGUIContent = new GUIContent("动画类型");

		private static readonly GUIContent ValueGUIContent = new GUIContent("当前选项");

		public override void OnInspectorGUI()
		{
			EditorGUILayout.Space();

			serializedObject.Update();
			{
				SirenixEditorGUI.BeginBox("基础数据");
				{
					EditorGUILayout.PropertyField(_templateSP, TemplateGUIContent);

					EditorGUILayout.Space();

					EditorGUILayout.PropertyField(_listMaxHeightSP, ListMaxHeightGUIContent);

					EditorGUILayout.PropertyField(_alphaFadeSpeedSP, AlphaFadeSpeedGUIContent);
					GUIHelper.PushGUIEnabled(true);
					GUI.Label(GUILayoutUtility.GetLastRect().HorizontalPadding(0.0f, 8f), "单位 : 秒", SirenixGUIStyles.RightAlignedGreyMiniLabel);
					GUIHelper.PopGUIEnabled();
				}
				SirenixEditorGUI.EndBox();

				EditorGUILayout.Space();

				SirenixEditorGUI.BeginBox("菜单按钮显示内容");
				{
					EditorGUILayout.PropertyField(_captionTextSP, CaptionTextGUIContent);
					EditorGUILayout.PropertyField(_captionImageSP, CaptionImageGUIContent);
				}
				SirenixEditorGUI.EndBox();

				EditorGUILayout.Space();

				SirenixEditorGUI.BeginBox("选项显示内容");
				{
					EditorGUILayout.PropertyField(_itemTextSP, ItemTextGUIContent);
					EditorGUILayout.PropertyField(_itemImageSP, ItemImageGUIContent);

					EditorGUILayout.Space();

					EditorGUILayout.PropertyField(_noDataObjSP, NoDataObjGUIContent);
				}
				SirenixEditorGUI.EndBox();

				EditorGUILayout.Space();

				SirenixEditorGUI.BeginBox("箭头动画");
				{
					EditorGUILayout.PropertyField(_arrowSP, ArrowGUIContent);

					if (_arrowSP.objectReferenceValue != null)
					{
						EditorGUILayout.PropertyField(_arrowAnimationTypeSP, ArrowAnimationTypeGUIContent);

						switch (_arrowAnimationTypeSP.enumValueIndex)
						{
							case (int) DROPDOWN_ARROW_ANIMATION_TYPE.CHANGE_SPRITE:
								SirenixEditorGUI.BeginBox("Change Sprite");

								EditorGUILayout.PropertyField(_showStateArrowIconSP, new GUIContent("Show"));
								EditorGUILayout.PropertyField(_hideStateArrowIconSP, new GUIContent("Hide"));

								SirenixEditorGUI.EndBox();
								break;
							case (int) DROPDOWN_ARROW_ANIMATION_TYPE.FLIP:
								SirenixEditorGUI.BeginBox("Flip");

								EditorGUILayout.PropertyField(_flipTypeSP, new GUIContent("Show"));

								SirenixEditorGUI.EndBox();
								break;
							case (int) DROPDOWN_ARROW_ANIMATION_TYPE.CUSTOM:
								EditorGUILayout.Space();
								EditorGUILayout.PropertyField(_onPlayArrowAnimationSP);
								break;
						}
					}
				}
				SirenixEditorGUI.EndBox();

				EditorGUILayout.Space();
				
				EditorGUILayout.PropertyField(_optionsSP);

				EditorGUILayout.Space();

				EditorGUILayout.PropertyField(_valueSP, ValueGUIContent);

				EditorGUILayout.Space();

				SirenixEditorGUI.BeginToolbarBox("Events");
				{
					EditorGUILayout.PropertyField(_onSelectionChangedSP);
				}
				SirenixEditorGUI.EndToolbarBox();
			}
			serializedObject.ApplyModifiedProperties();
		}
	}
}