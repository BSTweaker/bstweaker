using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using bs2;

namespace BlueStacksTweaker5
{
	partial class FormFolderFileDialog
	{
		private IContainer components;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlueStacksTweaker5.FormFolderFileDialog));
			this.textBoxFolderFileName = new System.Windows.Forms.TextBox();
			this.labelDialogName = new System.Windows.Forms.Label();
			this.buttonDialogOk = new System.Windows.Forms.Button();
			this.buttonDialogCancel = new System.Windows.Forms.Button();
			this.comboBoxOwners = new System.Windows.Forms.ComboBox();
			this.comboBoxGroups = new System.Windows.Forms.ComboBox();
			this.labelDialogOwner = new System.Windows.Forms.Label();
			this.labelDialogGroup = new System.Windows.Forms.Label();
			this.checkBoxDialogIncludeSubfolderOwner = new System.Windows.Forms.CheckBox();
			this.panelOwner = new System.Windows.Forms.Panel();
			this.panelPermissions = new System.Windows.Forms.Panel();
			this.labelOctalMode = new System.Windows.Forms.Label();
			this.checkBoxDontSetExecuteChild = new System.Windows.Forms.CheckBox();
			this.checkBoxDialogIncludeSubfolderPerm = new System.Windows.Forms.CheckBox();
			this.labelDialogOctal = new System.Windows.Forms.Label();
			this.checkBoxSticky = new System.Windows.Forms.CheckBox();
			this.checkBoxOtE = new System.Windows.Forms.CheckBox();
			this.checkBoxGrE = new System.Windows.Forms.CheckBox();
			this.checkBoxGID = new System.Windows.Forms.CheckBox();
			this.checkBoxOtW = new System.Windows.Forms.CheckBox();
			this.checkBoxOwE = new System.Windows.Forms.CheckBox();
			this.checkBoxGrW = new System.Windows.Forms.CheckBox();
			this.checkBoxUID = new System.Windows.Forms.CheckBox();
			this.checkBoxOtR = new System.Windows.Forms.CheckBox();
			this.checkBoxOwW = new System.Windows.Forms.CheckBox();
			this.checkBoxGrR = new System.Windows.Forms.CheckBox();
			this.checkBoxOwR = new System.Windows.Forms.CheckBox();
			this.labelDialogExecute = new System.Windows.Forms.Label();
			this.labelDialogWrite = new System.Windows.Forms.Label();
			this.labelSticky = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.labelDialogOthers = new System.Windows.Forms.Label();
			this.labelDialogGroupPerm = new System.Windows.Forms.Label();
			this.labelDialogOwnerPerm = new System.Windows.Forms.Label();
			this.labelDialogRead = new System.Windows.Forms.Label();
			this.panelAccept = new System.Windows.Forms.Panel();
			this.labelDialogAccept = new System.Windows.Forms.Label();
			this.buttonDialogYesAll = new System.Windows.Forms.Button();
			this.panelOwner.SuspendLayout();
			this.panelPermissions.SuspendLayout();
			this.panelAccept.SuspendLayout();
			base.SuspendLayout();
			this.textBoxFolderFileName.Location = new System.Drawing.Point(15, 33);
			this.textBoxFolderFileName.Name = "textBoxFolderFileName";
			this.textBoxFolderFileName.Size = new System.Drawing.Size(360, 20);
			this.textBoxFolderFileName.TabIndex = 0;
			this.textBoxFolderFileName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBoxFolderFileName_KeyPress);
			this.labelDialogName.AutoSize = true;
			this.labelDialogName.Location = new System.Drawing.Point(12, 9);
			this.labelDialogName.Name = "labelDialogName";
			this.labelDialogName.Size = new System.Drawing.Size(35, 13);
			this.labelDialogName.TabIndex = 1;
			this.labelDialogName.Text = "Name";
			this.buttonDialogOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.buttonDialogOk.Location = new System.Drawing.Point(15, 318);
			this.buttonDialogOk.Name = "buttonDialogOk";
			this.buttonDialogOk.Size = new System.Drawing.Size(75, 23);
			this.buttonDialogOk.TabIndex = 1;
			this.buttonDialogOk.Text = "Yes";
			this.buttonDialogOk.UseVisualStyleBackColor = true;
			this.buttonDialogCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.buttonDialogCancel.Location = new System.Drawing.Point(300, 318);
			this.buttonDialogCancel.Name = "buttonDialogCancel";
			this.buttonDialogCancel.Size = new System.Drawing.Size(75, 23);
			this.buttonDialogCancel.TabIndex = 2;
			this.buttonDialogCancel.Text = "Cancel";
			this.buttonDialogCancel.UseVisualStyleBackColor = true;
			this.comboBoxOwners.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBoxOwners.FormattingEnabled = true;
			this.comboBoxOwners.Location = new System.Drawing.Point(138, 3);
			this.comboBoxOwners.Name = "comboBoxOwners";
			this.comboBoxOwners.Size = new System.Drawing.Size(219, 21);
			this.comboBoxOwners.TabIndex = 0;
			this.comboBoxGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBoxGroups.FormattingEnabled = true;
			this.comboBoxGroups.Location = new System.Drawing.Point(138, 29);
			this.comboBoxGroups.Name = "comboBoxGroups";
			this.comboBoxGroups.Size = new System.Drawing.Size(219, 21);
			this.comboBoxGroups.TabIndex = 1;
			this.labelDialogOwner.AutoSize = true;
			this.labelDialogOwner.Location = new System.Drawing.Point(3, 7);
			this.labelDialogOwner.Name = "labelDialogOwner";
			this.labelDialogOwner.Size = new System.Drawing.Size(38, 13);
			this.labelDialogOwner.TabIndex = 5;
			this.labelDialogOwner.Text = "Owner";
			this.labelDialogOwner.TextChanged += new System.EventHandler(labelDialogOwner_TextChanged);
			this.labelDialogGroup.AutoSize = true;
			this.labelDialogGroup.Location = new System.Drawing.Point(3, 33);
			this.labelDialogGroup.Name = "labelDialogGroup";
			this.labelDialogGroup.Size = new System.Drawing.Size(36, 13);
			this.labelDialogGroup.TabIndex = 6;
			this.labelDialogGroup.Text = "Group";
			this.labelDialogGroup.TextChanged += new System.EventHandler(labelDialogGroup_TextChanged);
			this.checkBoxDialogIncludeSubfolderOwner.AutoSize = true;
			this.checkBoxDialogIncludeSubfolderOwner.Location = new System.Drawing.Point(6, 62);
			this.checkBoxDialogIncludeSubfolderOwner.Name = "checkBoxDialogIncludeSubfolderOwner";
			this.checkBoxDialogIncludeSubfolderOwner.Size = new System.Drawing.Size(163, 17);
			this.checkBoxDialogIncludeSubfolderOwner.TabIndex = 7;
			this.checkBoxDialogIncludeSubfolderOwner.Text = "Set on all subfolders and files";
			this.checkBoxDialogIncludeSubfolderOwner.UseVisualStyleBackColor = true;
			this.checkBoxDialogIncludeSubfolderOwner.TextChanged += new System.EventHandler(checkBoxDialogIncludeSubfolderOwner_TextChanged);
			this.panelOwner.Controls.Add(this.labelDialogOwner);
			this.panelOwner.Controls.Add(this.checkBoxDialogIncludeSubfolderOwner);
			this.panelOwner.Controls.Add(this.comboBoxOwners);
			this.panelOwner.Controls.Add(this.labelDialogGroup);
			this.panelOwner.Controls.Add(this.comboBoxGroups);
			this.panelOwner.Location = new System.Drawing.Point(15, 59);
			this.panelOwner.Name = "panelOwner";
			this.panelOwner.Size = new System.Drawing.Size(360, 85);
			this.panelOwner.TabIndex = 8;
			this.panelOwner.Visible = false;
			this.panelPermissions.Controls.Add(this.labelOctalMode);
			this.panelPermissions.Controls.Add(this.checkBoxDontSetExecuteChild);
			this.panelPermissions.Controls.Add(this.checkBoxDialogIncludeSubfolderPerm);
			this.panelPermissions.Controls.Add(this.labelDialogOctal);
			this.panelPermissions.Controls.Add(this.checkBoxSticky);
			this.panelPermissions.Controls.Add(this.checkBoxOtE);
			this.panelPermissions.Controls.Add(this.checkBoxGrE);
			this.panelPermissions.Controls.Add(this.checkBoxGID);
			this.panelPermissions.Controls.Add(this.checkBoxOtW);
			this.panelPermissions.Controls.Add(this.checkBoxOwE);
			this.panelPermissions.Controls.Add(this.checkBoxGrW);
			this.panelPermissions.Controls.Add(this.checkBoxUID);
			this.panelPermissions.Controls.Add(this.checkBoxOtR);
			this.panelPermissions.Controls.Add(this.checkBoxOwW);
			this.panelPermissions.Controls.Add(this.checkBoxGrR);
			this.panelPermissions.Controls.Add(this.checkBoxOwR);
			this.panelPermissions.Controls.Add(this.labelDialogExecute);
			this.panelPermissions.Controls.Add(this.labelDialogWrite);
			this.panelPermissions.Controls.Add(this.labelSticky);
			this.panelPermissions.Controls.Add(this.label8);
			this.panelPermissions.Controls.Add(this.label7);
			this.panelPermissions.Controls.Add(this.labelDialogOthers);
			this.panelPermissions.Controls.Add(this.labelDialogGroupPerm);
			this.panelPermissions.Controls.Add(this.labelDialogOwnerPerm);
			this.panelPermissions.Controls.Add(this.labelDialogRead);
			this.panelPermissions.Location = new System.Drawing.Point(15, 150);
			this.panelPermissions.Name = "panelPermissions";
			this.panelPermissions.Size = new System.Drawing.Size(360, 171);
			this.panelPermissions.TabIndex = 9;
			this.panelPermissions.Visible = false;
			this.panelPermissions.Paint += new System.Windows.Forms.PaintEventHandler(panelPermissions_Paint);
			this.labelOctalMode.AutoSize = true;
			this.labelOctalMode.Location = new System.Drawing.Point(310, 122);
			this.labelOctalMode.Margin = new System.Windows.Forms.Padding(3);
			this.labelOctalMode.Name = "labelOctalMode";
			this.labelOctalMode.Size = new System.Drawing.Size(0, 13);
			this.labelOctalMode.TabIndex = 2;
			this.checkBoxDontSetExecuteChild.AutoSize = true;
			this.checkBoxDontSetExecuteChild.Enabled = false;
			this.checkBoxDontSetExecuteChild.Location = new System.Drawing.Point(6, 145);
			this.checkBoxDontSetExecuteChild.Name = "checkBoxDontSetExecuteChild";
			this.checkBoxDontSetExecuteChild.Size = new System.Drawing.Size(171, 17);
			this.checkBoxDontSetExecuteChild.TabIndex = 7;
			this.checkBoxDontSetExecuteChild.Text = "Don`t set execute on child files";
			this.checkBoxDontSetExecuteChild.UseVisualStyleBackColor = true;
			this.checkBoxDialogIncludeSubfolderPerm.AutoSize = true;
			this.checkBoxDialogIncludeSubfolderPerm.Location = new System.Drawing.Point(6, 120);
			this.checkBoxDialogIncludeSubfolderPerm.Name = "checkBoxDialogIncludeSubfolderPerm";
			this.checkBoxDialogIncludeSubfolderPerm.Size = new System.Drawing.Size(163, 17);
			this.checkBoxDialogIncludeSubfolderPerm.TabIndex = 7;
			this.checkBoxDialogIncludeSubfolderPerm.Text = "Set on all subfolders and files";
			this.checkBoxDialogIncludeSubfolderPerm.UseVisualStyleBackColor = true;
			this.checkBoxDialogIncludeSubfolderPerm.CheckedChanged += new System.EventHandler(checkBoxDialogIncludeSubfolderPerm_CheckedChanged);
			this.labelDialogOctal.AutoSize = true;
			this.labelDialogOctal.Location = new System.Drawing.Point(278, 122);
			this.labelDialogOctal.Margin = new System.Windows.Forms.Padding(3);
			this.labelDialogOctal.Name = "labelDialogOctal";
			this.labelDialogOctal.Size = new System.Drawing.Size(32, 13);
			this.labelDialogOctal.TabIndex = 2;
			this.labelDialogOctal.Text = "Octal";
			this.labelDialogOctal.Click += new System.EventHandler(labelDialogOctal_Click);
			this.checkBoxSticky.AutoSize = true;
			this.checkBoxSticky.Location = new System.Drawing.Point(327, 89);
			this.checkBoxSticky.Name = "checkBoxSticky";
			this.checkBoxSticky.Size = new System.Drawing.Size(15, 14);
			this.checkBoxSticky.TabIndex = 1;
			this.checkBoxSticky.UseVisualStyleBackColor = true;
			this.checkBoxSticky.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxOtE.AutoSize = true;
			this.checkBoxOtE.Location = new System.Drawing.Point(195, 90);
			this.checkBoxOtE.Name = "checkBoxOtE";
			this.checkBoxOtE.Size = new System.Drawing.Size(15, 14);
			this.checkBoxOtE.TabIndex = 1;
			this.checkBoxOtE.UseVisualStyleBackColor = true;
			this.checkBoxOtE.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxGrE.AutoSize = true;
			this.checkBoxGrE.Location = new System.Drawing.Point(195, 60);
			this.checkBoxGrE.Name = "checkBoxGrE";
			this.checkBoxGrE.Size = new System.Drawing.Size(15, 14);
			this.checkBoxGrE.TabIndex = 1;
			this.checkBoxGrE.UseVisualStyleBackColor = true;
			this.checkBoxGrE.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxGID.AutoSize = true;
			this.checkBoxGID.Location = new System.Drawing.Point(327, 59);
			this.checkBoxGID.Name = "checkBoxGID";
			this.checkBoxGID.Size = new System.Drawing.Size(15, 14);
			this.checkBoxGID.TabIndex = 1;
			this.checkBoxGID.UseVisualStyleBackColor = true;
			this.checkBoxGID.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxOtW.AutoSize = true;
			this.checkBoxOtW.Location = new System.Drawing.Point(130, 90);
			this.checkBoxOtW.Name = "checkBoxOtW";
			this.checkBoxOtW.Size = new System.Drawing.Size(15, 14);
			this.checkBoxOtW.TabIndex = 1;
			this.checkBoxOtW.UseVisualStyleBackColor = true;
			this.checkBoxOtW.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxOwE.AutoSize = true;
			this.checkBoxOwE.Location = new System.Drawing.Point(195, 29);
			this.checkBoxOwE.Name = "checkBoxOwE";
			this.checkBoxOwE.Size = new System.Drawing.Size(15, 14);
			this.checkBoxOwE.TabIndex = 1;
			this.checkBoxOwE.UseVisualStyleBackColor = true;
			this.checkBoxOwE.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxGrW.AutoSize = true;
			this.checkBoxGrW.Location = new System.Drawing.Point(130, 60);
			this.checkBoxGrW.Name = "checkBoxGrW";
			this.checkBoxGrW.Size = new System.Drawing.Size(15, 14);
			this.checkBoxGrW.TabIndex = 1;
			this.checkBoxGrW.UseVisualStyleBackColor = true;
			this.checkBoxGrW.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxUID.AutoSize = true;
			this.checkBoxUID.Location = new System.Drawing.Point(327, 28);
			this.checkBoxUID.Name = "checkBoxUID";
			this.checkBoxUID.Size = new System.Drawing.Size(15, 14);
			this.checkBoxUID.TabIndex = 1;
			this.checkBoxUID.UseVisualStyleBackColor = true;
			this.checkBoxUID.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxOtR.AutoSize = true;
			this.checkBoxOtR.Location = new System.Drawing.Point(75, 90);
			this.checkBoxOtR.Name = "checkBoxOtR";
			this.checkBoxOtR.Size = new System.Drawing.Size(15, 14);
			this.checkBoxOtR.TabIndex = 1;
			this.checkBoxOtR.UseVisualStyleBackColor = true;
			this.checkBoxOtR.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxOwW.AutoSize = true;
			this.checkBoxOwW.Location = new System.Drawing.Point(130, 29);
			this.checkBoxOwW.Name = "checkBoxOwW";
			this.checkBoxOwW.Size = new System.Drawing.Size(15, 14);
			this.checkBoxOwW.TabIndex = 1;
			this.checkBoxOwW.UseVisualStyleBackColor = true;
			this.checkBoxOwW.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxGrR.AutoSize = true;
			this.checkBoxGrR.Location = new System.Drawing.Point(75, 60);
			this.checkBoxGrR.Name = "checkBoxGrR";
			this.checkBoxGrR.Size = new System.Drawing.Size(15, 14);
			this.checkBoxGrR.TabIndex = 1;
			this.checkBoxGrR.UseVisualStyleBackColor = true;
			this.checkBoxGrR.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.checkBoxOwR.AutoSize = true;
			this.checkBoxOwR.Location = new System.Drawing.Point(75, 29);
			this.checkBoxOwR.Name = "checkBoxOwR";
			this.checkBoxOwR.Size = new System.Drawing.Size(15, 14);
			this.checkBoxOwR.TabIndex = 1;
			this.checkBoxOwR.UseVisualStyleBackColor = true;
			this.checkBoxOwR.CheckedChanged += new System.EventHandler(checkBox_CheckedChanged);
			this.labelDialogExecute.AutoSize = true;
			this.labelDialogExecute.Location = new System.Drawing.Point(179, 3);
			this.labelDialogExecute.Margin = new System.Windows.Forms.Padding(3);
			this.labelDialogExecute.Name = "labelDialogExecute";
			this.labelDialogExecute.Size = new System.Drawing.Size(46, 13);
			this.labelDialogExecute.TabIndex = 0;
			this.labelDialogExecute.Text = "Execute";
			this.labelDialogWrite.AutoSize = true;
			this.labelDialogWrite.Location = new System.Drawing.Point(121, 3);
			this.labelDialogWrite.Margin = new System.Windows.Forms.Padding(3);
			this.labelDialogWrite.Name = "labelDialogWrite";
			this.labelDialogWrite.Size = new System.Drawing.Size(32, 13);
			this.labelDialogWrite.TabIndex = 0;
			this.labelDialogWrite.Text = "Write";
			this.labelSticky.AutoSize = true;
			this.labelSticky.Location = new System.Drawing.Point(265, 90);
			this.labelSticky.Margin = new System.Windows.Forms.Padding(3);
			this.labelSticky.Name = "labelSticky";
			this.labelSticky.Size = new System.Drawing.Size(50, 13);
			this.labelSticky.TabIndex = 0;
			this.labelSticky.Text = "Sticky bit";
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(265, 60);
			this.label8.Margin = new System.Windows.Forms.Padding(3);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(45, 13);
			this.label8.TabIndex = 0;
			this.label8.Text = "Set GID";
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(265, 29);
			this.label7.Margin = new System.Windows.Forms.Padding(3);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(45, 13);
			this.label7.TabIndex = 0;
			this.label7.Text = "Set UID";
			this.labelDialogOthers.AutoSize = true;
			this.labelDialogOthers.Location = new System.Drawing.Point(3, 91);
			this.labelDialogOthers.Name = "labelDialogOthers";
			this.labelDialogOthers.Size = new System.Drawing.Size(38, 13);
			this.labelDialogOthers.TabIndex = 0;
			this.labelDialogOthers.Text = "Others";
			this.labelDialogGroupPerm.AutoSize = true;
			this.labelDialogGroupPerm.Location = new System.Drawing.Point(3, 61);
			this.labelDialogGroupPerm.Name = "labelDialogGroupPerm";
			this.labelDialogGroupPerm.Size = new System.Drawing.Size(36, 13);
			this.labelDialogGroupPerm.TabIndex = 0;
			this.labelDialogGroupPerm.Text = "Group";
			this.labelDialogOwnerPerm.AutoSize = true;
			this.labelDialogOwnerPerm.Location = new System.Drawing.Point(3, 30);
			this.labelDialogOwnerPerm.Name = "labelDialogOwnerPerm";
			this.labelDialogOwnerPerm.Size = new System.Drawing.Size(38, 13);
			this.labelDialogOwnerPerm.TabIndex = 0;
			this.labelDialogOwnerPerm.Text = "Owner";
			this.labelDialogRead.AutoSize = true;
			this.labelDialogRead.Location = new System.Drawing.Point(66, 3);
			this.labelDialogRead.Margin = new System.Windows.Forms.Padding(3);
			this.labelDialogRead.Name = "labelDialogRead";
			this.labelDialogRead.Size = new System.Drawing.Size(33, 13);
			this.labelDialogRead.TabIndex = 0;
			this.labelDialogRead.Text = "Read";
			this.panelAccept.Controls.Add(this.labelDialogAccept);
			this.panelAccept.Location = new System.Drawing.Point(15, 347);
			this.panelAccept.Name = "panelAccept";
			this.panelAccept.Size = new System.Drawing.Size(360, 20);
			this.panelAccept.TabIndex = 10;
			this.panelAccept.Visible = false;
			this.labelDialogAccept.AutoSize = true;
			this.labelDialogAccept.Location = new System.Drawing.Point(3, 3);
			this.labelDialogAccept.Name = "labelDialogAccept";
			this.labelDialogAccept.Size = new System.Drawing.Size(175, 13);
			this.labelDialogAccept.TabIndex = 0;
			this.labelDialogAccept.Text = "Are you sure you want to delete this";
			this.buttonDialogYesAll.DialogResult = System.Windows.Forms.DialogResult.Yes;
			this.buttonDialogYesAll.Location = new System.Drawing.Point(93, 318);
			this.buttonDialogYesAll.Name = "buttonDialogYesAll";
			this.buttonDialogYesAll.Size = new System.Drawing.Size(75, 23);
			this.buttonDialogYesAll.TabIndex = 3;
			this.buttonDialogYesAll.Text = "Yes (All)";
			this.buttonDialogYesAll.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(384, 482);
			base.Controls.Add(this.panelAccept);
			base.Controls.Add(this.buttonDialogCancel);
			base.Controls.Add(this.buttonDialogYesAll);
			base.Controls.Add(this.buttonDialogOk);
			base.Controls.Add(this.labelDialogName);
			base.Controls.Add(this.textBoxFolderFileName);
			base.Controls.Add(this.panelOwner);
			base.Controls.Add(this.panelPermissions);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "FormFolderFileDialog";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Dialog";
			base.Shown += new System.EventHandler(FormFolderFileDialog_Shown);
			this.panelOwner.ResumeLayout(false);
			this.panelOwner.PerformLayout();
			this.panelPermissions.ResumeLayout(false);
			this.panelPermissions.PerformLayout();
			this.panelAccept.ResumeLayout(false);
			this.panelAccept.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		internal TextBox textBoxFolderFileName;

		internal Label labelDialogName;

		internal ComboBox comboBoxOwners;

		internal Button buttonDialogOk;

		internal Button buttonDialogCancel;

		internal ComboBox comboBoxGroups;

		internal Label labelDialogOwner;

		internal Label labelDialogGroup;

		internal CheckBox checkBoxDialogIncludeSubfolderOwner;

		internal Panel panelOwner;

		private Label labelSticky;

		private Label label8;

		private Label label7;

		internal Panel panelPermissions;

		internal CheckBox checkBoxSticky;

		internal CheckBox checkBoxOtE;

		internal CheckBox checkBoxGrE;

		internal CheckBox checkBoxGID;

		internal CheckBox checkBoxOtW;

		internal CheckBox checkBoxOwE;

		internal CheckBox checkBoxGrW;

		internal CheckBox checkBoxUID;

		internal CheckBox checkBoxOtR;

		internal CheckBox checkBoxOwW;

		internal CheckBox checkBoxGrR;

		internal CheckBox checkBoxOwR;

		internal Label labelOctalMode;

		internal CheckBox checkBoxDialogIncludeSubfolderPerm;

		internal CheckBox checkBoxDontSetExecuteChild;

		internal Label labelDialogExecute;

		internal Label labelDialogWrite;

		internal Label labelDialogOthers;

		internal Label labelDialogGroupPerm;

		internal Label labelDialogOwnerPerm;

		internal Label labelDialogRead;

		internal Label labelDialogOctal;

		internal Panel panelAccept;

		internal Label labelDialogAccept;

		internal Button buttonDialogYesAll;
	}
}
