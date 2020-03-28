using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Engine;
using FileEx;
using NLog;

namespace FileManager
{
	public class FileManagerEngine
	{
		private readonly FileManagerCollection leftPanel;

		private readonly FileManagerCollection rightPanel;

		private static Dictionary<string, string> vmNames;

		private int _syncEvent;

		private Logger log = LogManager.GetCurrentClassLogger();

		public static Dictionary<string, string> VmNames
		{
			get
			{
				if (vmNames == null)
				{
					vmNames = new Dictionary<string, string> { ["Windows"] = "Windows" };
					MainEngine.Instance.AnyVMCollection.GetVmsList.ForEach((string v) =>
					{
						vmNames[v] = MainEngine.Instance.AnyVMCollection.GetInfo(v).Title;
					});
				}
				return vmNames;
			}
		}

		public FileManagerCollection LeftPanel => leftPanel;

		public FileManagerCollection RightPanel => rightPanel;

		public event EventHandler<EventArgsFileCallback> CopyFileStart;

		public event EventHandler<EventArgs> CopyFileEnd;

		public event EventHandler<EventArgsTotalFileProgress> TotalProgressChanged;

		private void OnTotalProgressChanged(object sender, EventArgsTotalFileProgress e)
		{
			this.TotalProgressChanged?.Invoke(sender, e);
		}

		private void OnCopyFileStart(object sender, EventArgsFileCallback e)
		{
			this.CopyFileStart?.Invoke(sender, e);
		}

		private void OnCopyFileEnd(object sender, EventArgs e)
		{
			this.CopyFileEnd?.Invoke(sender, e);
		}

		public FileManagerEngine()
		{
			vmNames = null;
			EngineInitHelper engineInitHelper = new EngineInitHelper();
			string initPathLeft = engineInitHelper.GetInitPathLeft();
			string initPathRight = engineInitHelper.GetInitPathRight();
			leftPanel = new FileManagerCollection(engineInitHelper.GetVmName(initPathLeft));
			leftPanel.SetRootDirectory(initPathLeft);
			rightPanel = new FileManagerCollection(engineInitHelper.GetVmName(initPathRight));
			rightPanel.SetRootDirectory(initPathRight);
		}

		public async void CopyFileOperation(FileManagerCollection fmDestination, IFileDirInfoEx[] paths, bool overwriteFile)
		{
			FileManagerEngineCopy fmEngineCopy = new FileManagerEngineCopy();
			_syncEvent = 0;
			fmEngineCopy.TotalProgressChanged += (object o, EventArgsTotalFileProgress ev) =>
			{
				if (_syncEvent == 0)
				{
					OnTotalProgressChanged(o, ev);
				}
			};
			CancellationTokenSource cts = new CancellationTokenSource();
			Task task = Task.Factory.StartNew(() =>
			{
				log.Info("Calculate total count");
				int totalCount = paths.Sum((IFileDirInfoEx p) =>
				{
					if (p is IFileInfoEx)
					{
						return 1;
					}
					return (p is IDirectoryInfoEx directoryInfoEx) ? directoryInfoEx.GetFilesCount(SearchOption.AllDirectories) : 0;
				});
				fmEngineCopy.SetTotalCount(totalCount);
				fmEngineCopy.OverwriteExist = overwriteFile;
				fmEngineCopy.Copy(paths, fmDestination.RootDirectoryEx, cts.Token);
				Interlocked.Increment(ref _syncEvent);
				OnCopyFileEnd(this, EventArgs.Empty);
			});
			if (_syncEvent == 0)
			{
				OnCopyFileStart(this, new EventArgsFileCallback(() =>
				{
					cts.Cancel();
				}));
			}
			await task;
			fmDestination.SetSelectedRows(paths.Select((IFileDirInfoEx f) => f.Name).ToArray());
			fmDestination.LoadDataAsync();
		}

		public void SaveOnExit()
		{
			Settings.Instance.FmLastPathRight = RightPanel.RootDirectoryFullName;
			Settings.Instance.FmLastPathLeft = LeftPanel.RootDirectoryFullName;
			Settings.Instance.Save();
		}
	}
}
