using Helpers.Adb;
using NLog;

namespace VirtualMachines
{
	public class Actions
	{
		private IAnyVMAdb anyVMadb;

		private Logger log = LogManager.GetCurrentClassLogger();

		public string Host => string.Format("{0}:{1}", anyVMadb.Hostname, anyVMadb.Port);

		public bool IsSpecificBusybox => anyVMadb.IsSpecificBusybox;

		public Actions(IAnyVMAdb anyVMadb)
		{
			this.anyVMadb = anyVMadb;
		}

		public bool Open(string packageName, string activityName)
		{
			string answer;
			bool flag = RunAsRoot("am start -n {packageName}/{activityName}", out answer) && !answer.Contains("Error");
			log.Debug("App.Open:{0}", flag);
			return flag;
		}

		public bool Close(string packageName)
		{
			string answer;
			bool flag = RunAsRoot("am force-stop " + packageName, out answer) && !answer.Contains("Error");
			log.Debug("App.Close:{0}", flag);
			return flag;
		}

		public bool Clean(string packageName)
		{
			string answer;
			bool flag = RunAsRoot("pm clear " + packageName, out answer) && (string.IsNullOrEmpty(answer) | "Success".Equals(answer));
			log.Debug("App.Clean:{0}", flag);
			return flag;
		}

		public bool Install(string fileName)
		{
			string answer;
			bool flag = RunAsRoot("pm install -r " + fileName, out answer) && answer.Contains("Success");
			log.Debug("App.Install:{0}", flag);
			return flag;
		}

		public bool InstallS(string fileName, int size)
		{
			string answer;
			bool flag = RunAsRoot(string.Format("cat {0} | pm install -S {1}", fileName, size), out answer) && answer.Contains("Success");
			log.Debug("App.Install:{0}", flag);
			return flag;
		}

		public bool Uninstall(string packageName)
		{
			string answer;
			bool flag = RunAsRoot("pm list packages -3 | grep " + packageName, out answer);
			if (answer.Contains(packageName))
			{
				RunAsRoot("pm uninstall " + packageName, out answer);
				flag = flag && answer.Contains("Success");
			}
			log.Debug("App.Uninstall:{0}", flag);
			return flag;
		}

		public bool Hide(string packageName)
		{
			string answer;
			bool flag = RunAsRoot("pm hide " + packageName, out answer) && answer.Contains("hidden state: true");
			log.Debug("App.Hide:{0}", flag);
			return flag;
		}

		public bool UnHide(string packageName)
		{
			string answer;
			bool flag = RunAsRoot("pm unhide " + packageName, out answer) && answer.Contains("hidden state: false");
			log.Debug("App.Hide:{0}", flag);
			return flag;
		}

		public bool RunAsRoot(string cmd, out string answer, bool needLog = true)
		{
			return anyVMadb.RunAsRoot(cmd, out answer, needLog);
		}

		public bool RunAsNoRoot(string cmd, out string answer, bool needLog = true)
		{
			return anyVMadb.RunAsNoRoot(cmd, out answer, needLog);
		}

		public AdbState GetState()
		{
			return anyVMadb.GetState();
		}
	}
}
