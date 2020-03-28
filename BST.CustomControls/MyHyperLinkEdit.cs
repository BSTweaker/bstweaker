using System;
using DevExpress.XtraEditors;

namespace CustomControls
{
	public class MyHyperLinkEdit : HyperLinkEdit
	{
		private int lockUpdate;

		static MyHyperLinkEdit()
		{
			CustomRepositoryItemHyperLinkEdit.Register();
		}

		public MyHyperLinkEdit()
		{
			base.Properties.Appearance.Changed += Appearance_Changed;
		}

		private void Appearance_Changed(object sender, EventArgs e)
		{
			if (lockUpdate != 0)
			{
				return;
			}
			lockUpdate++;
			try
			{
				base.Properties.Appearance.Options.UseFont = true;
			}
			finally
			{
				lockUpdate--;
			}
		}
	}
}
