#if UNITY_EDITOR

namespace GameLogic.Kiwi.UI
{
	public partial class KInputField
	{
		internal override bool CheckValidity(ref string msg)
		{
			OnReset();

			return base.CheckValidity(ref msg);
		}
	}
}
#endif
