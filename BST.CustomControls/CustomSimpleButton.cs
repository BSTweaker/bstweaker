using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace CustomControls
{
	public partial class CustomSimpleButton : SimpleButton
	{
		[DefaultValue(null)]
		public Color? DotColor { get; set; }

		[DefaultValue(null)]
		public Color? DotColor2 { get; set; }

		public CustomSimpleButton()
		{
			base.ShowFocusRectangle = DefaultBoolean.False;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (DotColor.HasValue)
			{
				int num = 3;
				using (SolidBrush brush = new SolidBrush(DotColor.Value))
				{
					using (Pen pen = new Pen(DotColor.Value))
					{
						int num2 = e.ClipRectangle.Width - num - 5;
						int num3 = 5;
						e.Graphics.DrawEllipse(pen, new Rectangle(num2, num3, num, num));
						e.Graphics.FillEllipse(brush, new Rectangle(num2, num3, num, num));
					}
				}
			}
			if (!DotColor2.HasValue)
			{
				return;
			}
			int num4 = 3;
			using (SolidBrush brush2 = new SolidBrush(DotColor.Value))
			{
				using (Pen pen2 = new Pen(DotColor.Value))
				{
					int num5 = e.ClipRectangle.Width - num4 - 10;
					int num6 = 5;
					e.Graphics.DrawEllipse(pen2, new Rectangle(num5, num6, num4, num4));
					e.Graphics.FillEllipse(brush2, new Rectangle(num5, num6, num4, num4));
				}
			}
		}
	}
}
