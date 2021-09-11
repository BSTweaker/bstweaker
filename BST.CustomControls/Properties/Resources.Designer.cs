using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace CustomControls.Properties
{
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("CustomControls.Properties.Resources", typeof(Resources).Assembly);
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal static Bitmap green_ball_16x16 => (Bitmap)ResourceManager.GetObject("green_ball_16x16", resourceCulture);

		internal static Bitmap green_ball_32x32 => (Bitmap)ResourceManager.GetObject("green_ball_32x32", resourceCulture);

		internal static Bitmap link_connected_16x16 => (Bitmap)ResourceManager.GetObject("link_connected_16x16", resourceCulture);

		internal static Bitmap link_connected_24x24 => (Bitmap)ResourceManager.GetObject("link_connected_24x24", resourceCulture);

		internal static Bitmap link_connected_32x32 => (Bitmap)ResourceManager.GetObject("link_connected_32x32", resourceCulture);

		internal static Bitmap link_disconnected_16x16 => (Bitmap)ResourceManager.GetObject("link_disconnected_16x16", resourceCulture);

		internal static Bitmap link_disconnected_24x24 => (Bitmap)ResourceManager.GetObject("link_disconnected_24x24", resourceCulture);

		internal static Bitmap link_disconnected_32x32 => (Bitmap)ResourceManager.GetObject("link_disconnected_32x32", resourceCulture);

		internal static Bitmap red_ball_16x16 => (Bitmap)ResourceManager.GetObject("red_ball_16x16", resourceCulture);

		internal static Bitmap red_ball_32x32 => (Bitmap)ResourceManager.GetObject("red_ball_32x32", resourceCulture);

		internal static Bitmap restart_16x16 => (Bitmap)ResourceManager.GetObject("restart_16x16", resourceCulture);

		internal static Bitmap restart_24x24 => (Bitmap)ResourceManager.GetObject("restart_24x24", resourceCulture);

		internal static Bitmap star_empty_16x16 => (Bitmap)ResourceManager.GetObject("star_empty_16x16", resourceCulture);

		internal static Bitmap star_filled_16x16 => (Bitmap)ResourceManager.GetObject("star_filled_16x16", resourceCulture);

		internal static Bitmap start_24x24 => (Bitmap)ResourceManager.GetObject("start_24x24", resourceCulture);

		internal static Bitmap start_32x32 => (Bitmap)ResourceManager.GetObject("start_32x32", resourceCulture);

		internal static Bitmap stop_24x24 => (Bitmap)ResourceManager.GetObject("stop_24x24", resourceCulture);

		internal static Bitmap stop_32x32 => (Bitmap)ResourceManager.GetObject("stop_32x32", resourceCulture);

		internal static Bitmap trash_24x24 => (Bitmap)ResourceManager.GetObject("trash_24x24", resourceCulture);

		internal Resources()
		{
		}
	}
}
