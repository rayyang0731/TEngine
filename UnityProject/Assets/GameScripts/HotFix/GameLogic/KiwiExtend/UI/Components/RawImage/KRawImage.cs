using System;
using System.Threading;

using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	[ RequireComponent(typeof(RawImage)) ]
	public partial class KRawImage : UIMultiStateElement<RawImageStateData>, IGrayable
	{
		#region RawImage 属性

		[ SerializeField ]
		[ HideInInspector ]
		private RawImage _rawImage;

		public RawImage rawImage
		{
			get
			{
				if (_rawImage == null)
					_rawImage = GetComponent<RawImage>();

				return _rawImage;
			}
		}

		#endregion

		#region Texture 属性

		public Texture texture
		{
			get => rawImage == null ? null : rawImage.texture;
			set
			{
				if (rawImage == null) return;

				rawImage.texture = value;
			}
		}

		#endregion

		#region Color 属性

		public Color color
		{
			get => rawImage == null ? Color.white : rawImage.color;
			set
			{
				if (rawImage == null) return;

				rawImage.color = value;
			}
		}

		#endregion

		/// <summary>
		/// 设置图片。
		/// </summary>
		/// <param name="location">资源定位地址。</param>
		/// <param name="setNativeSize">是否使用原始分辨率。</param>
		/// <param name="callback">设置完Texture的回调</param>
		/// <param name="cancellationToken">取消设置资源的Token。</param>
		public void SetTexture(string location, bool setNativeSize = false, Action<RawImage> callback = null, CancellationToken cancellationToken = default)
		{
			rawImage.SetTexture(location, setNativeSize, callback, cancellationToken);
		}

		/// <summary>
		/// 修改状态
		/// </summary>
		/// <param name="targetState">状态索引</param>
		/// <param name="force">是否强制设置状态索引,可缺省,默认为false</param>
		/// <returns>修改状态是否成功</returns>
		public override bool SetState(int targetState, bool force = false)
		{
			if (!base.SetState(targetState, force))
				return false;

			var data = stateDataStore[targetState];

			if (data.overrideColor)
				color = data.color;

			if (!string.IsNullOrEmpty(data.textureKey))
			{
				if (Application.isPlaying)
				{
					// 走 TEngine 资源模块的缓存池链路，尺寸统一由 OnTextureLoaded 处理
					SetTexture(data.textureKey, callback: _ => OnTextureLoaded());
				}
				else
				{
#if UNITY_EDITOR
					texture = data.LoadTexture();
					UnityEditor.EditorUtility.SetDirty(gameObject);
					OnTextureLoaded();
#endif
				}
			}
			else
			{
				texture = null;
#if UNITY_EDITOR
				UnityEditor.EditorUtility.SetDirty(gameObject);
#endif
				OnTextureLoaded();
			}

			return true;

			void OnTextureLoaded()
			{
				if (data.autoUseNativeSize)
				{
					rawImage.SetNativeSize();
				}
				else if (data.overrideSize)
				{
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, data.size.x);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, data.size.y);
				}
			}
		}

		/// <summary>
		/// 是否可以置灰
		/// </summary>
		[ field : SerializeField ]
		[ field : ShowInInspector ]
		[ field : LabelText("是否可以置灰") ]
		[ field : BoxGroup("状态属性", CenterLabel = true) ]
		public bool CanGray { get; set; } = true;

		/// <summary>
		/// 当前是否是置灰状态
		/// </summary>
		public bool isGrayState { get; private set; }

		/// <summary>
		/// 设置置灰状态
		/// </summary>
		/// <param name="isGray">是否置灰</param>
		public void SetGray(bool isGray)
		{
			if (!CanGray || isGray == isGrayState) return;

			UIEffectHelper.SetGray(rawImage, isGray);
			isGrayState = isGray;
		}

		protected override void OnDestroy()
		{
			stateDataStore.Clear();
			stateDataStore = null;

			base.OnDestroy();
		}
	}
}
