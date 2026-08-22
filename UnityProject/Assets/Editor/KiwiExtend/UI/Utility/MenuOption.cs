using UnityEditor;
using UnityEditor.SceneManagement;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kiwi.Editor.UI
{
	/// <summary>
	/// 目录选项辅助工具
	/// </summary>
	internal static class MenuOption
	{
		/// <summary>
		/// 获取或创建 Canvas 对象
		/// </summary>
		private static GameObject GetOrCreateCanvasGameObject()
		{
			{
				var selectedGo = Selection.activeGameObject;

				var canvas = (selectedGo != null) ? selectedGo.GetComponentInParent<Canvas>() : null;

				if (IsValidCanvas(canvas))
				{
					Debug.Assert(canvas != null , nameof(canvas) + " != null");

					return canvas.gameObject;
				}
			}

			var canvasArray = StageUtility.GetCurrentStageHandle().FindComponentsOfType<Canvas>();

			foreach (var canvas in canvasArray)
				if (IsValidCanvas(canvas))
					return canvas.gameObject;

			return CreateNewCanvas();
		}

		/// <summary>
		/// 创建新的 Canvas 对象
		/// </summary>
		/// <returns></returns>
		private static GameObject CreateNewCanvas()
		{
			// Root for the UI
			var root = new GameObject("Canvas" , typeof(Canvas))
			           {
				           layer = LayerMask.NameToLayer("UI")
			           };

			var canvas = root.GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceCamera;

			var canvasScale = root.AddComponent<CanvasScaler>();
			canvasScale.uiScaleMode            = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScale.referenceResolution    = new Vector2(1920 , 1080);
			canvasScale.screenMatchMode        = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			canvasScale.matchWidthOrHeight     = 1;
			canvasScale.referencePixelsPerUnit = 100;

			StageUtility.PlaceGameObjectInCurrentStage(root);

			var customScene = false;

			var prefabStage = PrefabStageUtility.GetCurrentPrefabStage();

			if (prefabStage != null)
			{
				root.transform.SetParent(prefabStage.prefabContentsRoot.transform , false);
				customScene = true;
			}

			Undo.RegisterCreatedObjectUndo(root , "Create " + root.name);

			if (!customScene)
				CreateEventSystem(false);

			return root;
		}

		/// <summary>
		/// 创建消息系统
		/// </summary>
		/// <param name="select">是否让编辑器选中这个对象</param>
		/// <param name="parent">父对象</param>
		private static void CreateEventSystem(bool select , GameObject parent = null)
		{
			var stage = parent == null ? StageUtility.GetCurrentStageHandle() : StageUtility.GetStageHandle(parent);

			var eventSystem = stage.FindComponentOfType<EventSystem>();

			if (eventSystem == null)
			{
				var _eventSystem = new GameObject("EventSystem");
				if (parent == null)
					StageUtility.PlaceGameObjectInCurrentStage(_eventSystem);
				else
					GameObjectUtility.SetParentAndAlign(_eventSystem , parent);

				eventSystem = _eventSystem.AddComponent<EventSystem>();
				_eventSystem.AddComponent<StandaloneInputModule>();

				Undo.RegisterCreatedObjectUndo(_eventSystem , "Create " + _eventSystem.name);
			}

			if (select && eventSystem != null)
			{
				Selection.activeGameObject = eventSystem.gameObject;
			}
		}

		/// <summary>
		/// Canvas 是否有效
		/// </summary>
		private static bool IsValidCanvas(Canvas canvas)
		{
			if (canvas == null || !canvas.gameObject.activeInHierarchy)
				return false;

			if (EditorUtility.IsPersistent(canvas) || (canvas.hideFlags & HideFlags.HideInHierarchy) != 0)
				return false;

			if (StageUtility.GetStageHandle(canvas.gameObject) != StageUtility.GetCurrentStageHandle())
				return false;

			return true;
		}

		/// <summary>
		/// 将创建的对象放入UI根节点
		/// </summary>
		/// <param name="element">创建的对象</param>
		/// <param name="menuCommand">当前选中的对象</param>
		internal static void PlaceUIElementRoot(GameObject element , MenuCommand menuCommand)
		{
			var parent = menuCommand.context as GameObject;

			var explicitParentChoice = true;

			if (parent == null)
			{
				parent               = GetOrCreateCanvasGameObject();
				explicitParentChoice = false;

				// 如果在 Prefab 模式下,Canvas 为 [Prefab Mode in Context]
				var prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
				if (prefabStage != null && !prefabStage.IsPartOfPrefabContents(parent))
					parent = prefabStage.prefabContentsRoot;
			}

			if (parent.GetComponentsInParent<Canvas>(true).Length == 0)
			{
				var canvas = CreateNewCanvas();
				Undo.SetTransformParent(canvas.transform , parent.transform , "");
				parent = canvas;
			}

			GameObjectUtility.EnsureUniqueNameForSibling(element);

			SetParentAndAlign(element, parent);
			if (!explicitParentChoice) // not a context click, so center in sceneview
				SetPositionVisibleInSceneView(parent.GetComponent<RectTransform>(), element.GetComponent<RectTransform>());

			// This call ensure any change made to created Objects after they where registered will be part of the Undo.
			Undo.RegisterFullObjectHierarchyUndo(parent == null ? element : parent, "");

			// We have to fix up the undo name since the name of the object was only known after reparenting it.
			Undo.SetCurrentGroupName("Create " + element.name);

			Selection.activeGameObject = element;
		}

		private static void SetParentAndAlign(GameObject child , GameObject parent)
		{
			if (parent == null)
				return;

			Undo.SetTransformParent(child.transform , parent.transform , "");

			var rectTransform = child.transform as RectTransform;

			if (rectTransform)
			{
				rectTransform.anchoredPosition = Vector2.zero;
				var localPosition = rectTransform.localPosition;
				localPosition.z             = 0;
				rectTransform.localPosition = localPosition;
			}
			else
			{
				child.transform.localPosition = Vector3.zero;
			}

			child.transform.localRotation = Quaternion.identity;
			child.transform.localScale    = Vector3.one;

			SetLayerRecursively(child , parent.layer);
		}

		private static void SetLayerRecursively(GameObject go , int layer)
		{
			go.layer = layer;
			var t = go.transform;
			for (var i = 0 ; i < t.childCount ; i++)
				SetLayerRecursively(t.GetChild(i).gameObject , layer);
		}

		/// <summary>
		/// 让对象在SceneView中可见
		/// </summary>
		/// <param name="itemTransform">要对齐的对象</param>
		private static void SetPositionVisibleInSceneView(RectTransform canvasRTransform , RectTransform itemTransform)
		{
			var sceneView = SceneView.lastActiveSceneView;

			if (sceneView == null || sceneView.camera == null)
				return;

			Vector2 localPlanePosition;

			var camera   = sceneView.camera;
			var position = Vector3.zero;

			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRTransform ,
			                                                            new Vector2(camera.pixelWidth / 2 , camera.pixelHeight / 2) , camera , out localPlanePosition))
			{
				// Adjust for canvas pivot
				localPlanePosition.x += canvasRTransform.sizeDelta.x * canvasRTransform.pivot.x;
				localPlanePosition.y += canvasRTransform.sizeDelta.y * canvasRTransform.pivot.y;

				localPlanePosition.x = Mathf.Clamp(localPlanePosition.x , 0 , canvasRTransform.sizeDelta.x);
				localPlanePosition.y = Mathf.Clamp(localPlanePosition.y , 0 , canvasRTransform.sizeDelta.y);

				// Adjust for anchoring
				position.x = localPlanePosition.x - canvasRTransform.sizeDelta.x * itemTransform.anchorMin.x;
				position.y = localPlanePosition.y - canvasRTransform.sizeDelta.y * itemTransform.anchorMin.y;

				Vector3 minLocalPosition;
				minLocalPosition.x = canvasRTransform.sizeDelta.x * (0 - canvasRTransform.pivot.x) + itemTransform.sizeDelta.x * itemTransform.pivot.x;
				minLocalPosition.y = canvasRTransform.sizeDelta.y * (0 - canvasRTransform.pivot.y) + itemTransform.sizeDelta.y * itemTransform.pivot.y;

				Vector3 maxLocalPosition;
				maxLocalPosition.x = canvasRTransform.sizeDelta.x * (1 - canvasRTransform.pivot.x) - itemTransform.sizeDelta.x * itemTransform.pivot.x;
				maxLocalPosition.y = canvasRTransform.sizeDelta.y * (1 - canvasRTransform.pivot.y) - itemTransform.sizeDelta.y * itemTransform.pivot.y;

				position.x = Mathf.Clamp(position.x , minLocalPosition.x , maxLocalPosition.x);
				position.y = Mathf.Clamp(position.y , minLocalPosition.y , maxLocalPosition.y);
			}

			itemTransform.anchoredPosition = position;
			itemTransform.localRotation    = Quaternion.identity;
			itemTransform.localScale       = Vector3.one;
		}
	}
}
