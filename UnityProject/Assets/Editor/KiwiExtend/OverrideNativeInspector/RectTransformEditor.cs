using System;

using GameLogic.Kiwi;

using UnityEditor;

using UnityEngine;

namespace Kiwi.Editor
{
	/// <summary>
	/// 扩展 RectTransform 编辑器面板
	/// </summary>
	[ CustomEditor(typeof(RectTransform), true) ]
	public class RectTransformEditor : DecoratorEditor
	{
		public RectTransformEditor() : base("RectTransformEditor") { }

		private RectTransform _rectTransform;

		private static bool _otherPropertyFoldOut;

		private static readonly GUIContent ResetPosLabel = new("重置 Pos");
		private static readonly GUIContent ResetRotLabel = new("重置 Rotation");
		private static readonly GUIContent ResetScaleLabel = new("重置 Scale");
		private static readonly GUIContent ResetAllLabel = new("All");
		private static readonly GUIContent RoundingLabel = new("全部取整");

		private void OnEnable()
		{
			_rectTransform = target as RectTransform;
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();

			serializedObject.Update();

			EditorGUILayout.Space();

			_otherPropertyFoldOut = EditorGUILayout.Foldout(_otherPropertyFoldOut, GUIContentPreset.OtherProperty);

			if (EditorGUILayout.BeginFadeGroup(_otherPropertyFoldOut ? 1 : 0))
			{
				if (!ReferenceEquals(_rectTransform, null))
				{
					using (new EditorGUI.IndentLevelScope())
					{
						DrawWorldPosition();
						DrawLocalPosition();

						EditorGUILayout.Space();

						DrawWorldEuler();
						DrawRotation();

						EditorGUILayout.Space();

						DrawAnchoredPosition();
						DrawAnchoredPosition3D();

						EditorGUILayout.Space();

						DrawSize();
						DrawSizeDelta();
					}
				}
			}

			EditorGUILayout.EndFadeGroup();

			EditorGUILayout.Space();

			EditorGUILayout.BeginHorizontal();

			ResetButton(Color.cyan, ResetPosLabel, rect => rect.anchoredPosition3D = Vector3.zero);
			ResetButton(Color.green, ResetRotLabel, rect => rect.localEulerAngles  = Vector3.zero);
			ResetButton(Color.yellow, ResetScaleLabel, rect => rect.localScale     = Vector3.one);

			ResetButton(Color.red, ResetAllLabel, rect =>
			{
				rect.anchoredPosition3D = Vector3.zero;
				rect.localEulerAngles   = Vector3.zero;
				rect.localScale         = Vector3.one;
			});

			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space();

			Rounding();

			GUI.color = Color.white;

			serializedObject.ApplyModifiedProperties();
		}

		private void DrawWorldPosition()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.WorldPosition, _rectTransform.position);

			if (value != _rectTransform.position)
			{
				Undo.RecordObject(target, "RectTransform World Position");
				_rectTransform.position = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy World Position",
			                                   () => PropertyCopyValue.WorldPosition != null,
			                                   () => PropertyCopyValue.WorldPosition = _rectTransform.position,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.WorldPosition != null)
					                                   _rectTransform.position = PropertyCopyValue.WorldPosition.Value;
			                                   });
		}

		private void DrawLocalPosition()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.LocalPosition, _rectTransform.localPosition);

			if (value != _rectTransform.localPosition)
			{
				Undo.RecordObject(target, "RectTransform Local Position");
				_rectTransform.localPosition = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy Local Position",
			                                   () => PropertyCopyValue.LocalPosition != null,
			                                   () => PropertyCopyValue.LocalPosition = _rectTransform.localPosition,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.LocalPosition != null)
					                                   _rectTransform.localPosition = PropertyCopyValue.LocalPosition.Value;
			                                   });
		}

		private void DrawWorldEuler()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.WorldEuler, _rectTransform.eulerAngles);

			if (value != _rectTransform.eulerAngles)
			{
				Undo.RecordObject(target, "RectTransform Euler");
				_rectTransform.eulerAngles = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy Euler",
			                                   () => PropertyCopyValue.Euler != null,
			                                   () => PropertyCopyValue.Euler = _rectTransform.eulerAngles,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.Euler != null)
					                                   _rectTransform.eulerAngles = PropertyCopyValue.Euler.Value;
			                                   });
		}

		private void DrawRotation()
		{
			var source = _rectTransform.rotation;

			var value = EditorGUILayout.Vector4Field(GUIContentPreset.Rotation, new Vector4(source.x, source.y, source.z, source.w));

			var rotation = new Quaternion(value.x, value.y, value.z, value.w);

			if (rotation != _rectTransform.rotation)
			{
				Undo.RecordObject(target, "RectTransform Rotation");
				_rectTransform.rotation = rotation;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy Rotation",
			                                   () => PropertyCopyValue.Rotation != null,
			                                   () => PropertyCopyValue.Rotation = _rectTransform.rotation,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.Rotation != null)
					                                   _rectTransform.rotation = PropertyCopyValue.Rotation.Value;
			                                   });
		}

		private void DrawAnchoredPosition()
		{
			var value = EditorGUILayout.Vector2Field(GUIContentPreset.AnchoredPosition, _rectTransform.anchoredPosition);

			if (value != _rectTransform.anchoredPosition)
			{
				Undo.RecordObject(target, "RectTransform AnchoredPosition");
				_rectTransform.anchoredPosition = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy AnchoredPosition",
			                                   () => PropertyCopyValue.AnchoredPosition != null,
			                                   () => PropertyCopyValue.AnchoredPosition = _rectTransform.anchoredPosition,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.AnchoredPosition != null)
					                                   _rectTransform.anchoredPosition = PropertyCopyValue.AnchoredPosition.Value;
			                                   });
		}

		private void DrawAnchoredPosition3D()
		{
			var value = EditorGUILayout.Vector3Field(GUIContentPreset.AnchoredPosition3D, _rectTransform.anchoredPosition3D);

			if (value != _rectTransform.anchoredPosition3D)
			{
				Undo.RecordObject(target, "RectTransform AnchoredPosition3D");
				_rectTransform.anchoredPosition3D = value;
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy AnchoredPosition3D",
			                                   () => PropertyCopyValue.AnchoredPosition3D != null,
			                                   () => PropertyCopyValue.AnchoredPosition3D = _rectTransform.anchoredPosition3D,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.AnchoredPosition3D != null)
					                                   _rectTransform.anchoredPosition3D = PropertyCopyValue.AnchoredPosition3D.Value;
			                                   });
		}

		private void DrawSize()
		{
			var value = EditorGUILayout.Vector2Field(GUIContentPreset.Size, _rectTransform.GetSize());

			if (value != _rectTransform.GetSize())
			{
				Undo.RecordObject(target, "RectTransform Size");
				_rectTransform.SetSize(value);
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy Size",
			                                   () => PropertyCopyValue.Size != null,
			                                   () => PropertyCopyValue.Size = _rectTransform.GetSize(),
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.Size != null)
					                                   _rectTransform.SetSize(PropertyCopyValue.Size.Value);
			                                   });
		}

		private void DrawSizeDelta()
		{
			var value = EditorGUILayout.Vector2Field(GUIContentPreset.SizeDelta, _rectTransform.sizeDelta);

			if (value != _rectTransform.sizeDelta)
			{
				Undo.RecordObject(target, "RectTransform SizeDelta");
				_rectTransform.SetSizeDelta(value);
			}

			ContextMenuUtility.HandleCopyPaste(GUILayoutUtility.GetLastRect(), target, "RectTransform Copy SizeDelta",
			                                   () => PropertyCopyValue.SizeDelta != null,
			                                   () => PropertyCopyValue.SizeDelta = _rectTransform.sizeDelta,
			                                   () =>
			                                   {
				                                   if (PropertyCopyValue.SizeDelta != null)
					                                   _rectTransform.SetSizeDelta(PropertyCopyValue.SizeDelta.Value);
			                                   });
		}

		private void ResetButton(Color color, GUIContent label, Action<RectTransform> onReset)
		{
			GUI.color = color;

			if (!GUILayout.Button(label)) return;

			if (_rectTransform != null) onReset(_rectTransform);
		}

		private void Rounding()
		{
			GUI.color = new(1, 0.5f, 0f);

			if (!GUILayout.Button(RoundingLabel)) return;

			if (_rectTransform != null)
			{
				var pos = Vector3Int.RoundToInt(_rectTransform.anchoredPosition3D);
				_rectTransform.anchoredPosition3D = pos;
				var size = Vector2Int.RoundToInt(_rectTransform.rect.size);
				_rectTransform.SetSize(size);
			}
		}
	}
}
