using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Engine;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace BlueStacksTweaker
{
	internal static class Program
	{
		public static DateTime TimeInit;

		private static bool onlyInstance;

		private static Mutex mtx;

		private static Logger log = LogManager.GetCurrentClassLogger();

		private static string[] LOAD_ASSEMBLIES = new string[23]
		{
			"BST.FileManager.dll", "BST.FileEx.dll", "BST.CustomControls.dll", "BST.Engine.dll", "BST.Helpers.dll", "BST.VirtualMachines.dll", "BST.VmBlueStacksBase.dll", "BST.VmBlueStacks4x86.dll", "BST.VmBlueStacks4x64.dll", "BST.VmBlueStacks4x64Hyper.dll",
			"BST.VmBlueStacks4x86Lollipop.dll", "BST.VmBlueStacks5Arabica.dll", "BST.VmBlueStacks5x64Hyper.dll", "BST.VmNox6.dll", "BST.VmMemu7.dll", "BST.VmLDPlayer3.dll", "BST.VmLDPlayer4.dll", "BST.VmLDPlayer64.dll", "BST.VmLDPlayerBase.dll", "NLog.dll",
			"DotNetZip.dll", "Newtonsoft.Json.dll", "Mono.Cecil.dll"
		};

		[STAThread]
		private static void Main()
		{
			TimeInit = DateTime.UtcNow;
			do
			{
				mtx = new Mutex(true, "BSTweaker2", out onlyInstance);
				if (onlyInstance)
				{
					break;
				}
				Thread.Sleep(100);
				Application.DoEvents();
			}
			while ((DateTime.UtcNow - TimeInit).Seconds < 5);
			if (!onlyInstance)
			{
				MessageBox.Show("Application has already running", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			initializeAssembly();
			NLogInit();
			WindowsFormsSettings.DefaultFont = new Font("Tahoma", 10f);
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
			GC.KeepAlive(mtx);
		}

		private static void NLogInit()
		{
			LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
			FileTarget target = new FileTarget("logfile")
			{
				FileName = "${specialfolder:folder=LocalApplicationData}/BSTweaker/Logs/${shortdate}.txt",
				Layout = "${longdate} ${uppercase:${level}} ${message}"
			};
			ConsoleTarget target2 = new ConsoleTarget("logconsole");
			MethodCallTarget target3 = new MethodCallTarget
			{
				ClassName = typeof(LogBase).AssemblyQualifiedName,
				MethodName = "LogMethod",
				Parameters = 
				{
					new MethodCallParameter("${date}"),
					new MethodCallParameter("${level}"),
					new MethodCallParameter("${message}")
				}
			};
			loggingConfiguration.AddRule(LogLevel.Debug, LogLevel.Fatal, target2);
			loggingConfiguration.AddRule(LogLevel.Debug, LogLevel.Fatal, target);
			loggingConfiguration.AddRule(LogLevel.Info, LogLevel.Fatal, target3);
			LogManager.Configuration = loggingConfiguration;
			LogManager.GetCurrentClassLogger().Debug("NLog.Init");
		}

		public static void initializeAssembly()
		{
			AppDomain.CurrentDomain.AssemblyResolve += (object sender, ResolveEventArgs args) =>
			{
				string text = (args.Name.Contains(',') ? args.Name.Substring(0, args.Name.IndexOf(',')) : args.Name);
				text += ".dll";
				if (!LOAD_ASSEMBLIES.Contains(text))
				{
					return (Assembly)null;
				}
				string path = Path.Combine(new FileInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin")).FullName, text);
				try
				{
					if (!File.Exists(path))
					{
						MessageBox.Show("Please unpack all files from archive! (" + text + " not found)");
						Environment.Exit(1);
						Application.Exit();
						return (Assembly)null;
					}
					return Assembly.LoadFile(path);
				}
				catch (Exception)
				{
					return (Assembly)null;
				}
			};
		}
	}
}
