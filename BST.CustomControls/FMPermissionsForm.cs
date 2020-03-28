using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using NLog;

namespace CustomControls
{
	public partial class FMPermissionsForm : XtraForm, INotifyPropertyChanged, ILanguage
	{
		private string modeOctal;

		private Permissions modePerm;

		private Logger log = LogManager.GetCurrentClassLogger();

		public bool Recursively { get; set; }

		public bool DontSetExecute { get; set; }

		public string ModeOctal
		{
			get
			{
				return modeOctal;
			}
			set
			{
				if (!(value == modeOctal))
				{
					modeOctal = value;
					OnPropertyChanged("ModeOctal");
				}
			}
		}

		public string ModeOctalFile
		{
			get
			{
				if (DontSetExecute)
				{
					return Convert.ToString(Convert.ToInt32(modePerm.Remove(Permissions.OwnerExecute).Remove(Permissions.GroupExecute).Remove(Permissions.OtherExecute)), 8);
				}
				return ModeOctal;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void OnPropertyChanged([CallerMemberName] string name = null)
		{
			if (this.PropertyChanged != null)
			{
				this.InvokeEx(() =>
				{
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
				});
			}
		}

		public FMPermissionsForm(string fileName, string mode, bool isFolder)
		{
			InitializeComponent();
			modePerm = ConvertStringModeToPermissions(mode);
			teName.Text = fileName;
			ceIncludeSubfolders.Visible = isFolder;
			base.Load += FMNameForm_Load;
			LanguageHelper.Instance.Refresh(this);
		}

		private void FMNameForm_Load(object sender, EventArgs e)
		{
			int num = 12;
			for (int i = 0; i < num; i++)
			{
				CheckEdit ce = FindCheckEditByTag(i);
				Permissions ceCurrentPerm = (Permissions)(1 << num - i - 1);
				ce.CheckedChanged += (o, ev) =>
				{
					modePerm = (ce.Checked ? modePerm.Set(ceCurrentPerm) : modePerm.Remove(ceCurrentPerm));
					ModeOctal = Convert.ToString(Convert.ToInt32(modePerm), 8);
				};
				ce.Checked = modePerm.IsSet(ceCurrentPerm);
			}
			ceIncludeSubfolders.DataBindings.Add("Checked", this, "Recursively");
			ceIncludeSubfolders.CheckedChanged += CeIncludeSubfolders_CheckedChanged;
			ceDontSetExecute.DataBindings.Add("Visible", ceIncludeSubfolders, "Checked");
			ceDontSetExecute.DataBindings.Add("Checked", this, "DontSetExecute");
			ceDontSetExecute.CheckedChanged += CeDontSetExecute_CheckedChanged;
			teModeOctal.DataBindings.Add("Text", this, "ModeOctal", false, DataSourceUpdateMode.OnPropertyChanged);
			teModeOctalFile.DataBindings.Add("Text", this, "ModeOctalFile", false, DataSourceUpdateMode.OnPropertyChanged);
			teModeOctalFile.DataBindings.Add("Visible", ceDontSetExecute, "Checked", false, DataSourceUpdateMode.OnPropertyChanged);
		}

		private void CeDontSetExecute_CheckedChanged(object sender, EventArgs e)
		{
			DontSetExecute = (sender as CheckEdit).Checked;
			OnPropertyChanged("ModeOctalFile");
		}

		private void CeIncludeSubfolders_CheckedChanged(object sender, EventArgs e)
		{
			Recursively = (sender as CheckEdit).Checked;
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}

		private CheckEdit FindCheckEditByTag(int index)
		{
			foreach (object control in base.Controls)
			{
				if (control is CheckEdit checkEdit && checkEdit.Tag != null && checkEdit.Tag.ToString() == index.ToString())
				{
					return checkEdit;
				}
			}
			return null;
		}

		private Permissions ConvertStringModeToPermissions(string modeString)
		{
			Permissions permissions = Permissions.None;
			if (modeString.Length != 10)
			{
				return permissions;
			}
			int num = 9;
			char[] array = modeString.ToCharArray(1, num);
			for (int i = 0; i < num; i++)
			{
				if (array[i] == 'r' || array[i] == 'w' || array[i] == 'x' || array[i] == 's' || array[i] == 't')
				{
					permissions = (Permissions)((int)permissions | (1 << num - i - 1));
				}
			}
			if (array[8] == 'T' || array[8] == 't')
			{
				permissions |= Permissions.StickyBit;
			}
			if (array[2] == 'S' || array[2] == 's')
			{
				permissions |= Permissions.SetUid;
			}
			if (array[5] == 'S' || array[5] == 's')
			{
				permissions |= Permissions.SetGid;
			}
			log.Debug("Permissions:{0}", permissions);
			return permissions;
		}
	}
}
