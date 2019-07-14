using System;
using System.Windows.Forms;
using bs;

namespace BlueStacksTweaker5
{
	public class TabMain
	{
		private static MainForm main;

		private static readonly Lazy<TabMain> _lazy = new Lazy<TabMain>(() => new TabMain());

		public static TabMain Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private TabMain()
		{
			main = MainForm.MainFormThis;
			main.DataGridViewSettings(main.dataGridViewServices);
			Global.Instance.BsServicesBindingList = new BindingListEx<BsService>(Global.Instance.BsServicesList);
			main.dataGridViewServices.DataSource = Global.Instance.BsServicesBindingList;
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
			main.dataGridViewDiskSize.DataSource = Global.Instance.BsDataSizeList;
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
			main.comboBoxInstance.DataSource = bs.Instance.GetList();
			main.comboBoxInstance.DisplayMember = "Name";
			main.comboBoxInstance.ValueMember = "";
		}

		internal void TabPageMain_Enter(object sender, EventArgs e)
		{
			Global.Instance.UpdateEventDataStatus(sender);
			main.LoadReady(GetType().Name, e);
		}

		internal async void ButtonStartBS_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				Bs.Start(BSTweakerReg.BlueStacksAndroid);
			});
		}

		internal async void ButtonStopBS_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				Bs.Stop();
			});
		}

		internal async void ButtonFullStopBS_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				Global.Instance.DoAdbCheck = false;
				Bs.FullStop();
				Global.Instance.DoAdbCheck = true;
			});
		}

		internal async void ButtonForceKillBS_Click(object sender, EventArgs e)
		{
			await UniversalMethods.WorkerAsync(() =>
			{
				Global.Instance.DoAdbCheck = false;
				Bs.ForceKillAll();
				Global.Instance.DoAdbCheck = true;
			});
		}
	}
}
