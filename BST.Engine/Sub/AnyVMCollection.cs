using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Helpers;
using VirtualMachines;

namespace Engine.Sub
{
	public class AnyVMCollection
	{
		private readonly ObservableCollectionEx<AnyVMDataSet> obsBindingListAnyVms;

		private readonly ReadOnlyObservableCollection<AnyVMDataSet> obsBindingListAnyVmsReadOnly;

		private readonly AnyVMMain anyVMMain;

		private bool loadingData;

		public ReadOnlyObservableCollection<AnyVMDataSet> AnyVmsList => obsBindingListAnyVmsReadOnly;

		public bool LoadingData
		{
			get
			{
				return loadingData;
			}
			set
			{
				loadingData = value;
				OnLoadingDataChanged(this, new EventArgsBool(value));
			}
		}

		public List<string> GetVmsList => obsBindingListAnyVmsReadOnly.Select((AnyVMDataSet v) => v.VmName).ToList();

		public string GetPrimaryVmName
		{
			get
			{
				AnyVMDataSet anyVMDataSet = obsBindingListAnyVms.FirstOrDefault((AnyVMDataSet v) => v.IsPrimary);
				if (anyVMDataSet != null)
				{
					return anyVMDataSet.VmName;
				}
				return "";
			}
		}

		public event EventHandler<EventArgsBool> LoadingDataChanged;

		public event EventHandler<EventArgsBool> IsCheckedChanged;

		public event EventHandler<EventArgsBool> IsBusyChanged;

		public event EventHandler<EventArgsBool> IsPrimaryChanged;

		public event EventHandler<EventArgsBool> IsRunningChanged;

		public event EventHandler<EventArgsBool> IsConnectedChanged;

		public event EventHandler<EventArgsInt> ProgressChanged;

		private void OnLoadingDataChanged(object sender, EventArgsBool e)
		{
			this.LoadingDataChanged?.Invoke(sender, e);
		}

		private void OnIsCheckedChanged(object sender, EventArgsBool e)
		{
			this.IsCheckedChanged?.Invoke(sender, e);
		}

		private void OnIsPrimaryChanged(object sender, EventArgsBool e)
		{
			this.IsPrimaryChanged?.Invoke(sender, e);
		}

		private void OnIsRunningChanged(object sender, EventArgsBool e)
		{
			this.IsRunningChanged?.Invoke(sender, e);
		}

		private void OnIsConnectedChanged(object sender, EventArgsBool e)
		{
			this.IsConnectedChanged?.Invoke(sender, e);
		}

		private void OnIsBusyChanged(object sender, EventArgsBool e)
		{
			this.IsBusyChanged?.Invoke(sender, e);
		}

		private void OnProgressChanged(object sender, EventArgsInt e)
		{
			this.ProgressChanged?.Invoke(sender, e);
		}

		public AnyVMCollection(AnyVMMain anyVMMain)
		{
			this.anyVMMain = anyVMMain;
			obsBindingListAnyVms = new ObservableCollectionEx<AnyVMDataSet>();
			obsBindingListAnyVms.DisableNotification();
			obsBindingListAnyVmsReadOnly = new ReadOnlyObservableCollection<AnyVMDataSet>(obsBindingListAnyVms);
		}

		public async void LoadDataAsync()
		{
			if (!LoadingData)
			{
				LoadingData = true;
				IEnumerable<AnyVMDataSet> list = (await Task.Factory.StartNew(() => anyVMMain.GetListVM())).Select((IAnyVM vm) => new AnyVMDataSet(vm));
				LoadData(list);
				LoadingData = false;
			}
		}

		public void LoadDataNoAsync()
		{
			if (!LoadingData)
			{
				LoadingData = true;
				IEnumerable<AnyVMDataSet> list = anyVMMain.GetListVM().Select((IAnyVM vm) => new AnyVMDataSet(vm));
				LoadData(list);
				LoadingData = false;
			}
		}

		private void LoadData(IEnumerable<AnyVMDataSet> list)
		{
			obsBindingListAnyVms.Reload(list);
			SetIsPrimary(obsBindingListAnyVms.FirstOrDefault()?.VmName);
		}

		public bool GetIsBusy(string name)
		{
			return GetAnyVMDataSet(name)?.IsBusy ?? false;
		}

		public bool GetIsConnected(string name)
		{
			return GetAnyVMDataSet(name)?.IsConnected ?? false;
		}

		public void SetIsPrimary(string name)
		{
			AnyVMDataSet anyVMDataSet = obsBindingListAnyVms.FirstOrDefault((AnyVMDataSet vmds) => vmds.VmName == name);
			if (anyVMDataSet == null)
			{
				return;
			}
			anyVMDataSet.IsPrimary = true;
			foreach (AnyVMDataSet item in obsBindingListAnyVms.Where((AnyVMDataSet vmds) => vmds.VmName != name))
			{
				item.IsPrimary = false;
			}
			OnIsPrimaryChanged(anyVMDataSet, new EventArgsBool(true));
		}

		public void SetIsListening(string name, bool value)
		{
			AnyVMDataSet anyVMDataSet = GetAnyVMDataSet(name);
			if (anyVMDataSet != null && value != anyVMDataSet.IsListening)
			{
				anyVMDataSet.IsListening = value;
				OnIsRunningChanged(anyVMDataSet, new EventArgsBool(value));
			}
		}

		public void SetIsBusy(bool value)
		{
			foreach (AnyVMDataSet obsBindingListAnyVm in obsBindingListAnyVms)
			{
				SetIsBusy(obsBindingListAnyVm.VmName, value);
			}
		}

		public void SetIsBusy(string name, bool value)
		{
			AnyVMDataSet anyVMDataSet = GetAnyVMDataSet(name);
			if (anyVMDataSet != null && value != anyVMDataSet.IsBusy)
			{
				anyVMDataSet.IsBusy = value;
				OnIsBusyChanged(anyVMDataSet, new EventArgsBool(value));
			}
		}

		public void SetIsRunning(string name, bool value)
		{
			AnyVMDataSet anyVMDataSet = GetAnyVMDataSet(name);
			if (anyVMDataSet != null && value != anyVMDataSet.IsRunning)
			{
				anyVMDataSet.IsRunning = value;
				OnIsRunningChanged(anyVMDataSet, new EventArgsBool(value));
			}
		}

		public void SetIsConnected(string name, bool value)
		{
			AnyVMDataSet anyVMDataSet = GetAnyVMDataSet(name);
			if (anyVMDataSet != null && value != anyVMDataSet.IsConnected)
			{
				anyVMDataSet.IsConnected = value;
				OnIsConnectedChanged(anyVMDataSet, new EventArgsBool(value));
			}
		}

		public void SetIsChecked(string name, bool value)
		{
			AnyVMDataSet anyVMDataSet = GetAnyVMDataSet(name);
			if (anyVMDataSet != null && value != anyVMDataSet.IsChecked)
			{
				anyVMDataSet.IsChecked = value;
				OnIsCheckedChanged(anyVMDataSet, new EventArgsBool(value));
			}
		}

		public void SetProgress(string name, int value)
		{
			AnyVMDataSet anyVMDataSet = GetAnyVMDataSet(name);
			if (anyVMDataSet != null && value != anyVMDataSet.Progress)
			{
				anyVMDataSet.Progress = value;
				OnProgressChanged(anyVMDataSet, new EventArgsInt(value));
			}
		}

		public IAnyVMInfo GetInfo(string name)
		{
			return GetAnyVMDataSet(name)?.Info;
		}

		internal IAnyVMInfoPath GetInfoPath(string name)
		{
			return GetAnyVMDataSet(name)?.InfoPath;
		}

		internal IAnyVMRun GetRun(string name)
		{
			return GetAnyVMDataSet(name)?.Run;
		}

		internal IAnyVMInfoProcess GetInfoProcess(string name)
		{
			return GetAnyVMDataSet(name)?.InfoProcess;
		}

		internal IAnyVMAdb GetAdb(string name)
		{
			return GetAnyVMDataSet(name)?.Adb;
		}

		internal IAnyVMCompress GetCompress(string name)
		{
			return GetAnyVMDataSet(name)?.Compress;
		}

		internal IAnyVMDevice GetDevice(string name)
		{
			return GetAnyVMDataSet(name)?.Device;
		}

		internal IAnyVMDeviceExtend GetDeviceExtend(string name)
		{
			return GetAnyVMDataSet(name)?.DeviceExtend;
		}

		private AnyVMDataSet GetAnyVMDataSet(string name)
		{
			return obsBindingListAnyVms.FirstOrDefault((AnyVMDataSet vm) => vm.VmName == name);
		}

		public IAnyVMMainDevice GetMainDevice()
		{
			return anyVMMain.Device;
		}
	}
}
