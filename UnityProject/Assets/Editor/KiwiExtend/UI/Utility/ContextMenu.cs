using System.Collections.Generic;

using UnityEditor;

using UnityEngine;

namespace Kiwi.Editor.UI
{
	public static class ContextMenu
	{
		private static readonly List<string> Entries = new List<string>();
		private static GenericMenu _genericMenu;

		/// <summary>
		/// 添加菜单项
		/// </summary>
		/// <param name="item">菜单名称</param>
		/// <param name="isChecked"></param>
		/// <param name="callback"></param>
		public static void AddItem(string item, bool isChecked, GenericMenu.MenuFunction callback)
		{
			if (callback != null)
			{
				if (_genericMenu == null)
					_genericMenu = new GenericMenu();
				int count = 0;

				for (int i = 0; i < Entries.Count; ++i)
				{
					string str = Entries[i];
					if (str == item) ++count;
				}

				Entries.Add(item);

				if (count > 0) item += " [" + count + "]";
				_genericMenu.AddItem(new GUIContent(item), isChecked, callback);
			}
			else AddDisabledItem(item);
		}

		static public void AddItemWithArge(string item, bool isChecked, GenericMenu.MenuFunction2 callback, object arge)
		{
			if (callback != null)
			{
				if (_genericMenu == null) _genericMenu = new GenericMenu();
				int count                              = 0;

				for (int i = 0; i < Entries.Count; ++i)
				{
					string str = Entries[i];
					if (str == item) ++count;
				}

				Entries.Add(item);

				if (count > 0) item += " [" + count + "]";
				_genericMenu.AddItem(new GUIContent(item), isChecked, callback, arge);
			}
			else AddDisabledItem(item);
		}

		static public void Show()
		{
			if (_genericMenu != null)
			{
				_genericMenu.ShowAsContext();
				_genericMenu = null;
				Entries.Clear();
			}
		}

		static public void AddSeparator(string path)
		{
			if (_genericMenu == null) _genericMenu = new GenericMenu();

			if (Application.platform != RuntimePlatform.OSXEditor)
				_genericMenu.AddSeparator(path);
		}

		static public void AddDisabledItem(string item)
		{
			if (_genericMenu == null) _genericMenu = new GenericMenu();
			_genericMenu.AddDisabledItem(new GUIContent(item));
		}
	}
}