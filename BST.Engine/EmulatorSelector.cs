using System;
using System.Collections.Generic;
using VirtualMachines;

namespace Engine
{
	public class EmulatorSelector
	{
		private string name;

		private Emulator emulator;

		private List<EmulatorSelector> list;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public Emulator Emulator
		{
			get
			{
				return emulator;
			}
			set
			{
				emulator = value;
			}
		}

		public event EventHandler<EventArgsEmulator> EmulatorChanged;

		private void OnEmulatorChanged(object sender, EventArgsEmulator e)
		{
			this.EmulatorChanged?.Invoke(sender, e);
		}

		public EmulatorSelector()
		{
			list = new List<EmulatorSelector>();
			emulator = Settings.Instance.Emulator;
		}

		private EmulatorSelector(Emulator index, string name)
		{
			emulator = index;
			this.name = name;
		}

		public List<EmulatorSelector> GetList()
		{
			list.Add(new EmulatorSelector(Emulator.BlueStacks4, "BlueStacks 4"));
			list.Add(new EmulatorSelector(Emulator.BlueStacks4_64, "BlueStacks 4 64-bit"));
			list.Add(new EmulatorSelector(Emulator.BlueStacks4_lollipop, "BlueStacks 4 Lollipop"));
			list.Add(new EmulatorSelector(Emulator.BlueStacks4_msi2, "MSI App Player"));
			list.Add(new EmulatorSelector(Emulator.BlueStacks4_64_hyperv, "BlueStacks 4 64-bit (Hyper-V)"));
			list.Add(new EmulatorSelector(Emulator.BlueStacks5_arabica, "BlueStacks 5 (arabica)"));
			list.Add(new EmulatorSelector(Emulator.BlueStacks5_nxt, "BlueStacks 5 (nxt)"));
			list.Add(new EmulatorSelector(Emulator.Memu7, "MEmu 7"));
			list.Add(new EmulatorSelector(Emulator.Nox6, "Nox 6"));
			list.Add(new EmulatorSelector(Emulator.LDPlayer3, "LDPlayer 3"));
			list.Add(new EmulatorSelector(Emulator.LDPlayer4, "LDPlayer 4"));
			list.Add(new EmulatorSelector(Emulator.LDPlayer64, "LDPlayer 4 64-bit"));
			return list;
		}

		public void Save()
		{
			Settings.Instance.Emulator = Emulator;
			Settings.Instance.Save();
			OnEmulatorChanged(this, new EventArgsEmulator(Emulator));
		}
	}
}
