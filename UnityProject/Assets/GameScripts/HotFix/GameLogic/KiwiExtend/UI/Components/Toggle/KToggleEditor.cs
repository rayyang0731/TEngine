#if UNITY_EDITOR

using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.Kiwi.UI
{
	public partial class KToggle
	{
		protected override void OnValidate()
		{
			base.OnValidate();

			soundHelper ??= new UISoundHelper();

			switch (_toggleType)
			{
				case ToggleType.Native:
					if (toggle != null)
						toggle.toggleTransition = Toggle.ToggleTransition.Fade;

					_images = null;
					_tmps   = null;

					_off = null;
					_on  = null;

					break;

				case ToggleType.SwitchStatue:
				{
					if (toggle != null)
						toggle.toggleTransition = Toggle.ToggleTransition.None;

					_off = null;
					_on  = null;

					var stateNames = new[ ]
					                 {
						                 "OFF" ,
						                 "ON"
					                 };

					_images = transform.GetComponentsInChildren<KImage>(true);

					foreach (var image in _images)
					{
						if (image.StateCount < 2)
						{
							while (image.StateCount < 2)
							{
								image.AddState(new ImageStateData
								               {
									               name              = string.Empty ,
									               spriteName        = string.Empty ,
									               overrideColor     = false ,
									               color             = Color.white ,
									               autoUseNativeSize = false ,
									               overrideSize      = false ,
									               size              = new Vector2(100 , 100)
								               });
							}
						}
						else if (image.StateCount > 2)
						{
							while (image.StateCount > 2)
							{
								image.RemoveState(image.StateCount - 1);
							}
						}

						for (var i = 0 ; i < 2 ; i++)
						{
							if (!image.GetState(i , out var data)) continue;

							var imageStateData = data;
							imageStateData.name = stateNames[i];
							image.ChangeStateData(i , imageStateData);
						}
					}

					_tmps = transform.GetComponentsInChildren<KLabel>(true);

					foreach (var tmp in _tmps)
					{
						if (tmp.StateCount < 2)
						{
							while (tmp.StateCount < 2)
							{
								tmp.AddState(new TMPStateData
								             {
									             name          = string.Empty ,
									             use_i18n      = false ,
									             // tableName     = string.Empty ,
									             // tableID       = string.Empty ,
									             overrideFont  = false ,
									             font          = null ,
									             overrideColor = false ,
									             color         = Color.black
								             });
							}
						}
						else if (tmp.StateCount > 2)
						{
							while (tmp.StateCount > 2)
							{
								tmp.RemoveState(tmp.StateCount - 1);
							}
						}

						for (var i = 0 ; i < 2 ; i++)
						{
							if (!tmp.GetState(i , out var data)) continue;

							var tmpStateData = data;
							tmpStateData.name = stateNames[i];
							tmp.ChangeStateData(i , tmpStateData);
						}
					}

					break;
				}

				case ToggleType.SwitchObjects:
				{
					if (toggle != null)
						toggle.toggleTransition = Toggle.ToggleTransition.None;

					_images = null;
					_tmps   = null;

					if (_off == null || _off.Length < 1)
					{
						var offGos = new List<GameObject>();

						foreach (Transform child in transform)
						{
							if (child.name.ToLower().Contains("off"))
							{
								offGos.Add(child.gameObject);
							}
						}

						if (offGos.Count > 0)
						{
							_off = offGos.ToArray();
						}
						else
						{
							var go = new GameObject("OFF" , typeof(RectTransform));
							go.rectTransform().pivot = rectTransform.pivot;
							go.rectTransform().SetParentAndPos(transform , Vector3.zero);
							go.rectTransform().pivot      = Vector2.one * 0.5f;
							go.rectTransform().localScale = Vector3.one;

							_off = new[ ]
							       {
								       go
							       };
						}
					}

					if (_on == null || _on.Length < 1)
					{
						var onGos = new List<GameObject>();

						foreach (Transform child in transform)
						{
							if (child.name.ToLower().Contains("on"))
							{
								onGos.Add(child.gameObject);
							}
						}

						if (onGos.Count > 0)
						{
							_on = onGos.ToArray();
						}
						else
						{
							var go = new GameObject("ON" , typeof(RectTransform));
							go.rectTransform().pivot = this.rectTransform().pivot;
							go.rectTransform().SetParentAndPos(transform , Vector3.zero);
							go.rectTransform().pivot      = Vector2.one * 0.5f;
							go.rectTransform().localScale = Vector3.one;

							_on = new[ ]
							      {
								      go
							      };
						}
					}

					break;
				}
			}
		}

		protected override void OnReset()
		{
			base.OnReset();

			usePlaySound = true;
			soundHelper  = new UISoundHelper();
		}
	}
}
#endif
