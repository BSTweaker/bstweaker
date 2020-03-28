using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CustomControls.Helpers;
using CustomControls.Properties;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Engine;
using FileEx;
using FileManager;
using NLog;

namespace CustomControls
{
	public partial class FilePanelControl : XtraUserControl, INotifyPropertyChanged
	{
		public EventHandler<EventArgs> FocusedPanelChanged;

		internal FileManagerCollection FmCollection;

		private FilePanelHelperGrid grid;

		private bool isEnabled;

		private readonly object _syncObject = new object();

		private Logger log = LogManager.GetCurrentClassLogger();

		private Image starEmpty;

		private Image starFilled;

		public bool IsEnabled
		{
			get
			{
				return isEnabled;
			}
			internal set
			{
				lock (_syncObject)
				{
					if (value != isEnabled)
					{
						isEnabled = value;
						OnPropertyChanged("IsEnabled");
					}
				}
			}
		}

		public string RootDirectory
		{
			get
			{
				bool flag = FmCollection.FavouritesFoldersSource.Any((FileManagerCollection.Favourite f) => f.Path == FmCollection.RootDirectoryFullName);
				sbFavourites.ImageOptions.Image = (flag ? starFilled : starEmpty);
				return FmCollection.RootDirectoryFullName;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		internal void OnFocusedPanelChanged()
		{
			FocusedPanelChanged?.Invoke(this, EventArgs.Empty);
		}

		internal void OnPropertyChanged([CallerMemberName] string name = null)
		{
			if (this.PropertyChanged != null)
			{
				this.InvokeEx(() =>
				{
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
				});
			}
		}

		public FilePanelControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		private void OnLoad(object sender, EventArgs e)
		{
			sbFMRefresh.ImageOptions.Image = Resources.restart_16x16.ChangeColor(ThemeSource.Instance.MyHighlightColor);
			starEmpty = Resources.star_empty_16x16.ChangeColor(ThemeSource.Instance.MyHighlightColor);
			starFilled = Resources.star_filled_16x16.ChangeColor(ThemeSource.Instance.MyHighlightColor);
		}

		public void SetSource(FileManagerCollection fmCollection)
		{
			FmCollection = fmCollection;
			if (fmCollection != null)
			{
				grid = new FilePanelHelperGrid(this);
				sbFMRefresh.DataBindings.Add("Enabled", this, "IsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				flpDrives.DataBindings.Add("Enabled", this, "IsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
				teRootDirectory.DataBindings.Add("Text", this, "RootDirectory", false, DataSourceUpdateMode.OnPropertyChanged);
				new FilePanelHelper(this);
				new FilePanelHelperMenu(this);
				new FilePanelHelperHot(this, grid);
				Init();
				lueFavouritesFolders.Properties.CloseUp += Properties_CloseUp;
				lueFavouritesFolders.Properties.DataSource = fmCollection.FavouritesFoldersSource;
				lueFavouritesFolders.Properties.ValueMember = "Path";
				lueFavouritesFolders.Properties.DisplayMember = "Name";
			}
		}

		private void Properties_CloseUp(object sender, CloseUpEventArgs e)
		{
			_ = e.PressedButton;
			if (e.AcceptValue)
			{
				string text = e.Value.ToString();
				if (!string.IsNullOrEmpty(text) && text != FmCollection.RootDirectoryFullName)
				{
					grid.KeepFocus = true;
					FmCollection.SetRootDirectory(text);
				}
			}
		}

		private void Properties_EditValueChanged(object sender, EventArgs e)
		{
		}

		internal void Init()
		{
			SuspendLayout();
			flpDrives.Controls.Clear();
			foreach (string drive in FmCollection.Drives)
			{
				CustomSimpleButton customSimpleButton = new CustomSimpleButton
				{
					Text = drive,
					AutoSize = true,
					AllowFocus = false,
					Margin = new Padding(0, 1, 6, 1),
					Padding = new Padding(3, 0, 3, 0)
				};
				customSimpleButton.Click += (o, ev) =>
				{
					grid.KeepFocus = true;
					FmCollection.SetRootDirectory(drive);
				};
				flpDrives.Controls.Add(customSimpleButton);
			}
			gridView1.Columns["Owner"].Visible = FmCollection.VmName != "Windows";
			gridView1.Columns["Group"].Visible = FmCollection.VmName != "Windows";
			gridView1.Columns["Attribute"].Visible = FmCollection.VmName != "Windows";
			lueFavouritesFolders.Properties.DataSource = FmCollection.FavouritesFoldersSource;
			ResumeLayout();
			OnPropertyChanged("RootDirectory");
			gridControl1.Focus();
		}

		internal void sbFMOpen_Click(object sender, EventArgs e)
		{
			if (grid.GetSingleFocusedCell(out var path, out var name, out var length, out var _))
			{
				Open(path, name, length);
			}
		}

		internal void Open(string path, string name, long length)
		{
			if (length == -1)
			{
				if (name == "..")
				{
					grid.ForFocusNames = new List<string> { FmCollection.RootDirectoryName };
				}
				grid.KeepFocus = true;
				FmCollection.SetRootDirectory(path);
			}
			else
			{
				FmCollection.Open(path);
			}
		}

		internal void sbFMRefresh_Click(object sender, EventArgs e)
		{
			if (grid.GetSelectedCellsNames(out var names))
			{
				grid.ForFocusNames = names.ToList();
			}
			grid.KeepFocus = true;
			FmCollection.SetRootDirectory(RootDirectory);
		}

		internal void sbFMMove_Click(object sender, EventArgs e)
		{
		}

		internal void CreateFileFolder(bool file)
		{
			grid.GetSingleFocusedCell(out var _, out var name, out var _, out var _);
			string text = (file ? LanguageHelper.GetStaticText("Static.FMCreateFileTitle") : LanguageHelper.GetStaticText("Static.FMCreateFolderTitle"));
			FMNameForm fMNameForm = new FMNameForm(FmCollection.VmName)
			{
				Text = text
			};
			fMNameForm.FileName = ((name == null || name == "..") ? "" : name);
			fMNameForm.ShowDialog();
			if (fMNameForm.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(fMNameForm.FileName))
			{
				string text2 = fMNameForm.FileName.Trim();
				grid.ForFocusNames = new List<string> { text2 };
				string path2 = FmCollection.PathCombine(RootDirectory, text2);
				grid.KeepFocus = true;
				if (file)
				{
					FmCollection.CreateFile(path2);
				}
				else
				{
					FmCollection.CreateDir(path2);
				}
			}
			else
			{
				gridControl1.Focus();
			}
		}

		internal void sbFMRename_Click(object sender, EventArgs e)
		{
			grid.GetSingleFocusedCell(out var path, out var name, out var _, out var _);
			if (name == null || name == "..")
			{
				return;
			}
			FMNameForm fMNameForm = new FMNameForm(FmCollection.VmName)
			{
				Text = LanguageHelper.GetStaticText("Static.FMRenameTitle")
			};
			fMNameForm.FileName = name;
			fMNameForm.ShowDialog();
			if (fMNameForm.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(fMNameForm.FileName))
			{
				string text = fMNameForm.FileName.Trim();
				if (text != name)
				{
					grid.KeepFocus = true;
					grid.ForFocusNames = new List<string> { text };
					FmCollection.Rename(path, FmCollection.PathCombine(RootDirectory, text));
				}
			}
			gridControl1.Focus();
		}

		internal void sbFMDelete_Click(object sender, EventArgs e)
		{
			if (grid.GetSelectedCells(out var paths, out grid.ForFocusId))
			{
				grid.KeepFocus = true;
				FmCollection.Delete(paths);
			}
		}

		internal void sbFMCopy_Click(object sender, EventArgs e)
		{
			if (grid.GetSelectedCells(out var paths, out var _))
			{
				IFileDirInfoEx[] paths2 = paths.Select((string p) => FmCollection.GenerateFileDirInfoEx(p)).ToArray();
				FmCollection.Copy("out", paths2);
				gridControl1.Focus();
			}
		}

		internal void sbFMCreateFolder_Click(object sender, EventArgs e)
		{
			CreateFileFolder(Control.ModifierKeys == Keys.Shift);
		}

		internal void sbFMCreateFile_Click(object sender, EventArgs e)
		{
			CreateFileFolder(Control.ModifierKeys == Keys.Shift);
		}

		private void sbFavourites_Click(object sender, EventArgs e)
		{
			FmCollection.AddRemoveFavouriteFolder();
			lueFavouritesFolders.Properties.DataSource = FmCollection.FavouritesFoldersSource;
			OnPropertyChanged("RootDirectory");
		}

		internal void bbiChangeOwner_ItemClick(object sender, ItemClickEventArgs e)
		{
			grid.GetSingleFocusedCell(out var path, out var name, out var _, out var _);
			if (name == null || name == "..")
			{
				return;
			}
			int owner = FmCollection.GetOwner(path);
			int num = FmCollection.GetGroup(path);
			bool isFolder = FmCollection.GetLength(path) == -1;
			bool flag = false;
			if (owner == -1 || num == -1)
			{
				return;
			}
			List<Owner> listOwners = FmCollection.GetListOwners();
			FMOwnerForm fMOwnerForm = new FMOwnerForm(name, listOwners, isFolder, owner, num)
			{
				Text = LanguageHelper.GetStaticText("Static.FMChangeOwnerTitle")
			};
			fMOwnerForm.ShowDialog();
			if (fMOwnerForm.DialogResult == DialogResult.OK)
			{
				grid.KeepFocus = true;
				grid.ForFocusNames = new List<string> { name };
				if (owner != fMOwnerForm.Own || num != fMOwnerForm.Group || flag != fMOwnerForm.Recursively)
				{
					owner = fMOwnerForm.Own;
					num = fMOwnerForm.Group;
					flag = fMOwnerForm.Recursively;
					FmCollection.Chown(path, owner, num, flag);
				}
			}
			gridControl1.Focus();
		}

		internal void bbiChangePermissions_ItemClick(object sender, ItemClickEventArgs e)
		{
			grid.GetSingleFocusedCell(out var path, out var name, out var _, out var _);
			if (name == null || name == "..")
			{
				return;
			}
			string mode = FmCollection.GetMode(path);
			bool isFolder = FmCollection.GetLength(path) == -1;
			if (string.IsNullOrEmpty(mode))
			{
				return;
			}
			FMPermissionsForm fMPermissionsForm = new FMPermissionsForm(name, mode, isFolder)
			{
				Text = LanguageHelper.GetStaticText("Static.FMChangePermissionsTitle")
			};
			fMPermissionsForm.ShowDialog();
			if (fMPermissionsForm.DialogResult == DialogResult.OK)
			{
				grid.KeepFocus = true;
				grid.ForFocusNames = new List<string> { name };
				if (fMPermissionsForm.DontSetExecute)
				{
					string modeOctal = fMPermissionsForm.ModeOctal;
					string modeOctalFile = fMPermissionsForm.ModeOctalFile;
					FmCollection.Chmod(path, modeOctal, modeOctalFile);
				}
				else
				{
					string modeOctal2 = fMPermissionsForm.ModeOctal;
					bool recursively = fMPermissionsForm.Recursively;
					FmCollection.Chmod(path, modeOctal2, recursively);
				}
			}
			gridControl1.Focus();
		}
	}
}
