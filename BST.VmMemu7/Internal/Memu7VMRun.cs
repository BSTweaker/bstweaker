using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using NLog;
using VirtualMachines;
using VmMemu7.Internal.Pipe;

namespace VmMemu7.Internal
{
	internal class Memu7VMRun : IAnyVMRun
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int ImportResults(int a1);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate bool ImportResultsB(int a1);

		[Flags]
		public enum LoadLibraryFlags : uint
		{
			DONT_RESOLVE_DLL_REFERENCES = 1u,
			LOAD_IGNORE_CODE_AUTHZ_LEVEL = 0x10u,
			LOAD_LIBRARY_AS_DATAFILE = 2u,
			LOAD_LIBRARY_AS_DATAFILE_EXCLUSIVE = 0x40u,
			LOAD_LIBRARY_AS_IMAGE_RESOURCE = 0x20u,
			LOAD_WITH_ALTERED_SEARCH_PATH = 8u,
			LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR = 0x100u,
			LOAD_LIBRARY_SEARCH_SYSTEM32 = 0x800u,
			LOAD_LIBRARY_SEARCH_DEFAULT_DIRS = 0x1000u
		}

		private string SUCCESS = "SUCCESS";

		private readonly Memu7VM vm;

		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public Memu7VMRun(Memu7VM vm)
		{
			this.vm = vm;
		}

		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr LoadLibraryEx(string dllToLoad, IntPtr hFile, LoadLibraryFlags flags);

		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool FreeLibrary(IntPtr hModule);

		[DllImport("d:\\Program Files\\Microvirt\\MEmu\\libmemu.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int MEmuInit();

		[DllImport("d:\\Program Files\\Microvirt\\MEmu\\libmemu.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int MEmuShutdownVm(uint a1);

		public void Import()
		{
			LoadLibraryFlags flags = LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | LoadLibraryFlags.LOAD_LIBRARY_SEARCH_DEFAULT_DIRS;
			IntPtr hModule = LoadLibraryEx("c:\\Program Files\\Microvirt\\MEmu\\libmemu.dll", IntPtr.Zero, flags);
			LoadLibraryEx("c:\\Program Files\\Microvirt\\MEmu\\libmemu.dll", IntPtr.Zero, flags);
			IntPtr procAddress = GetProcAddress(hModule, "start");
			if (procAddress != IntPtr.Zero)
			{
				ImportResults obj = (ImportResults)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(ImportResults));
				int a = 0;
				obj(a);
				FreeLibrary(hModule);
			}
		}

		public bool StartVM()
		{
			int num = 1;
			new MemuPipeConsole().SendCommand(string.Format("{0}##ReturnID:{1}", vm.Name, num), out var answer);
			Match match = Regex.Match(answer, "ID: \\{(.{36})\\}");
			if (match.Success)
			{
				_ = match.Groups[1].Value;
			}
			bool flag = answer.Contains(SUCCESS);
			log.Debug("Start vm {0} {1}", vm.Name, flag);
			return flag;
		}

		public bool StopVM()
		{
			int num = 1;
			new MemuPipeConsole().SendCommand(string.Format("ShutdownVm##{0}##ReturnID:{1}", vm.Name, num), out var answer);
			log.Debug("Answer:{0}", answer);
			Match match = Regex.Match(answer, "ID: \\{(.{36})\\}");
			if (match.Success)
			{
				_ = match.Groups[1].Value;
			}
			bool flag = answer.Contains(SUCCESS);
			log.Debug(flag);
			return flag;
		}

		public bool RestartVm(int timeOut)
		{
			return true;
		}
	}
}
