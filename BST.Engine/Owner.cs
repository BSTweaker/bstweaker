using System.Collections.Generic;
using VirtualMachines;

namespace Engine
{
	public class Owner
	{
		public int Uid { get; set; }

		public string Name { get; set; }

		public Owner(int uid, string name)
		{
			Uid = uid;
			Name = name;
		}

		public static List<Owner> GetListOwners(IAnyVMAdb adb)
		{
			List<Owner> list = new List<Owner>();
			list.Add(new Owner(0, "root"));
			list.Add(new Owner(1000, "system"));
			list.Add(new Owner(1001, "radio"));
			list.Add(new Owner(1002, "bluetooth"));
			list.Add(new Owner(1003, "graphics"));
			list.Add(new Owner(1004, "input"));
			list.Add(new Owner(1005, "audio"));
			list.Add(new Owner(1006, "camera"));
			list.Add(new Owner(1007, "log"));
			list.Add(new Owner(1008, "compass"));
			list.Add(new Owner(1009, "mount"));
			list.Add(new Owner(1010, "wifi"));
			list.Add(new Owner(1011, "adb"));
			list.Add(new Owner(1012, "install"));
			list.Add(new Owner(1013, "media"));
			list.Add(new Owner(1014, "dhcp"));
			list.Add(new Owner(1015, "sdcard_rw"));
			list.Add(new Owner(1016, "vpn"));
			list.Add(new Owner(1017, "keystore"));
			list.Add(new Owner(1018, "usb"));
			list.Add(new Owner(1019, "drm"));
			list.Add(new Owner(1020, "mdnsr"));
			list.Add(new Owner(1021, "gps"));
			list.Add(new Owner(1023, "media_rw"));
			list.Add(new Owner(1024, "mtp"));
			list.Add(new Owner(1026, "drmrpc"));
			list.Add(new Owner(1027, "nfc"));
			list.Add(new Owner(1028, "sdcard_r"));
			list.Add(new Owner(1029, "clat"));
			list.Add(new Owner(1030, "loop_radio"));
			list.Add(new Owner(1031, "mediadrm"));
			list.Add(new Owner(1032, "package_info"));
			list.Add(new Owner(1033, "sdcard_pics"));
			list.Add(new Owner(1034, "sdcard_av"));
			list.Add(new Owner(1035, "sdcard_all"));
			list.Add(new Owner(1036, "logd"));
			list.Add(new Owner(1037, "shared_relro"));
			list.Add(new Owner(1038, "dbus"));
			list.Add(new Owner(1039, "tlsdate"));
			list.Add(new Owner(1040, "mediaex"));
			list.Add(new Owner(1041, "audioserver"));
			list.Add(new Owner(1042, "metrics_coll"));
			list.Add(new Owner(1043, "metricsd"));
			list.Add(new Owner(1044, "webserv"));
			list.Add(new Owner(1045, "debuggerd"));
			list.Add(new Owner(1046, "mediacodec"));
			list.Add(new Owner(1047, "cameraserver"));
			list.Add(new Owner(1048, "firewall"));
			list.Add(new Owner(1049, "trunks"));
			list.Add(new Owner(1050, "nvram"));
			list.Add(new Owner(1051, "dns"));
			list.Add(new Owner(1052, "dns_tether"));
			list.Add(new Owner(1053, "webview_zygote"));
			list.Add(new Owner(1054, "vehicle_network"));
			list.Add(new Owner(1055, "media_audio"));
			list.Add(new Owner(1056, "media_video"));
			list.Add(new Owner(1057, "media_image"));
			list.Add(new Owner(2000, "shell"));
			list.Add(new Owner(2001, "cache"));
			list.Add(new Owner(2002, "diag"));
			list.Add(new Owner(3001, "net_bt_admin"));
			list.Add(new Owner(3002, "net_bt"));
			list.Add(new Owner(3003, "inet"));
			list.Add(new Owner(3004, "net_raw"));
			list.Add(new Owner(3005, "net_admin"));
			list.Add(new Owner(3006, "net_bw_stats"));
			list.Add(new Owner(3007, "net_bw_acct"));
			list.Add(new Owner(3008, "net_bt_stack"));
			list.Add(new Owner(3009, "readproc"));
			list.Add(new Owner(3010, "wakelock"));
			list.Add(new Owner(9997, "everybody"));
			list.Add(new Owner(9998, "misc"));
			list.Add(new Owner(9999, "nobody"));
			new Actions(adb).RunAsRoot("cat /data/system/packages.list  | busybox awk '{OFS=\"\\|\"; $1=$1}{print $1,$2}'", out var answer, false);
			string[] array = answer.Split('\r', '\n');
			foreach (string text in array)
			{
				if (text.Contains("|") && text.Split('|').Length >= 2)
				{
					string[] array2 = text.Split('|');
					if (int.TryParse(array2[1], out var result) && result >= 10000)
					{
						list.Add(new Owner(result, array2[0]));
					}
				}
			}
			list.Sort((Owner o1, Owner o2) => o1.Uid.CompareTo(o2.Uid));
			return list;
		}
	}
}
