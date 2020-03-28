using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CustomControls.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Engine;
using FileManager;
using NLog;

namespace CustomControls
{
	public partial class FMProgressForm : XtraForm, INotifyPropertyChanged, ILanguage
	{
		private int progress;

		private string fileName;

		private int currentIndex;

		private int totalCount;

		private FileManagerEngine engine;

		private Logger log = LogManager.GetCurrentClassLogger();

		private object _syncObject = new object();

		private Action stopAction;

		private int sync;

		public int Progress
		{
			get
			{
				return progress;
			}
			set
			{
				if (value != progress)
				{
					progress = value;
					OnPropertyChanged("Progress");
				}
			}
		}

		public int CurrentIndex
		{
			get
			{
				return currentIndex;
			}
			set
			{
				if (value != currentIndex)
				{
					currentIndex = value;
					OnPropertyChanged("TotalPercent");
				}
			}
		}

		public int TotalCount
		{
			get
			{
				return totalCount;
			}
			set
			{
				if (value != totalCount)
				{
					totalCount = value;
					OnPropertyChanged("TotalPercent");
				}
			}
		}

		public int TotalPercent
		{
			get
			{
				if (TotalCount != 0)
				{
					return CurrentIndex * 100 / TotalCount;
				}
				return 0;
			}
		}

		public string TotalProgressLabel => string.Format("{0}/{1}", CurrentIndex, TotalCount);

		public string FileName
		{
			get
			{
				return fileName;
			}
			set
			{
				if (!(value == fileName))
				{
					fileName = value;
					OnPropertyChanged("FileName");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged([CallerMemberName] string name = null)
		{
			Interlocked.Increment(ref sync);
			if (this.PropertyChanged != null)
			{
				this.InvokeEx(() =>
				{
					this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
				});
			}
			Interlocked.Decrement(ref sync);
		}

		public FMProgressForm(FileManagerEngine fm, Action stopAction)
		{
			InitializeComponent();
			engine = fm;
			engine.TotalProgressChanged += Engine_TotalProgressChanged;
			this.stopAction = stopAction;
			pbProgress.DataBindings.Add("Position", this, "Progress", false, DataSourceUpdateMode.OnPropertyChanged);
			pbTotalProgress.DataBindings.Add("Position", this, "TotalPercent", false, DataSourceUpdateMode.OnPropertyChanged);
			lcFileName.DataBindings.Add("Text", this, "FileName", false, DataSourceUpdateMode.OnPropertyChanged);
			lcTotalProgress.DataBindings.Add("Text", this, "TotalProgressLabel", false, DataSourceUpdateMode.OnPropertyChanged);
			LanguageHelper.Instance.Refresh(this);
		}

		private void Engine_TotalProgressChanged(object sender, EventArgsTotalFileProgress e)
		{
			Progress = e.Percent;
			FileName = e.FileName;
			CurrentIndex = e.CurrentIndex;
			TotalCount = e.TotalCount;
		}

		public new async void Close()
		{
			engine.TotalProgressChanged -= Engine_TotalProgressChanged;
			await Task.Factory.StartNew(() =>
			{
				for (int i = 0; i < 1000; i++)
				{
					if (sync == 0)
					{
						break;
					}
					log.Debug("waiting");
					Thread.Sleep(1);
				}
			});
			base.Close();
		}

		private void sbCancel_Click(object sender, EventArgs e)
		{
			stopAction?.Invoke();
		}

		public void UpdateLanguage(ResXResourceSet set)
		{
			this.LanguageTranslator(set);
		}
	}
}
