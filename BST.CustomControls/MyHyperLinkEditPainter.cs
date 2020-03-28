using System.Drawing;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.ViewInfo;

namespace CustomControls
{
	public class MyHyperLinkEditPainter : HyperLinkEditPainter
	{
		protected override void DrawString(ControlGraphicsInfoArgs info, Rectangle bounds, string text, AppearanceObject appearance)
		{
			HyperLinkEditViewInfo hyperLinkEditViewInfo = info.ViewInfo as HyperLinkEditViewInfo;
			if (hyperLinkEditViewInfo.OwnerEdit != null)
			{
				base.DrawString(info, bounds, text, appearance);
				return;
			}
			Brush solidBrush = info.Cache.GetSolidBrush(hyperLinkEditViewInfo.IsCellSelected ? appearance.ForeColor : hyperLinkEditViewInfo.GetTextColor());
			Font font = ResourceCache.DefaultCache.GetFont(appearance.Font, appearance.Font.Style);
			appearance.DrawString(info.Cache, text, bounds, font, solidBrush, appearance.GetStringFormat(info.ViewInfo.DefaultTextOptions));
		}
	}
}
