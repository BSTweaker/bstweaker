using System;
using System.ComponentModel;
using NLog;
using VirtualMachines;
using VmBlueStacks4x64;
using VmBlueStacks4x64Hyper;
using VmBlueStacks4x86;
using VmBlueStacks4x86Lollipop;
using VmBlueStacks5Arabica;
using VmBlueStacks5x64Hyper;
using VmLDPlayer3;
using VmLDPlayer4;
using VmLDPlayer64;
using VmMemu7;
using VmNox6;

namespace Engine
{
	internal class CheckSupport
	{
		public static bool FindEmulator(Emulator emulatorPrimary, out AnyVMMain instance)
		{
			instance = GetEmulator(emulatorPrimary);
			if (instance == null)
			{
				foreach (Emulator value in Enum.GetValues(typeof(Emulator)))
				{
					if (value != emulatorPrimary)
					{
						instance = GetEmulator(value);
						if (instance != null)
						{
							Settings.Instance.Emulator = value;
							Settings.Instance.Save();
							break;
						}
					}
				}
			}
			return instance != null;
		}

		public static AnyVMMain GetEmulator(Emulator emulator)
		{
			AnyVMMain anyVMMain = null;
			try
			{
				switch (emulator)
				{
				case Emulator.Memu7:
					anyVMMain = new Memu7VMMain();
					break;
				case Emulator.BlueStacks4:
					anyVMMain = new BlueStacks4x86VMMain("");
					break;
				case Emulator.BlueStacks4_64:
					anyVMMain = new BlueStacks4x64VMMain("_bgp64");
					break;
				case Emulator.BlueStacks4_64_hyperv:
					anyVMMain = new BlueStacks4x64HyperVMMain("_bgp64_hyperv");
					break;
				case Emulator.BlueStacks4_msi2:
					anyVMMain = new BlueStacks4x86VMMain("_msi2");
					break;
				case Emulator.BlueStacks4_lollipop:
					anyVMMain = new BlueStacks4x86LollipopVMMain("_bgp_lollipop");
					break;
				case Emulator.BlueStacks5_arabica:
					anyVMMain = new BlueStacks5ArabicaVMMain("_arabica");
					break;
				case Emulator.BlueStacks5_nxt:
					anyVMMain = new BlueStacks5ArabicaVMMain("_nxt");
					break;
				case Emulator.BlueStacks5_nxt_hyperv:
					anyVMMain = new BlueStacks5x64HyperVMMain("_nxt");
					anyVMMain = null;
					break;
				case Emulator.LDPlayer3:
					anyVMMain = (AnyVMMain)(object)new LDPlayer3VMMain();
					break;
				case Emulator.LDPlayer4:
					anyVMMain = (AnyVMMain)(object)new LDPlayer4VMMain();
					break;
				case Emulator.LDPlayer64:
					anyVMMain = (AnyVMMain)(object)new LDPlayer64VMMain();
					break;
				case Emulator.Nox6:
					anyVMMain = new Nox6VMMain();
					break;
				default:
					throw new InvalidEnumArgumentException();
				}
				if (string.IsNullOrEmpty(anyVMMain.InfoPath.ProgramDir))
				{
					throw new Exception(string.Format("Emulator {0} is not exist", emulator));
				}
			}
			catch (Exception value)
			{
				anyVMMain = null;
				LogManager.GetCurrentClassLogger().Error(value);
			}
			return anyVMMain;
		}

		public static bool IsVersionSupport(out string version)
		{
			version = AnyVMMain.Instance.Info.Version;
			return AnyVMMain.Instance.Info.IsVersionSupport;
		}
	}
}
