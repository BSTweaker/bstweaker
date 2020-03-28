using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Engine;

namespace CustomControls
{
	public partial class FMOwnerForm : XtraForm, ILanguage
	{
		private int owner;

		private int group;

		private bool recursive;

		private List<Owner> owners;

		public int Own
		{
			get
			{
				return owner;
			}
			private set
			{
				owner = value;
			}
		}

		public int Group
		{
			get
			{
				return group;
			}
			private set
			{
				group = value;
			}
		}

		public bool Recursively
		{
			get
			{
				return recursive;
			}
			private set
			{
				recursive = value;
			}
		}

		public FMOwnerForm(string fileName, List<Owner> owners, bool isFolder, int owner, int group)
		{
			InitializeComponent();
			this.owners = owners;
			Own = owner;
			Group = group;
			teName.Text = fileName;
			ceIncludeSubfolders.Visible = isFolder;
			base.Load += FMNameForm_Load;
			LanguageHelper.Instance.Refresh(this);
		}

		private void FMNameForm_Load(object sender, EventArgs e)
		{
			lookUpEdit1.Focus();
			lookUpEdit1.Properties.DataSource = owners;
			lookUpEdit1.Properties.DisplayMember = "Uid";
			lookUpEdit1.Properties.ValueMember = "Uid";
			lookUpEdit1.EditValue = Own;
			lookUpEdit1.EditValueChanged += LookUpEdit1_EditValueChanged;
			lookUpEdit2.Properties.DataSource = owners;
			lookUpEdit2.Properties.DisplayMember = "Uid";
			lookUpEdit2.Properties.ValueMember = "Uid";
			lookUpEdit2.EditValue = Group;
			lookUpEdit2.EditValueChanged += LookUpEdit2_EditValueChanged;
			ceIncludeSubfolders.Checked = Recursively;
			ceIncludeSubfolders.CheckedChanged += CeIncludeSubfolders_CheckedChanged;
		}

		private void CeIncludeSubfolders_CheckedChanged(object sender, EventArgs e)
		{
			Recursively = (sender as CheckEdit).Checked;
		}

		private void LookUpEdit2_EditValueChanged(object sender, EventArgs e)
		{
			Group = Convert.ToInt32((sender as LookUpEdit).EditValue);
		}

		private void LookUpEdit1_EditValueChanged(object sender, EventArgs e)
		{
			Own = Convert.ToInt32((sender as LookUpEdit).EditValue);
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}
	}
}
