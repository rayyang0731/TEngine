using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace TEngine
{
    [Serializable]
    public class SetTextureObject : ISetAssetObject
    {
#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        private RawImage _rawImage;

#if ODIN_INSPECTOR
        [ShowInInspector]
#endif
        private Texture _texture;

        public Object TargetObject { get; set; }

        public string Location { get; private set; }

        private bool _setNativeSize = false;
        Action<RawImage> _rawImageCallback;

        private CancellationToken _cancellationToken;

        public void SetAsset(Object asset)
        {
            _texture = (Texture)asset;

            if (_cancellationToken.IsCancellationRequested)
                return;

            if (_rawImage != null)
            {
                _rawImage.texture = _texture;
                if (_setNativeSize)
                {
                    _rawImage.SetNativeSize();
                }
                _rawImageCallback?.Invoke(_rawImage);
            }
        }

        public bool IsCanRelease()
        {
            return _rawImage == null || _rawImage.texture == null ||
                   (_texture != null && _rawImage.texture != _texture);
        }

        public void Clear()
        {
            _rawImage = null;
            TargetObject = null;
            Location = null;
            _texture = null;
            _setNativeSize = false;
            _rawImageCallback = null;
            _cancellationToken = default;
        }

        public static SetTextureObject Create(RawImage rawImage, string location, bool setNativeSize = false, Action<RawImage> callback = null, CancellationToken cancellationToken = default)
        {
            SetTextureObject item = MemoryPool.Acquire<SetTextureObject>();
            item._rawImage = rawImage;
            item._setNativeSize = setNativeSize;
            item.Location = location;
            item._cancellationToken = cancellationToken;
            item._rawImageCallback = callback;
            item.TargetObject = rawImage;
            return item;
        }
    }
}
