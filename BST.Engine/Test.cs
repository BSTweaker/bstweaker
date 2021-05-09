using Microsoft.VisualStudio.TestTools.UnitTesting;
using VirtualMachines;
using VmBlueStacksBase;

namespace Engine
{
	[TestClass]
	public class Test
	{
		[TestInitialize]
		public void Init()
		{
			_ = MainEngine.Instance;
		}

		[TestMethod]
		public void LoadSave()
		{
			BstkHyperV obj = new BstkHyperV("Android")
			{
				VirtualMachine = 
				{
					Devices = 
					{
						Scsi = 
						{
							BootDiskController = 
							{
								Attachments = 
								{
									Port_0 = 
									{
										ReadOnly = false
									}
								}
							}
						}
					}
				}
			};
			Assert.AreEqual(obj.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly, false);
			obj.Save();
		}

		[TestMethod]
		public void GetShare()
		{
			Assert.AreNotEqual(AnyVMMain.Instance.InfoPath.GetSharedFolderWindows(SharedFolders.BstSharedFolder), string.Empty);
		}

		[TestMethod]
		public void DataDir()
		{
			Assert.IsNotNull(MainEngine.Instance.AnyVMInfoPath.CurrentVmDataDir);
		}

		[TestMethod]
		public void BsConf()
		{
			(AnyVMMain.Instance.Device as BlueStacksVMBaseMainDevice).TryGetValueBlueStacksConf("", out var _);
		}
	}
}
