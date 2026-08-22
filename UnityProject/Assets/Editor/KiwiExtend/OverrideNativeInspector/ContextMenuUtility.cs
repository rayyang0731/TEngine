using System;

using UnityEditor;

using UnityEngine;

using Object = UnityEngine.Object;

namespace Kiwi.Editor
{
	/// <summary>
	/// 右键菜单工具
	/// </summary>
	public static class ContextMenuUtility
	{
		/// <summary>
		/// 处理右键菜单
		/// </summary>
		/// <param name="position">控件位置</param>
		/// <param name="menuData">菜单数据</param>
		public static void HandleContextMenu(Rect position, params ContextMenuData[ ] menuData)
		{
			if (Event.current.type != EventType.ContextClick || !position.Contains(Event.current.mousePosition))
				return;

			var menu = new GenericMenu();

			foreach (var data in menuData)
				AddMenuItem(menu, data);

			menu.ShowAsContext();
			Event.current.Use();
		}

		/// <summary>
		/// 处理右键菜单（双条目重载，避免 params 数组分配）
		/// </summary>
		/// <param name="position">控件位置</param>
		/// <param name="menuData1">菜单条目一</param>
		/// <param name="menuData2">菜单条目二</param>
		public static void HandleContextMenu(Rect position, ContextMenuData menuData1, ContextMenuData menuData2)
		{
			if (Event.current.type != EventType.ContextClick || !position.Contains(Event.current.mousePosition))
				return;

			var menu = new GenericMenu();

			AddMenuItem(menu, menuData1);
			AddMenuItem(menu, menuData2);

			menu.ShowAsContext();
			Event.current.Use();
		}

		/// <summary>
		/// 处理带复制/粘贴的右键菜单
		/// </summary>
		/// <param name="position">控件位置</param>
		/// <param name="target">粘贴时撤销记录的对象</param>
		/// <param name="undoName">粘贴撤销操作名称</param>
		/// <param name="canPaste">粘贴是否可用</param>
		/// <param name="onCopy">复制回调</param>
		/// <param name="onPaste">粘贴回调</param>
		public static void HandleCopyPaste(Rect position, Object target, string undoName, Func<bool> canPaste, GenericMenu.MenuFunction onCopy, Action onPaste)
		{
			HandleContextMenu(position,
			                  new ContextMenuData()
			                  {
				                  MenuName = GUIContentPreset.Copy,
				                  IsEnable = true,
				                  Callback = onCopy
			                  },
			                  new ContextMenuData()
			                  {
				                  MenuName = GUIContentPreset.Paste,
				                  IsEnable = canPaste(),
				                  Callback = () =>
				                  {
					                  Undo.RecordObject(target, undoName);
					                  onPaste();
				                  }
			                  });
		}

		private static void AddMenuItem(GenericMenu menu, ContextMenuData data)
		{
			if (data.IsEnable)
				menu.AddItem(data.MenuName, false, data.Callback);
			else
				menu.AddDisabledItem(data.MenuName);
		}
	}

	/// <summary>
	/// 右键菜单数据
	/// </summary>
	public class ContextMenuData
	{
		/// <summary>
		/// 菜单名称
		/// </summary>
		public GUIContent MenuName;

		/// <summary>
		/// 菜单事件回调
		/// </summary>
		public GenericMenu.MenuFunction Callback;

		/// <summary>
		/// 是否启用
		/// </summary>
		public bool IsEnable;
	}
}
