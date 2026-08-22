using System;

using UnityEditor;

using UnityEngine;

namespace Kiwi.Editor
{
	/// <summary>
	/// 扩展 Transform 编辑器面板
	/// </summary>
	[ CustomEditor(typeof(Transform) , true) ]
	public class TransformEditor : DecoratorEditor
	{
		public TransformEditor() : base("TransformInspector") { }

		private Transform _transform;

		private static bool _otherPropertyFoldOut;

		private static readonly GUIContent ResetPosLabel   = new("重置 Pos");
		private static readonly GUIContent ResetRotLabel   = new("重置 Rotation");
		private static readonly GUIContent ResetScaleLabel = new("重置 Scale");
		private static readonly GUIContent ResetAllLabel   = new("All");
		private static readonly GUIContent RoundingLabel   = new("全部取整");

		private void OnEnable()
		{
			_transform = target as Transform;
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();

			serializedObject.Update();

			EditorGUILayout.Space();

			_otherPropertyFoldOut = EditorGUILayout.Foldout(_otherPropertyFoldOut , GUIContentPreset.OtherProperty);

			if (EditorGUILayout.BeginFadeGroup(_otherPropertyFoldOut ? 1 : 0))
			{
				if (!ReferenceEquals(_transform , null))
				{
					using (new EditorGUI.IndentLevelScope())
					{
						DrawWorldPosition();
						DrawLocalPosition();

						EditorGUILayout.Space();

						DrawWorldEuler();
						DrawRotation();
					}
				}
			}

			EditorGUILayout.EndFadeGroup();

			EditorGUILayout.Space();

			EditorGUILayout.BeginHorizontal();

			ResetButton(Color.cyan, ResetPosLabel, t => t.localPosition = Vector3.zero);
			ResetButton(Color.green, ResetRotLabel, t => t.localEulerAngles = Vector3.zero);
			ResetButton(Color.yellow, ResetScaleLabel, t => t.localScale = Vector3.one);
			ResetButton(Color.red, ResetAllLabel, t =>
			{
				t.localPosition    = Vector3.zero;
				t.localEulerAngles = Vector3.zero;
				t.localScale       = Vector3.one;
			});

			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space();

			Rounding();

			GUI.color = Color.white;

			serializedObject.ApplyModifiedProperties();
		}

		private void DrawWorldPosition()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.WorldPosition , _transform.position);

			if (value != _transform.position)
			{
				Undo.RecordObject(target , "Transform World Position");
				_transform.position = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect() , target , "Transform Copy World Position" ,
			                                   () => PropertyCopyValue.WorldPosition != null ,
			                                   () => PropertyCopyValue.WorldPosition = _transform.position ,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.WorldPosition != null)
					                                   _transform.position = PropertyCopyValue.WorldPosition.Value;
			                                   });
		}

		private void DrawLocalPosition()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.LocalPosition , _transform.localPosition);

			if (value != _transform.localPosition)
			{
				Undo.RecordObject(target , "Transform Local Position");
				_transform.localPosition = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect() , target , "Transform Copy Local Position" ,
			                                   () => PropertyCopyValue.LocalPosition != null ,
			                                   () => PropertyCopyValue.LocalPosition = _transform.localPosition ,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.LocalPosition != null)
					                                   _transform.localPosition = PropertyCopyValue.LocalPosition.Value;
			                                   });
		}

		private void DrawWorldEuler()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.WorldEuler , _transform.eulerAngles);

			if (value != _transform.eulerAngles)
			{
				Undo.RecordObject(target , "Transform Euler");
				_transform.eulerAngles = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect() , target , "Transform Copy Euler" ,
			                                   () => PropertyCopyValue.Euler != null ,
			                                   () => PropertyCopyValue.Euler = _transform.eulerAngles ,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.Euler != null)
					                                   _transform.eulerAngles = PropertyCopyValue.Euler.Value;
			                                   });
		}

		private void DrawRotation()
		{
			var source = _transform.rotation;

			var value = EditorGUILayout.Vector4Field(GUIContentPreset.Rotation , new Vector4(source.x , source.y , source.z , source.w));

			var rotation = new Quaternion(value.x , value.y , value.z , value.w);

			if (rotation != _transform.rotation)
			{
				Undo.RecordObject(target , "Transform Rotation");
				_transform.rotation = rotation;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect() , target , "Transform Copy Rotation" ,
			                                   () => PropertyCopyValue.Rotation != null ,
			                                   () => PropertyCopyValue.Rotation = _transform.rotation ,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.Rotation != null)
					                                   _transform.rotation = PropertyCopyValue.Rotation.Value;
			                                   });
		}

		private void ResetButton(Color color, GUIContent label, Action<Transform> onReset)
		{
			GUI.color = color;

			if (!GUILayout.Button(label)) return;

			if (_transform != null) onReset(_transform);
		}

		private void Rounding()
		{
			GUI.color = new(1 , 0.5f , 0f);

			if (!GUILayout.Button(RoundingLabel)) return;

			if (_transform != null)
			{
				_transform.localPosition    = Vector3Int.RoundToInt(_transform.localPosition);
				_transform.localRotation    = Quaternion.Euler(Vector3Int.RoundToInt(_transform.localEulerAngles));
				_transform.localScale       = Vector3Int.RoundToInt(_transform.localScale);
			}
		}
	}
}
