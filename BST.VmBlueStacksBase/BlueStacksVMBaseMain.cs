using System;
using System.Collections.Generic;
using FileEx;
using VirtualMachines;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	public abstract class BlueStacksVMBaseMain : AnyVMMain
	{
		public string Oem { get; }

		public static string DefaultName { get; protected set; }

		public BlueStacksVMBaseMain(string oem)
		{
			Oem = oem;
			RegistryManager.Oem = oem;
			RegistryManager.ResetInit();
			DefaultName = "Android";
			FileExW.TryToDelete("BstkTypeLib.dll");
		}

		public override List<string> GetList()
		{
			List<string> list = new List<string>();
			try
			{
				RegistryManager.ResetInit();
				string[] vmList = RegistryManager.Instance.VmList;
				foreach (string item in vmList)
				{
					list.Add(item);
				}
				list.Sort();
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return list;
		}
	}
}
