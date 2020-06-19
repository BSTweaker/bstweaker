using System;
using System.ComponentModel;
using NLog;
using VirtualMachines;
using VmBlueStacks4;
using VmLDPlayer3;
using VmLDPlayer4;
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
					anyVMMain = new BlueStacks4Main("");
					break;
				case Emulator.BlueStacks4_64:
					anyVMMain = new BlueStacks4Main("_bgp64");
					break;
				case Emulator.BlueStacks4_msi2:
					anyVMMain = new BlueStacks4Main("_msi2");
					break;
				case Emulator.LDPlayer3:
					anyVMMain = (AnyVMMain)(object)new LDPlayer3VMMain();
					break;
				case Emulator.LDPlayer4:
					anyVMMain = (AnyVMMain)(object)new LDPlayer4VMMain();
					break;
				case Emulator.Nox6:
					anyVMMain = new Nox6VMMain();
					break;
				default:
					throw new InvalidEnumArgumentException();
				}
				string.IsNullOrEmpty(anyVMMain.InfoPath.ProgramDir);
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
