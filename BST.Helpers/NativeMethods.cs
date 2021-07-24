using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Helpers
{
	public class NativeMethods
	{
		public static class KnownFolders
		{
			[Flags]
			private enum KnownFolderFlags : uint
			{
				SimpleIDList = 0x100u,
				NotParentRelative = 0x200u,
				DefaultPath = 0x400u,
				Init = 0x800u,
				NoAlias = 0x1000u,
				DontUnexpand = 0x2000u,
				DontVerify = 0x4000u,
				Create = 0x8000u,
				NoAppcontainerRedirection = 0x10000u,
				AliasOnly = 0x80000000u
			}

			private static string[] _knownFolderGuids = new string[11]
			{
				"{56784854-C6CB-462B-8169-88E350ACB882}", "{B4BFCC3A-DB2C-424C-B029-7FE99A87C641}", "{FDD39AD0-238F-46AF-ADB4-6C85480369C7}", "{374DE290-123F-4565-9164-39C4925E467B}", "{1777F761-68AD-4D8A-87BD-30B759FA33DD}", "{BFB9D5E0-C6A9-404C-B2B2-AE6DB6AF4968}", "{4BD8D571-6D19-48D3-BE97-422220080E43}", "{33E28130-4E1E-4676-835A-98395C3BC3BB}", "{4C5C32FF-BB9D-43B0-B5B4-2D72E54EAAA4}", "{7D1D3A04-DEBB-4115-95CF-2F29DA2920DA}",
				"{18989B1D-99B5-455B-841C-AB7C74E4DDFC}"
			};

			public static string GetPath(KnownFolder knownFolder)
			{
				return GetPath(knownFolder, false);
			}

			public static string GetPath(KnownFolder knownFolder, bool defaultUser)
			{
				return GetPath(knownFolder, KnownFolderFlags.DontVerify, defaultUser);
			}

			private static string GetPath(KnownFolder knownFolder, KnownFolderFlags flags, bool defaultUser)
			{
				IntPtr ppszPath;
				int num = SHGetKnownFolderPath(new Guid(_knownFolderGuids[(int)knownFolder]), (uint)flags, new IntPtr(defaultUser ? (-1) : 0), out ppszPath);
				if (num >= 0)
				{
					string result = Marshal.PtrToStringUni(ppszPath);
					Marshal.FreeCoTaskMem(ppszPath);
					return result;
				}
				throw new ExternalException("Unable to retrieve the known folder path. It may not be available on this system.", num);
			}

			[DllImport("Shell32.dll")]
			private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint dwFlags, IntPtr hToken, out IntPtr ppszPath);
		}

		public enum KnownFolder
		{
			Contacts,
			Desktop,
			Documents,
			Downloads,
			Favorites,
			Links,
			Music,
			Pictures,
			SavedGames,
			SavedSearches,
			Videos
		}

		private static uint WM_CLOSE = 16u;

		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool IsWow64Process(IntPtr proc, ref bool isWow);

		[DllImport("Kernel32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CreateHardLink(string lpFileName, string lpExistingFileName, IntPtr lpSecurityAttributes);

		public static bool CreateHardLink(string fileName, string existingFileName)
		{
			return CreateHardLink(fileName, existingFileName, IntPtr.Zero);
		}

		public static bool IsOs64Bit()
		{
			if (IntPtr.Size != 8 && (IntPtr.Size != 4 || !Is32BitProcessOn64BitProcessor()))
			{
				return false;
			}
			return true;
		}

		private static bool Is32BitProcessOn64BitProcessor()
		{
			bool isWow = false;
			IsWow64Process(Process.GetCurrentProcess().Handle, ref isWow);
			return isWow;
		}

		[DllImport("user32.dll")]
		public static extern int SetWindowText(IntPtr hWnd, string text);

		[DllImport("user32.dll")]
		public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

		public static void CloseWindow(IntPtr hWindow)
		{
			if (hWindow != IntPtr.Zero)
			{
				SendMessage(hWindow, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
			}
		}
	}
}
