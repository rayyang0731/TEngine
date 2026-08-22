using System;
using System.Threading;

using Sirenix.OdinInspector;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	[ RequireComponent(typeof(Image)) ]
	public partial class KImage : UIMultiStateElement<ImageStateData>, IGrayable
	{
		#region Image 属性

		[ SerializeField ]
		[ HideInInspector ]
		private RichImage _image;

		public RichImage image
		{
			get
			{
				if (_image == null)
					_image = GetComponent<RichImage>();

				return _image;
			}
		}

		#endregion

		#region Sprite 属性

		public Sprite sprite
		{
			get => image == null ? null : image.sprite;
			set
			{
				if (image == null) return;
				image.sprite = value;
			}
		}

		#endregion

		#region Color 属性

		public Color color
		{
			get => image == null ? Color.white : image.color;
			set
			{
				if (image == null) return;

				image.color = value;
			}
		}

		#endregion

		/// <summary>
		/// 设置图片。
		/// </summary>
		/// <param name="location">资源定位地址。</param>
		/// <param name="setNativeSize">是否使用原始分辨率。</param>
		/// <param name="callback">设置完Sprite的回调</param>
		/// <param name="cancellationToken">取消设置资源的Token。</param>
		public void SetSprite(string location, bool setNativeSize = false, Action<Image> callback = null, CancellationToken cancellationToken = default)
		{
			image.SetSprite(location, setNativeSize, callback, cancellationToken);
		}

		/// <summary>
		/// 设置子图片。
		/// </summary>
		/// <param name="location">资源定位地址。</param>
		/// <param name="spriteName">子图片名称。</param>
		/// <param name="setNativeSize">是否使用原始分辨率。</param>
		/// <param name="callback">设置完Sprite的回调</param>
		/// <param name="cancellationToken">取消设置资源的Token。</param>
		public void SetSubSprite(string location, string spriteName, bool setNativeSize = false, Action<Image> callback = null, CancellationToken cancellationToken = default)
		{
			image.SetSubSprite(location, spriteName, setNativeSize, callback, cancellationToken);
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

			if (!string.IsNullOrEmpty(data.spriteKey))
			{
				if (Application.isPlaying)
				{
					// 切割子图走 SetSubSprite（location + 子图名），单图走 SetSprite；
					// 尺寸统一由 OnSpriteLoaded 处理，不依赖框架的 setNativeSize 参数
					if (data.isSliceSprite)
					{
						SetSubSprite(data.spriteKey, data.spriteName, callback : _ => OnSpriteLoaded());
					}
					else
					{
						SetSprite(data.spriteKey, callback : _ => OnSpriteLoaded());
					}
				}
				else
				{
#if UNITY_EDITOR
					sprite = data.LoadSprite();
					UnityEditor.EditorUtility.SetDirty(gameObject);
					OnSpriteLoaded();
#endif
				}
			}
			else
			{
				sprite = null;
#if UNITY_EDITOR
				UnityEditor.EditorUtility.SetDirty(gameObject);
#endif
				OnSpriteLoaded();
			}

			return true;

			void OnSpriteLoaded()
			{
				if (data.autoUseNativeSize && image.type is Image.Type.Simple or Image.Type.Filled)
				{
					image.SetNativeSize();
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

			UIEffectHelper.SetGray(image, isGray);
			isGrayState = isGray;
		}

		/// <summary>
		/// 当前图片类型
		/// </summary>
		public int CurrentImageType => (int) image.ImageType;

		/// <summary>
		/// 设置图片类型
		/// </summary>
		/// <param name="imageType">要设置的图片类型<see cref="ImageType"/></param>
		public void SetImageType(int imageType) => SetImageType((ImageType) imageType);

		/// <summary>
		/// 设置图片类型
		/// </summary>
		/// <param name="imageType">要设置的图片类型</param>
		public void SetImageType(ImageType imageType)
		{
			if (image.ImageType != imageType)
				image.ImageType = imageType;
		}

		/// <summary>
		/// 设置翻转类型
		/// </summary>
		/// <param name="flipType">要设置的翻转类型<see cref="FlipType"/></param>
		public void SetFlip(int flipType) => SetFlip((FlipType) flipType);

		/// <summary>
		/// 设置翻转类型
		/// </summary>
		/// <param name="flipType">要设置的翻转类型</param>
		public void SetFlip(FlipType flipType)
		{
			if (image.ImageType != ImageType.Flip)
				return;

			image.FlipType = flipType;
		}

		/// <summary>
		/// 设置镜像类型
		/// </summary>
		/// <param name="mirrorType">要设置的镜像类型<see cref="MirrorType"/></param>
		public void SetMirror(int mirrorType) => SetMirror((MirrorType) mirrorType);

		/// <summary>
		/// 设置镜像类型
		/// </summary>
		/// <param name="mirrorType">要设置的镜像类型</param>
		public void SetMirror(MirrorType mirrorType)
		{
			if (image.ImageType != ImageType.Mirror)
				return;

			image.MirrorType = mirrorType;
		}

		protected override void OnDestroy()
		{
			stateDataStore.Clear();
			stateDataStore = null;

			base.OnDestroy();
		}
	}
}
