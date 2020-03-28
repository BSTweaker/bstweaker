using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Engine;
using FileManager;
using NLog;

namespace CustomControls
{
	public partial class FileManagerControl : XtraUserControl, INotifyPropertyChanged
	{
		private FileManagerEngine engine;

		private FMProgressForm form;

		private Logger log = LogManager.GetCurrentClassLogger();

		private object _syncObject = new object();

		private FilePanelControl focusedPanel;

		private bool isEnabled;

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

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged([CallerMemberName] string name = null)
		{
			if (this.PropertyChanged != null)
			{
				this.InvokeEx(() =>
				{
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
				});
			}
		}

		public FileManagerControl()
		{
			InitializeComponent();
			if (!base.DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				base.Load += OnLoad;
			}
		}

		public void OnClose()
		{
			engine.SaveOnExit();
		}

		private void OnLoad(object sender, EventArgs e)
		{
			engine = new FileManagerEngine();
			filePanelControl1.SetSource(engine.LeftPanel);
			this.filePanelControl2.SetSource(engine.RightPanel);
			engine.CopyFileEnd += Engine_CopyFileEnd;
			engine.CopyFileStart += Fm_CopyFileStart;
			engine.LeftPanel.CopyFileOperation += CopyFileOperation;
			engine.RightPanel.CopyFileOperation += CopyFileOperation;
			FilePanelControl filePanelControl = filePanelControl1;
			filePanelControl.FocusedPanelChanged = (EventHandler<EventArgs>)Delegate.Combine(filePanelControl.FocusedPanelChanged, new EventHandler<EventArgs>(FilePanelControl1_FocusedPanelChanged));
			FilePanelControl filePanelControl2 = this.filePanelControl2;
			filePanelControl2.FocusedPanelChanged = (EventHandler<EventArgs>)Delegate.Combine(filePanelControl2.FocusedPanelChanged, new EventHandler<EventArgs>(FilePanelControl1_FocusedPanelChanged));
			engine.LeftPanel.LoadingDataChanged += UpdateState;
			engine.RightPanel.LoadingDataChanged += UpdateState;
			sbFMDelete.MouseEnter += (P_0, P_1) =>
			{
				sbFMDelete.ForeColor = Color.Red;
			};
			sbFMDelete.MouseLeave += (o, ev) =>
			{
				sbFMDelete.ForeColor = CommonSkins.GetSkin(UserLookAndFeel.Default).Colors["ControlText"];
			};
			lcItemFile.Visibility = LayoutVisibility.Never;
			base.Parent.KeyDown += FileManagerForm_KeyDown;
			base.Parent.KeyUp += FileManagerForm_KeyUp;
			layCtrlBottomButton.DataBindings.Add("Enabled", this, "IsEnabled", false, DataSourceUpdateMode.OnPropertyChanged);
		}

		private void UpdateState(object sender, EventArgs e)
		{
			if (sender is FileManagerCollection fileManagerCollection)
			{
				IsEnabled = !fileManagerCollection.LoadingData;
			}
		}

		private void FileManagerForm_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.KeyCode)
			{
			case Keys.ShiftKey:
				lcItemFolder.Visibility = LayoutVisibility.Never;
				lcItemFile.Visibility = LayoutVisibility.Always;
				break;
			case Keys.Tab:
				base.Controls.Find("gridControl1", true).FirstOrDefault((Control c) => !c.Focused)?.Focus();
				break;
			case Keys.F2:
				focusedPanel?.sbFMRename_Click(sender, e);
				break;
			case Keys.Return:
			case Keys.F3:
				focusedPanel?.sbFMOpen_Click(sender, e);
				e.Handled = true;
				break;
			case Keys.F5:
				focusedPanel?.sbFMCopy_Click(sender, e);
				break;
			case Keys.F6:
				focusedPanel?.sbFMMove_Click(sender, e);
				break;
			case Keys.F7:
				focusedPanel?.CreateFileFolder(Control.ModifierKeys == Keys.Shift);
				break;
			case Keys.Delete:
			case Keys.F8:
				focusedPanel?.sbFMDelete_Click(sender, e);
				break;
			}
		}

		private void FileManagerForm_KeyUp(object sender, KeyEventArgs e)
		{
			lcItemFolder.Visibility = LayoutVisibility.Always;
			lcItemFile.Visibility = LayoutVisibility.Never;
		}

		private void FilePanelControl1_FocusedPanelChanged(object sender, EventArgs e)
		{
			focusedPanel = sender as FilePanelControl;
		}

		private void CopyFileOperation(object sender, EventArgsFileOperation e)
		{
			if (e.Paths != null && e.Paths.Length != 0)
			{
				FileManagerCollection fileManagerCollection = ((!sender.Equals(engine.LeftPanel)) ? ((e.InOut == "in") ? engine.RightPanel : engine.LeftPanel) : ((e.InOut == "in") ? engine.LeftPanel : engine.RightPanel));
				FMCopyForm fMCopyForm = new FMCopyForm(fileManagerCollection.VmName);
				fMCopyForm.DirectoryName = fileManagerCollection.RootDirectoryFullName;
				fMCopyForm.ShowDialog();
				if (fMCopyForm.DialogResult == DialogResult.OK)
				{
					bool overwrite = fMCopyForm.Overwrite;
					engine.CopyFileOperation(fileManagerCollection, e.Paths, overwrite);
				}
			}
		}

		private void Engine_CopyFileEnd(object sender, EventArgs e)
		{
			this.InvokeEx(() =>
			{
				form.Close();
			});
		}

		private void Fm_CopyFileStart(object sender, EventArgsFileCallback e)
		{
			form = new FMProgressForm(engine, e.ActionStop);
			form.ShowDialog();
		}

		private void sbFMRename_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMRename_Click(sender, e);
		}

		private void sbFMOpen_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMOpen_Click(sender, e);
		}

		private void sbFMCopy_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMCopy_Click(sender, e);
		}

		private void sbFMMove_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMMove_Click(sender, e);
		}

		private void sbFMCreateFolder_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMCreateFolder_Click(sender, e);
		}

		private void sbFMCreateFile_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMCreateFile_Click(sender, e);
		}

		private void sbFMDelete_Click(object sender, EventArgs e)
		{
			focusedPanel?.sbFMDelete_Click(sender, e);
		}
	}
}
