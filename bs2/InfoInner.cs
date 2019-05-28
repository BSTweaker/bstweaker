using System;
using bs;

namespace bs2
{
	public class InfoInner
	{
		private static readonly Lazy<InfoInner> _lazy = new Lazy<InfoInner>(() => new InfoInner());

		public static InfoInner Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		public string GoogleAdvID
		{
			get
			{
				string result = string.Empty;
				if (AdbTcp.Instance.AdbConnected)
				{
					result = AdbTcp.Instance.SendMessage("/system/xbin/bstk/su 0 egrep -o [0-9a-f]{8}.*[0-9a-f]{12} /data/data/com.google.android.gms/shared_prefs/adid_settings.xml");
				}
				return result;
			}
			set
			{
				bool flag = AdbTcp.Instance.AdbConnected;
				if (flag)
				{
					string value2 = AdbTcp.Instance.SendMessage("pm clear com.google.android.gms");
					flag = string.IsNullOrEmpty(value2) | "Success".Equals(value2);
				}
				Logs.L_3(S.Action.ChangeGoogleAdv, flag);
			}
		}

		private InfoInner()
		{
		}
	}
}
