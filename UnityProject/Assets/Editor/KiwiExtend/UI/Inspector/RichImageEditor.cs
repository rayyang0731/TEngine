using GameLogic.Kiwi.UI;


using UnityEditor;
using UnityEditor.UI;

using UnityEngine;

namespace Kiwi.Editor.UI
{
	[ CustomEditor(typeof(RichImage)) ]
	public class RichImageEditor : ImageEditor
	{
		private SerializedProperty _imageTypeProperty;
		private SerializedProperty _flapTypeProperty;
		private SerializedProperty _mirrorTypeProperty;

		private readonly GUIContent _imageTypeContent = new("图片类型");
		private readonly GUIContent _flapTypeContent = new("翻转类型");
		private readonly GUIContent _mirrorTypeContent = new("镜像类型");

		protected override void OnEnable()
		{
			base.OnEnable();

			_imageTypeProperty  = serializedObject.FindProperty("imageType");
			_flapTypeProperty   = serializedObject.FindProperty("flipType");
			_mirrorTypeProperty = serializedObject.FindProperty("mirrorType");
		}

		protected override void OnDisable()
		{
			base.OnDisable();

			_imageTypeProperty  = null;
			_flapTypeProperty   = null;
			_mirrorTypeProperty = null;
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			EditorGUILayout.PropertyField(_imageTypeProperty, _imageTypeContent);

			using (new EditorGUI.IndentLevelScope())
			{
				switch (_imageTypeProperty.enumValueIndex)
				{
					case (int) ImageType.Flip:
						EditorGUILayout.PropertyField(_flapTypeProperty, _flapTypeContent);

						break;

					case (int) ImageType.Mirror:
						EditorGUILayout.PropertyField(_mirrorTypeProperty, _mirrorTypeContent);

						break;
				}
			}

			serializedObject.ApplyModifiedProperties();

			base.OnInspectorGUI();
		}
	}
}
