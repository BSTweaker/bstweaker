using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using VirtualMachines;
using VmBlueStacksBase;

namespace Engine.Sub
{
	public class BSTest
	{
		private BlueStacksTest test;

		public bool Test()
		{
			for (int i = 0; i < 3; i++)
			{
				Task.Run(() => AnyVMMain.Instance.GetList());
			}
			return true;
			StringBuilder sb = new StringBuilder();
			foreach (AnyVMDataSet item in new AnyVMDataSet[0])
			{
				Task.Run(() =>
				{
					(MainEngine.Instance.AnyVMCollection.GetDevice(item.VmName) as VmMemu7.Internal.Memu7VMDevice).SetMacAddress(sb.ToString());
					System.Threading.Thread.Sleep(1000);
					NLog.LogManager.GetCurrentClassLogger().Debug("End:" + Task.CurrentId.ToString());
				});
			}
		}
	}
}
