using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TEngine;
using UnityEngine;
using UnityEngine.UI;

public static class SetRawImageExtensions
{
    /// <summary>
    /// 设置图片。
    /// </summary>
    /// <param name="rawImage">UI/RawImage。</param>
    /// <param name="location">资源定位地址。</param>
    /// <param name="setNativeSize">是否使用原始分辨率。</param>
    /// <param name="callback">设置完Texture的回调</param>
    /// <param name="cancellationToken">取消设置资源的Token。</param>
    public static void SetTexture(this RawImage rawImage, string location, bool setNativeSize = false, Action<RawImage> callback = null, CancellationToken cancellationToken = default)
    {
        ResourceExtComponent.Instance.SetAssetByResources<Texture>(SetTextureObject.Create(rawImage, location, setNativeSize, callback, cancellationToken), cancellationToken).Forget();
    }
}
