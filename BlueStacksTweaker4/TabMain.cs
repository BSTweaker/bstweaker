using System;
using System.ComponentModel;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker4
{
	public class TabMain
	{
		private static MainForm main;

		public TabMain(MainForm Main)
		{
			main = Main;
			main.DataGridViewSettings(main.dataGridViewServices);
			main.dataGridViewServices.DataSource = Global.BsServicesList;
			main.dataGridViewServices.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Name",
				DataPropertyName = "NameOfService",
				FillWeight = 70f
			});
			main.dataGridViewServices.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Status",
				DataPropertyName = "StatusOfService",
				FillWeight = 30f
			});
			main.dataGridViewServices.SelectionChanged += main.DataGridView_SelectionChanged;
			main.DataGridViewSettings(main.dataGridViewDiskSize);
			main.dataGridViewDiskSize.DataSource = Global.BsDataSizeList;
			main.dataGridViewDiskSize.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Name",
				DataPropertyName = "DiskName",
				FillWeight = 80f
			});
			main.dataGridViewDiskSize.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Size",
				DataPropertyName = "DiskSize",
				FillWeight = 20f
			});
			main.dataGridViewDiskSize.Columns["Size"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			main.dataGridViewDiskSize.SelectionChanged += main.DataGridView_SelectionChanged;
			main.DataGridViewSettings(main.dataGridViewStaticInfo);
			main.dataGridViewStaticInfo.DataSource = bBsStaticInfo.GetBsStaticInfoList();
			main.dataGridViewStaticInfo.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Name",
				DataPropertyName = "Name",
				FillWeight = 30f
			});
			main.dataGridViewStaticInfo.Columns.Add(new DataGridViewTextBoxColumn
			{
				Name = "Path",
				DataPropertyName = "Path",
				FillWeight = 70f
			});
			main.dataGridViewStaticInfo.SelectionChanged += main.DataGridView_SelectionChanged;
			main.comboBoxInstance.DataSource = Instance.GetList();
			main.comboBoxInstance.DisplayMember = "Name";
			main.comboBoxInstance.ValueMember = "";
		}

		internal void ButtonStartBS_Click(object sender, EventArgs e)
		{
			Bs.Start(BSTweakerReg.BlueStacksAndroid);
		}

		internal void ButtonStopBS_Click(object sender, EventArgs e)
		{
			Bs.Stop();
		}

		internal void ButtonFullStopBS_Click(object sender, EventArgs e)
		{
			if (!Global.Worker.IsBusy)
			{
				Global.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Worker.DoWork += WorkerForButtonFullStopBS_DoWork;
				Global.Worker.RunWorkerCompleted += WorkerForButtonFullStopBS_RunWorkerCompleted;
				Global.Worker.RunWorkerAsync();
			}
		}

		private void WorkerForButtonFullStopBS_DoWork(object sender, DoWorkEventArgs e)
		{
			Bs.FullStop();
		}

		private void WorkerForButtonFullStopBS_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
		}

		internal void ButtonForceKillBS_Click(object sender, EventArgs e)
		{
			if (!Global.Worker.IsBusy)
			{
				Global.Worker = new BackgroundWorker
				{
					WorkerSupportsCancellation = true,
					WorkerReportsProgress = true
				};
				Global.Worker.DoWork += WorkerForButtonForceKillBS_DoWork;
				Global.Worker.RunWorkerCompleted += WorkerForButtonForceKillBS_RunWorkerCompleted;
				Global.Worker.RunWorkerAsync();
			}
		}

		private void WorkerForButtonForceKillBS_DoWork(object sender, DoWorkEventArgs e)
		{
			Bs.ForceKillAll();
		}

		private void WorkerForButtonForceKillBS_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			Global.BsServicesList.DataSource = BsServices.GetBsServicesList();
		}
	}
}
