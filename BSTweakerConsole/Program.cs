using System;
using Engine;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace BSTweakerConsole
{
	internal class Program
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		private static MainEngine main;

		private static void Main(string[] args)
		{
			NLogInit();
			try
			{
				main = MainEngine.Instance;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				Environment.Exit(1);
			}
			Init();
		}

		private static void Init()
		{
			Console.WriteLine("Loading data...");
			if (MainEngine.Instance.AnyVMCollection != null)
			{
				MainEngine.Instance.AnyVMCollection.LoadDataNoAsync();
			}
			if (MainEngine.Instance.AdbServerMonitor != null)
			{
				MainEngine.Instance.AdbServerMonitor.AutoRestart = Settings.Instance.AdbAutoRestart;
				MainEngine.Instance.AdbServerMonitor.StartMonitoring(1000);
			}
			if (MainEngine.Instance.AnyVMMonitor != null)
			{
				MainEngine.Instance.AnyVMMonitor.StartMonitoring(1000);
			}
			Console.WriteLine("Starting server..");
			MainEngine.Instance.AnyVMWebServer.RunAll(Settings.Instance.ApiKey, Settings.Instance.ApiAddress, Settings.Instance.ApiPort);
			log.Debug(main.AnyVMWebServer.LinkTitle + "?apiKey=" + Settings.Instance.ApiKey + "&command=&param1=&param2=");
			Console.ReadKey();
			main.Dispose();
			Environment.Exit(0);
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
	}
}
