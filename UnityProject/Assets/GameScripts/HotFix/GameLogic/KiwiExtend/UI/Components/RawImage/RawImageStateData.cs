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
	public struct RawImageStateData
	{
		/// <summary>
		/// 状态名称
		/// </summary>
		[ LabelText("状态名称") ]
		[ InfoBox("请不要设置 Unity 内置图片" , InfoMessageType.Error , "@IsBuiltinTexture") ]
		public string name;

		/// <summary>
		/// 状态所用图片名称
		/// </summary>
		[ LabelText("名称") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		[ PropertySpace ]
		public string textureName;

		/// <summary>
		/// YooAsset 定位地址（运行时加载用）。
		/// 与收集器 AddressRule 保持一致：项目全盘 AddressByFileName → 存文件名（无扩展名）
		/// </summary>
		[ LabelText("Location") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		[ PropertySpace ]
		public string textureKey;

		/// <summary>
		/// Unity 资产 GUID（仅编辑器使用：Inspector 预览）。
		/// 存 GUID 而非路径，移动资源位置后引用依然有效
		/// </summary>
		[ LabelText("GUID") ]
		[ VerticalGroup("Data/Label") ]
		[ DisplayAsString ]
		[ PropertySpace ]
		public string textureGUID;

#if UNITY_EDITOR
		/// <summary>
		/// 预览图
		/// </summary>
		[ NonSerialized ]
		[ ShowInInspector ]
		[ HideLabel ]
		[ PreviewField ]
		[ HorizontalGroup("Data" , Width = 60) ]
		[ OnInspectorInit("OnTextureInspectorInit") ]
		[ OnValueChanged("OnTextureChanged") ]
		public Texture texture;

		/// <summary>
		/// 是否为 Unity 内置图片（InfoBox 校验用）
		/// </summary>
		private bool IsBuiltinTexture => texture != null
		                              && UnityEditor.AssetDatabase.GetAssetPath(texture).Contains("unity_builtin_extra");

		/// <summary>
		/// 当 Texture 字段初始化时调用
		/// </summary>
		private void OnTextureInspectorInit()
		{
			if (!string.IsNullOrEmpty(textureGUID)) // 内置图没有 GUID，直接跳过
				texture = LoadTexture();
		}

		/// <summary>
		/// 通过 GUID 加载 Texture。
		/// </summary>
		public Texture LoadTexture()
		{
			// GUID 转路径：资源移动位置后 GUID 不变，引用依然有效
			var path = UnityEditor.AssetDatabase.GUIDToAssetPath(textureGUID);
			if (string.IsNullOrEmpty(path)) return null;

			return UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(path);
		}

		/// <summary>
		/// 当 Texture 字段发生改变时调用
		/// </summary>
		private void OnTextureChanged()
		{
			if (texture == null)
			{
				textureName = null;
				textureKey  = null;
				textureGUID = null;

				return;
			}

			textureName = texture.name;

			// 先取资产路径计算各项，再转 GUID 存储（移动位置后 GUID 不变）
			var path    = UnityEditor.AssetDatabase.GetAssetPath(texture);
			textureGUID = UnityEditor.AssetDatabase.AssetPathToGUID(path);

			// 与 YooAsset 收集器的 AddressRule 保持一致：项目全盘 AddressByFileName
			textureKey = Path.GetFileNameWithoutExtension(path);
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
