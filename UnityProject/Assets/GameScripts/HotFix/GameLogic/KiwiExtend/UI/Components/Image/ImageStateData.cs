using System;
using System.IO;

using Sirenix.OdinInspector;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 图片状态数据
	/// </summary>
	[ Serializable ]
	public struct ImageStateData
	{
		/// <summary>
		/// 状态名称
		/// </summary>
		[ LabelText("状态名称") ]
		[ InfoBox("请不要设置 Unity 内置图片" , InfoMessageType.Error , "@IsBuiltinSprite") ]
		public string name;

		/// <summary>
		/// 状态所用图片名称
		/// </summary>
		[ LabelText("名称") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		[ PropertySpace ]
		public string spriteName;

		/// <summary>
		/// YooAsset 定位地址（运行时加载用）。
		/// 与收集器 AddressRule 保持一致：项目全盘 AddressByFileName → 存文件名（无扩展名）
		/// </summary>
		[ LabelText("Location") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		[ PropertySpace ]
		public string spriteKey;

		/// <summary>
		/// Unity 资产 GUID（仅编辑器使用：预览、切割判断）。
		/// 存 GUID 而非路径，移动资源位置后引用依然有效
		/// </summary>
		[ LabelText("GUID") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		[ PropertySpace ]
		public string spriteGUID;

		/// <summary>
		/// 是否为 Multiple 切割图集的子图（编辑器自动判断，运行时决定加载方式）
		/// </summary>
		[ LabelText("是否为切割子图") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		public bool isSliceSprite;

#if UNITY_EDITOR

		/// <summary>
		/// 状态预览图片
		/// </summary>
		[ NonSerialized ]
		[ ShowInInspector ]
		[ HideLabel ]
		[ PreviewField ]
		[ HorizontalGroup("Data" , Width = 60) ]
		[ OnInspectorInit("OnSpriteInspectorInit") ]
		[ OnValueChanged("OnSpriteChanged") ]
		public Sprite sprite;

		/// <summary>
		/// 是否为 Unity 内置图片（InfoBox 校验用）
		/// </summary>
		private bool IsBuiltinSprite => sprite != null
		                             && UnityEditor.AssetDatabase.GetAssetPath(sprite).Contains("unity_builtin_extra");

		/// <summary>
		/// 当 Sprite 字段初始化时调用
		/// </summary>
		private void OnSpriteInspectorInit()
		{
			if (!string.IsNullOrEmpty(spriteGUID)) // 内置图没有 GUID，直接跳过
				sprite = LoadSprite();
		}

		/// <summary>
		/// 通过 GUID 加载 Sprite。
		/// Multiple 切割子图没有独立路径，需从纹理的全部子资源中按子图名匹配
		/// </summary>
		public Sprite LoadSprite()
		{
			// GUID 转路径：资源移动位置后 GUID 不变，引用依然有效
			var path = UnityEditor.AssetDatabase.GUIDToAssetPath(spriteGUID);
			if (string.IsNullOrEmpty(path)) return null;

			if (isSliceSprite)
			{
				var subObjs = UnityEditor.AssetDatabase.LoadAllAssetRepresentationsAtPath(path);

				foreach (var obj in subObjs)
				{
					var sp = obj as Sprite;
					if (sp != null && sp.name == spriteName)
						return sp;
				}

				Debug.LogError($"切割图集中未找到子图 '{spriteName}'：{path}");

				return null;
			}

			return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
		}

		/// <summary>
		/// 当 Sprite 字段发生改变时调用
		/// </summary>
		private void OnSpriteChanged()
		{
			if (sprite == null)
			{
				spriteName    = null;
				spriteKey     = null;
				spriteGUID    = null;
				isSliceSprite = false;

				return;
			}

			spriteName = sprite.name;

			// 先取资产路径计算各项，再转 GUID 存储（移动位置后 GUID 不变）
			var path   = UnityEditor.AssetDatabase.GetAssetPath(sprite);
			spriteGUID = UnityEditor.AssetDatabase.AssetPathToGUID(path);

			// 与 YooAsset 收集器的 AddressRule 保持一致：项目全盘 AddressByFileName
			spriteKey = Path.GetFileNameWithoutExtension(path);

			// 通过源纹理导入器判断是否为 Multiple 切割子图
			isSliceSprite = UnityEditor.AssetImporter.GetAtPath(path) is UnityEditor.TextureImporter importer
			             && importer.spriteImportMode == UnityEditor.SpriteImportMode.Multiple;
		}
#endif

		/// <summary>
		/// 是否重载颜色
		/// </summary>
		[ LabelText("重载颜色") ]
		[ PropertyTooltip("Override color") ]
		[ HorizontalGroup("Color") ]
		[ PropertySpace ]
		public bool overrideColor;

		/// <summary>
		/// 状态所用颜色
		/// </summary>
		[ HideLabel ]
		[ ShowIf("overrideColor") ]
		[ HorizontalGroup("Color") ]
		[ PropertySpace ]
		public Color color;

		/// <summary>
		/// 是否自动设置为图片原大小
		/// </summary>
		[ LabelText("原图大小") ]
		[ PropertyTooltip("Native size") ]
		public bool autoUseNativeSize;

		/// <summary>
		/// 是否重载尺寸
		/// </summary>
		[ LabelText("重载尺寸") ]
		[ PropertyTooltip("Override size") ]
		[ HorizontalGroup("Size") ]
		[ DisableIf("autoUseNativeSize") ]
		public bool overrideSize;

		/// <summary>
		/// Sprite的显示尺寸
		/// </summary>
		[ HideLabel ]
		[ LabelWidth(60) ]
		[ HorizontalGroup("Size") ]
		[ ShowIf("overrideSize") ]
		public Vector2 size;
	}
}
