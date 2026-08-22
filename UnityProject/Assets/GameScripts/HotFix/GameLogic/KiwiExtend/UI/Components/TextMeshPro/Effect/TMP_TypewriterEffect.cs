using System;
using System.Collections;

using Sirenix.OdinInspector;

using TMPro;

using UnityEngine;

namespace GameLogic.Kiwi.UI
{
	/// <summary>
	/// 打字机效果状态。
	/// </summary>
	public enum TypewriterState
	{
		/// <summary>
		/// 已完成输出。
		/// </summary>
		[ InspectorName("已完成输出") ]
		Completed,

		/// <summary>
		/// 正在输出。
		/// </summary>
		[ InspectorName("正在输出") ]
		Outputting,

		/// <summary>
		/// 输出被中断。
		/// </summary>
		[ InspectorName("输出被中断") ]
		Interrupted
	}

	/// <summary>
	/// 用于TextMeshPro的打字机效果组件。
	/// <para>已知问题：</para>
	/// <para>  1. FadeRange大于0时，会强制将可见字符的透明度设为完全不透明。要修复此问题，需要在开始输出字符前记录所有字符的原始透明度，并在执行字符淡化时代入记录的原始透明度进行计算。</para>
	/// <para>  2. 带有删除线、下划线、背景色等效果的文本不能正常显示。</para>
	/// <para>  3. 输出字符的过程中改变TextMeshPro组件的RectTransform参数，会导致文本显示异常。</para>
	/// </summary>
	[ RequireComponent(typeof(TMP_Text)) ]
	public partial class TMP_TypewriterEffect : MonoBehaviour
	{
		/// <summary>
		/// 字符输出速度（字数/秒）。
		/// </summary>
		public byte OutputSpeed
		{
			get => _outputSpeed;
			set
			{
				_outputSpeed = value;
				CompleteOutput();
			}
		}

		/// <summary>
		/// 字符淡化范围（字数）。
		/// </summary>
		public byte FadeRange
		{
			get => _fadeRange;
			set
			{
				_fadeRange = value;
				CompleteOutput();
			}
		}

		/// <summary>
		/// 打字机效果状态。
		/// </summary>
		[ ShowInInspector ]
		[ ReadOnly ]
		[ LabelText("当前状态") ]
		public TypewriterState State { get; private set; } = TypewriterState.Completed;

		[ Range(1, 255) ]
		[ SerializeField ]
		[ LabelText("输出速度") ]
		[ SuffixLabel("字数/秒", Overlay = false) ]
		private byte _outputSpeed = 20;

		[ Range(0, 50) ]
		[ SerializeField ]
		[ LabelText("字符淡化范围") ]
		[ SuffixLabel("字数", Overlay = false) ]
		private byte _fadeRange = 10;

		/// <summary>
		/// TextMeshPro组件。
		/// </summary>
		private TMP_Text _textComponent;

		/// <summary>
		/// 用于输出字符的协程。
		/// </summary>
		private Coroutine _outputCoroutine;

		/// <summary>
		/// 字符输出结束时的回调。
		/// </summary>
		private Action<TypewriterState> _outputEndCallback;


		/// <summary>
		/// 输出文字。
		/// </summary>
		/// <param name="text"></param>
		/// <param name="onOutputEnd"></param>
		public void OutputText(string text, Action<TypewriterState> onOutputEnd = null)
		{
			// 如果当前正在执行字符输出，将其中断
			if (State == TypewriterState.Outputting)
			{
				StopCoroutine(_outputCoroutine);

				State = TypewriterState.Interrupted;
				OnOutputEnd(false);
			}

			_textComponent.text = text;
			_outputEndCallback  = onOutputEnd;

			// 如果对象未激活，直接完成输出
			if (!isActiveAndEnabled)
			{
				State = TypewriterState.Completed;
				OnOutputEnd(true);

				return;
			}

			// 开始新的字符输出协程
			if (FadeRange > 0)
			{
				_outputCoroutine = StartCoroutine(OutputCharactersFading());
			}
			else
			{
				_outputCoroutine = StartCoroutine(OutputCharactersNoFading());
			}
		}

		/// <summary>
		/// 完成正在进行的打字机效果，将所有文字显示出来。
		/// </summary>
		public void CompleteOutput()
		{
			if (State == TypewriterState.Outputting)
			{
				State = TypewriterState.Completed;
				StopCoroutine(_outputCoroutine);
				OnOutputEnd(true);
			}
		}


		private void OnValidate()
		{
			if (State == TypewriterState.Outputting)
			{
				OutputText(_textComponent.text);
			}
		}

		private void Awake()
		{
			_textComponent = GetComponent<TMP_Text>();
		}

		private void OnDisable()
		{
			// 中断输出
			if (State == TypewriterState.Outputting)
			{
				State = TypewriterState.Interrupted;
				StopCoroutine(_outputCoroutine);
				OnOutputEnd(true);
			}
		}

		/// <summary>
		/// 以不带淡入效果输出字符的协程。
		/// </summary>
		/// <param name="skipFirstCharacter"></param>
		/// <returns></returns>
		private IEnumerator OutputCharactersNoFading(bool skipFirstCharacter = true)
		{
			State = TypewriterState.Outputting;

			// 先隐藏所有字符
			_textComponent.maxVisibleCharacters = skipFirstCharacter ? 1 : 0;
			_textComponent.ForceMeshUpdate();

			// 按时间逐个显示字符
			var timer    = 0f;
			var interval = 1.0f / OutputSpeed;
			var textInfo = _textComponent.textInfo;

			while (_textComponent.maxVisibleCharacters < textInfo.characterCount)
			{
				timer += Time.deltaTime;

				if (timer >= interval)
				{
					timer = 0;
					_textComponent.maxVisibleCharacters++;
				}

				yield return null;
			}

			// 输出过程结束
			State = TypewriterState.Completed;
			OnOutputEnd(false);
		}

		/// <summary>
		/// 以带有淡入效果输出字符的协程。
		/// </summary>
		/// <returns></returns>
		private IEnumerator OutputCharactersFading()
		{
			State = TypewriterState.Outputting;

			// 确保字符处于可见状态
			var textInfo = _textComponent.textInfo;
			_textComponent.maxVisibleCharacters = textInfo.characterCount;
			_textComponent.ForceMeshUpdate();

			// 没有字符时，直接结束输出
			if (textInfo.characterCount == 0)
			{
				State = TypewriterState.Completed;
				OnOutputEnd(false);

				yield break;
			}

			// 先将所有字符设置到透明状态
			for (int i = 0 ; i < textInfo.characterCount ; i++)
			{
				SetCharacterAlpha(i, 0);
			}

			// 按时间逐渐显示字符
			var timer              = 0f;
			var interval           = 1.0f / OutputSpeed;
			var headCharacterIndex = 0;

			while (State == TypewriterState.Outputting)
			{
				timer += Time.deltaTime;

				// 计算字符顶点颜色透明度
				var isFadeCompleted = true;
				var tailIndex       = headCharacterIndex - FadeRange + 1;

				for (int i = headCharacterIndex ; i > -1 && i >= tailIndex ; i--)
				{
					// 不处理不可见字符，否则可能导致某些位置的字符闪烁
					if (!textInfo.characterInfo[i].isVisible)
					{
						continue;
					}

					var step  = headCharacterIndex - i;
					var alpha = (byte) Mathf.Clamp((timer / interval + step) / FadeRange * 255, 0, 255);

					isFadeCompleted &= alpha == 255;
					SetCharacterAlpha(i, alpha);
				}

				_textComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

				// 检查是否完成字符输出
				if (timer >= interval)
				{
					if (headCharacterIndex < textInfo.characterCount - 1)
					{
						timer = 0;
						headCharacterIndex++;
					}
					else if (isFadeCompleted)
					{
						State = TypewriterState.Completed;
						OnOutputEnd(false);

						yield break;
					}
				}

				yield return null;
			}
		}

		/// <summary>
		/// 设置字符的顶点颜色Alpha值。
		/// </summary>
		/// <param name="index"></param>
		/// <param name="alpha"></param>
		private void SetCharacterAlpha(int index, byte alpha)
		{
			var materialIndex = _textComponent.textInfo.characterInfo[index].materialReferenceIndex;
			var vertexColors  = _textComponent.textInfo.meshInfo[materialIndex].colors32;
			var vertexIndex   = _textComponent.textInfo.characterInfo[index].vertexIndex;

			vertexColors[vertexIndex + 0].a = alpha;
			vertexColors[vertexIndex + 1].a = alpha;
			vertexColors[vertexIndex + 2].a = alpha;
			vertexColors[vertexIndex + 3].a = alpha;
		}

		/// <summary>
		/// 处理输出结束逻辑。
		/// </summary>
		/// <param name="isShowAllCharacters"></param>
		private void OnOutputEnd(bool isShowAllCharacters)
		{
			// 清理协程
			_outputCoroutine = null;

			// 将所有字符显示出来
			if (isShowAllCharacters)
			{
				var textInfo = _textComponent.textInfo;

				for (int i = 0 ; i < textInfo.characterCount ; i++)
				{
					SetCharacterAlpha(i, 255);
				}

				_textComponent.maxVisibleCharacters = textInfo.characterCount;
				_textComponent.ForceMeshUpdate();
			}

			// 触发输出完成回调
			if (_outputEndCallback != null)
			{
				var temp = _outputEndCallback;
				_outputEndCallback = null;
				temp.Invoke(State);
			}
		}
	}
}
