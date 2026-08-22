using GameLogic.Kiwi.UI;

using UnityEditor;

using UnityEngine;
using UnityEngine.EventSystems;

namespace Kiwi.Editor.UI
{
	public static class ConvertToAnything
	{
		[ MenuItem("CONTEXT/Image/转换为 TransparentGraphic") ]
		private static void ConvertToTransparentImage(MenuCommand command)
		{
			ConvertTo<TransparentGraphic>(command.context);
		}

		[ MenuItem("CONTEXT/Image/转换为 RichImage") ]
		private static void ConvertToRichImage(MenuCommand command)
		{
			ConvertTo<RichImage>(command.context);
		}

		private static void ConvertTo< T >(Object context) where T : UIBehaviour
		{
			var target = context as MonoBehaviour;
			var so     = new SerializedObject(target);
			so.Update();

			var oldEnable = target.enabled;
			target.enabled = false;

			// Find MonoScript of the specified component.
			foreach (var script in Resources.FindObjectsOfTypeAll<MonoScript>())
			{
				if (script.GetClass() != typeof(T))
					continue;

				// Set 'm_Script' to convert.
				so.FindProperty("m_Script").objectReferenceValue = script;
				so.ApplyModifiedProperties();

				break;
			}

			(so.targetObject as MonoBehaviour).enabled = oldEnable;
		}
	}
}
