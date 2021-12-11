using System.IO;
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
			Bstk5HyperV obj = new Bstk5HyperV("Nougat64")
			{
				HcsSystem = 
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
											ReadOnly = true
										}
									}
								}
							}
						}
					}
				}
			};
			Assert.AreEqual(obj.HcsSystem.VirtualMachine.Devices.Scsi.BootDiskController.Attachments.Port_0.ReadOnly, true);
			string fileNameManual = Path.Combine(AnyVMMain.Instance.InfoPath.UserDataDir, "Nougat64", "HypervVm_2.json");
			obj.Save(fileNameManual);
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
