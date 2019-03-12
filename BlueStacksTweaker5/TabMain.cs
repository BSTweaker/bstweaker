using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker5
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

		internal async void ButtonFullStopBS_Click(object sender, EventArgs e)
		{
			Global.Instance.WorkerBusy = true;
			try
			{
				await Task<bool>.Factory.StartNew(() => Bs.FullStop());
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.FULL_STOP, e2);
			}
			Global.Instance.WorkerBusy = false;
		}

		internal async void ButtonForceKillBS_Click(object sender, EventArgs e)
		{
			Global.Instance.WorkerBusy = true;
			try
			{
				await Task<bool>.Factory.StartNew(() => Bs.ForceKillAll());
			}
			catch (Exception e2)
			{
				Logs.E(S.Action.FORCE_KILL, e2);
			}
			Global.Instance.WorkerBusy = false;
		}
	}
}
