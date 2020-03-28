using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Engine;
using Engine.Sub;
using FileEx;
using Helpers;
using NLog;
using VirtualMachines;

namespace FileManager
{
	public class FileManagerCollection
	{
		public class Favourite
		{
			public string Name { get; set; }

			public string Path { get; set; }

			public Favourite(string name, string path)
			{
				Name = name;
				Path = path;
			}
		}

		private readonly ObservableCollectionEx<FileManagerDataSet> obsBindingListAnyFiles;

		private readonly ReadOnlyObservableCollection<FileManagerDataSet> obsBindingListAnyFilesReadOnly;

		private IDirectoryInfoEx rootDirectoryEx;

		private List<string> drives;

		private List<string> favouritesFolders;

		private string vmName;

		private IAnyVM anyVM;

		private Actions actions;

		private bool loadingData;

		private AnyVMCollection anyVMCollection;

		private bool isConnected;

		private readonly object _syncObject = new object();

		private Logger log = LogManager.GetCurrentClassLogger();

		public ReadOnlyObservableCollection<FileManagerDataSet> AnyFilesList => obsBindingListAnyFilesReadOnly;

		public List<string> Drives => drives;

		public string VmName => vmName;

		public Actions Actions => actions;

		public string RootDirectoryFullName => RootDirectoryEx.FullName;

		public string RootDirectoryName => RootDirectoryEx.Name;

		public List<Favourite> FavouritesFoldersSource
		{
			get
			{
				if (VmName == "Windows")
				{
					return new List<Favourite>
					{
						new Favourite("* Desktop", Environment.GetFolderPath(Environment.SpecialFolder.Desktop)),
						new Favourite("* Documents", Environment.GetFolderPath(Environment.SpecialFolder.Personal)),
						new Favourite("* Downloads", NativeMethods.KnownFolders.GetPath(NativeMethods.KnownFolder.Downloads))
					}.Concat(favouritesFolders.Where((string f) => f.Contains(":\\")).Select((string f) => new Favourite(f, f))).ToList();
				}
				return new List<Favourite>
				{
					new Favourite("* /data/app", "/data/app"),
					new Favourite("* /sdcard/Android", "/sdcard/Android")
				}.Concat(favouritesFolders.Where((string f) => f.StartsWith("/")).Select((string f) => new Favourite(f, f))).ToList();
			}
		}

		public IDirectoryInfoEx RootDirectoryEx
		{
			get
			{
				return rootDirectoryEx;
			}
			set
			{
				rootDirectoryEx = value;
				OnRootDirectoryChanged(this, EventArgs.Empty);
			}
		}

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

		public bool LongFileOperation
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

		private bool IsConnected
		{
			get
			{
				return isConnected;
			}
			set
			{
				lock (_syncObject)
				{
					if (value != isConnected)
					{
						isConnected = value;
					}
				}
			}
		}

		public event EventHandler<EventArgsParamsString> SelectedNameChanged;

		public event EventHandler<EventArgs> LoadingDataChanged;

		public event EventHandler RootDirectoryChanged;

		public event EventHandler<EventArgsFileOperation> CopyFileOperation;

		private void OnSelectedNameChanged(object sender, EventArgsParamsString e)
		{
			this.SelectedNameChanged?.Invoke(sender, e);
		}

		private void OnCopyFile(object sender, EventArgsFileOperation e)
		{
			this.CopyFileOperation?.Invoke(sender, e);
		}

		private void OnLoadingDataChanged(object sender, EventArgsBool e)
		{
			this.LoadingDataChanged?.Invoke(sender, e);
		}

		private void OnRootDirectoryChanged(object sender, EventArgs e)
		{
			this.RootDirectoryChanged?.Invoke(sender, e);
		}

		public FileManagerCollection(string vmName)
		{
			obsBindingListAnyFiles = new ObservableCollectionEx<FileManagerDataSet>();
			obsBindingListAnyFilesReadOnly = new ReadOnlyObservableCollection<FileManagerDataSet>(obsBindingListAnyFiles);
			favouritesFolders = Settings.Instance.FavouritesFolders;
			anyVMCollection = MainEngine.Instance.AnyVMCollection;
			anyVMCollection.IsConnectedChanged += UpdateStateConnection;
			SetSource(vmName);
		}

		private void UpdateStateConnection(object sender, EventArgs e)
		{
			IsConnected = vmName == "Windows" || anyVMCollection.GetIsConnected(vmName);
		}

		public void AddRemoveFavouriteFolder()
		{
			if (!favouritesFolders.Contains(RootDirectoryFullName))
			{
				favouritesFolders.Add(RootDirectoryFullName);
			}
			else
			{
				favouritesFolders.Remove(RootDirectoryFullName);
			}
			favouritesFolders.Sort();
			Settings.Instance.Save();
		}

		public void RemoveFavouriteFolder(string name)
		{
			favouritesFolders.Remove(name);
			favouritesFolders.Sort();
			Settings.Instance.Save();
		}

		public void SetSource(string vmName)
		{
			this.vmName = vmName;
			if (vmName == "Windows")
			{
				anyVM = null;
				actions = null;
				drives = DriveInfoExW.GetDrives().Where((DriveInfoExW d) => d.IsReady).Select((DriveInfoExW d) => d.Name)
					.ToList();
			}
			else
			{
				anyVM = AnyVMMain.Instance.CreateVM(vmName);
				actions = new Actions(anyVM.Adb);
				drives = DriveInfoExA.GetDrives(actions).Select((DriveInfoExA d) => d.Name).ToList();
			}
			UpdateStateConnection(this, EventArgs.Empty);
		}

		public void SetRootDirectory(string path)
		{
			IDirectoryInfoEx directoryInfoEx = GenerateDirectoryInfoEx(path);
			if (IsConnected && !directoryInfoEx.Exists)
			{
				try
				{
					directoryInfoEx.Create();
				}
				catch (Exception value)
				{
					log.Error(value);
				}
			}
			RootDirectoryEx = GenerateDirectoryInfoEx(path);
			if (RootDirectoryFullName.StartsWith("/system") && IsConnected)
			{
				try
				{
					FileExA.Remount(actions);
				}
				catch (Exception value2)
				{
					log.Error(value2);
				}
			}
			LoadDataAsync();
		}

		public void SetSelectedRows(params string[] names)
		{
			OnSelectedNameChanged(this, new EventArgsParamsString(names));
		}

		public async void LoadDataAsync()
		{
			if (LoadingData)
			{
				return;
			}
			LoadingData = true;
			LoadData(await Task.Factory.StartNew(() =>
			{
				List<FileManagerDataSet> list = new List<FileManagerDataSet>();
				if (IsConnected)
				{
					IListInfo homeDir = RootDirectoryEx.GetHomeDir();
					if (homeDir.FullName != RootDirectoryFullName)
					{
						list.Add(new FileManagerDataSet(homeDir));
					}
					try
					{
						list.AddRange(RootDirectoryEx.GetListInfos().Select((IListInfo f) => new FileManagerDataSet(f)));
					}
					catch (Exception value)
					{
						log.Error(value);
					}
				}
				return list;
			}).ConfigureAwait(true));
			LoadingData = false;
		}

		private void LoadData(IEnumerable<FileManagerDataSet> list)
		{
			obsBindingListAnyFiles.Reload(list);
		}

		public long GetLength(string path)
		{
			return obsBindingListAnyFiles.FirstOrDefault((FileManagerDataSet f) => f.FullName == path)?.Length ?? (-1);
		}

		public int GetOwner(string path)
		{
			FileManagerDataSet fileManagerDataSet = obsBindingListAnyFiles.FirstOrDefault((FileManagerDataSet f) => f.FullName == path);
			if (fileManagerDataSet != null && !string.IsNullOrEmpty(fileManagerDataSet.Owner))
			{
				int.TryParse(fileManagerDataSet.Owner, out var result);
				return result;
			}
			return -1;
		}

		public int GetGroup(string path)
		{
			FileManagerDataSet fileManagerDataSet = obsBindingListAnyFiles.FirstOrDefault((FileManagerDataSet f) => f.FullName == path);
			if (fileManagerDataSet != null && !string.IsNullOrEmpty(fileManagerDataSet.Group))
			{
				int.TryParse(fileManagerDataSet.Group, out var result);
				return result;
			}
			return -1;
		}

		public string GetMode(string path)
		{
			return obsBindingListAnyFiles.FirstOrDefault((FileManagerDataSet f) => f.FullName == path)?.Attribute;
		}

		public List<Owner> GetListOwners()
		{
			return Owner.GetListOwners(anyVM.Adb);
		}

		public IFileDirInfoExA GenerateFileDirInfoExA(string path)
		{
			FileManagerDataSet fileManagerDataSet = obsBindingListAnyFiles.FirstOrDefault((FileManagerDataSet f) => f.FullName == path);
			if (fileManagerDataSet != null)
			{
				if (fileManagerDataSet.Length == -1)
				{
					return new DirectoryInfoExA(path, actions);
				}
				return new FileInfoExA(path, actions);
			}
			return null;
		}

		public IFileDirInfoEx GenerateFileDirInfoEx(string path)
		{
			FileManagerDataSet fileManagerDataSet = obsBindingListAnyFiles.FirstOrDefault((FileManagerDataSet f) => f.FullName == path);
			if (fileManagerDataSet != null)
			{
				if (fileManagerDataSet.Length == -1)
				{
					return GenerateDirectoryInfoEx(path);
				}
				return GenerateFileInfoEx(path);
			}
			return null;
		}

		public IDirectoryInfoEx GenerateDirectoryInfoEx(string path)
		{
			if (vmName == "Windows")
			{
				return new DirectoryInfoExW(path);
			}
			return new DirectoryInfoExA(path, actions);
		}

		public IFileInfoEx GenerateFileInfoEx(string path)
		{
			if (vmName == "Windows")
			{
				return new FileInfoExW(path);
			}
			return new FileInfoExA(path, actions);
		}

		public string PathCombine(params string[] paths)
		{
			if (vmName == "Windows")
			{
				return Path.Combine(paths);
			}
			return PathExA.Combine(paths);
		}

		public void Copy(string inOut, params IFileDirInfoEx[] paths)
		{
			OnCopyFile(this, new EventArgsFileOperation(inOut, paths));
		}

		public void Chown(string path, int owner, int group, bool recursively)
		{
			bool argument = false;
			try
			{
				IFileDirInfoExA fileDirInfoExA = GenerateFileDirInfoExA(path);
				if (fileDirInfoExA is FileInfoExA)
				{
					fileDirInfoExA.Chown(owner, group);
				}
				else if (fileDirInfoExA is DirectoryInfoExA directoryInfoExA)
				{
					directoryInfoExA.Chown(owner, group, recursively);
				}
				LoadDataAsync();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Chown:{0}:{1}", path, argument);
		}

		public void Chmod(string path, string mode, bool recursively)
		{
			bool argument = false;
			try
			{
				IFileDirInfoExA fileDirInfoExA = GenerateFileDirInfoExA(path);
				if (fileDirInfoExA is FileInfoExA)
				{
					fileDirInfoExA.Chmod(mode);
				}
				else if (fileDirInfoExA is DirectoryInfoExA directoryInfoExA)
				{
					directoryInfoExA.Chmod(mode, recursively);
				}
				LoadDataAsync();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Chmod:{0}:{1}", path, argument);
		}

		public void Chmod(string path, string modeDir, string modeFile)
		{
			bool argument = false;
			try
			{
				if (GenerateFileDirInfoExA(path) is DirectoryInfoExA directoryInfoExA)
				{
					directoryInfoExA.Chmod(modeDir, modeFile);
				}
				LoadDataAsync();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Chmod:{0}:{1}", path, argument);
		}

		public void Rename(string pathFrom, string pathTo)
		{
			bool argument = false;
			try
			{
				GenerateFileDirInfoEx(pathFrom).MoveTo(pathTo);
				LoadDataAsync();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Rename:{0}:{1}", pathTo, argument);
		}

		public void Delete(params string[] paths)
		{
			try
			{
				foreach (string text in paths)
				{
					GenerateFileDirInfoEx(text).DeleteToRecycle();
					log.Info("Delete:{0}:{1}", text, true);
				}
				LoadDataAsync();
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public void CreateDir(string path)
		{
			bool argument = false;
			try
			{
				IDirectoryInfoEx directoryInfoEx = GenerateDirectoryInfoEx(path);
				directoryInfoEx.Create();
				if (RootDirectoryEx is DirectoryInfoExA directoryInfoExA)
				{
					(directoryInfoEx as DirectoryInfoExA).Chown(directoryInfoExA.Owner, directoryInfoExA.Group);
				}
				LoadDataAsync();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Create directory:{0}:{1}", path, argument);
		}

		public void CreateFile(string path)
		{
			bool argument = false;
			try
			{
				IFileInfoEx fileInfoEx = GenerateFileInfoEx(path);
				fileInfoEx.Create();
				if (RootDirectoryEx is DirectoryInfoExA directoryInfoExA)
				{
					(fileInfoEx as FileInfoExA).Chown(directoryInfoExA.Owner, directoryInfoExA.Group);
				}
				LoadDataAsync();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Create file:{0}:{1}", path, argument);
		}

		public void Open(string path)
		{
			bool argument = false;
			try
			{
				GenerateFileInfoEx(path).Open();
				argument = true;
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			log.Info("Open:{0}:{1}", path, argument);
		}
	}
}
