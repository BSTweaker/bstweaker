using System;
using NLog;

namespace Engine.Sub
{
	public class AnyVMDeviceExtend
	{
		private AnyVMCollection anyVMCollection;

		private Logger log = LogManager.GetCurrentClassLogger();

		public AnyVMDeviceExtend(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
		}

		private string GetProperty(Func<string> func, string name, string comment)
		{
			string result = "";
			if (anyVMCollection.GetIsBusy(name))
			{
				return result;
			}
			anyVMCollection.SetIsBusy(name, true);
			result = func();
			log.Info(string.Format("Device.{2}:{0}:{1}", name, result, comment));
			anyVMCollection.SetIsBusy(name, false);
			return result;
		}

		private bool SetProperty(Func<string, bool> func, string name, string value, string comment)
		{
			if (anyVMCollection.GetIsBusy(name))
			{
				return false;
			}
			anyVMCollection.SetIsBusy(name, true);
			bool result = func(value);
			log.Info(string.Format("Device.Set {2}:{0}:{1}", name, value, comment));
			anyVMCollection.SetIsBusy(name, false);
			return result;
		}
	}
}
