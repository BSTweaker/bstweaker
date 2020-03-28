using System.Diagnostics;
using System.Threading.Tasks;
using FileEx;
using NLog;
using VirtualMachines;
using VmBlueStacks4;

namespace Engine.Sub
{
	public class BSTest
	{
		private BlueStacks4Test test;

		public BSTest()
		{
			test = new BlueStacks4Test();
		}

		public bool Test()
		{
			Task.Factory.StartNew(() =>
			{
				int num = 10;
				Actions actions = new Actions(MainEngine.Instance.AnyVMCollection.GetAdb("Android"));
				Stopwatch stopwatch = new Stopwatch();
				long num2 = 0L;
				stopwatch.Restart();
				for (int i = 0; i < num; i++)
				{
					num2 += new FileInfoExA("/sdcard/tmp/tmpld", actions).Length;
				}
				stopwatch.Stop();
				LogManager.GetCurrentClassLogger().Debug("Time:{0}.{1}", stopwatch.ElapsedMilliseconds, num2);
			});
			return true;
		}
	}
}
