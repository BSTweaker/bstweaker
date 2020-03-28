using System.Collections.Generic;
using System.Drawing;
using DevExpress.LookAndFeel;
using Engine;

namespace CustomControls
{
	public class ThemeSource
	{
		private static ThemeSource _instance;

		private Dictionary<string, string> source;

		private Color highlightColor;

		private Color myDarkBackColor = Color.FromArgb(20, 25, 28);

		private Color myLigthBackColor = Color.FromArgb(220, 225, 228);

		public static ThemeSource Instance => _instance ?? (_instance = new ThemeSource());

		public Dictionary<string, string> Source => source;

		public Color MyHighlightColor => highlightColor;

		public Color MyBackColor
		{
			get
			{
				if (!Settings.Instance.Theme.StartsWith("Light"))
				{
					return myDarkBackColor;
				}
				return myLigthBackColor;
			}
		}

		private ThemeSource()
		{
			source = new Dictionary<string, string>();
			source.Add("Dark 1", SkinSvgPalette.Bezier.MercuryIce);
			source.Add("Dark 2", SkinSvgPalette.Bezier.ArtHouse);
			source.Add("Dark 3", SkinSvgPalette.Bezier.Fireball);
			source.Add("Dark 4", SkinSvgPalette.Bezier.GhostShark);
			source.Add("Dark 5", SkinSvgPalette.Bezier.Volcano);
			source.Add("Dark 6", SkinSvgPalette.Bezier.WitchRave);
			source.Add("Dark 7", SkinSvgPalette.Bezier.Nebula);
			source.Add("Dark 8", SkinSvgPalette.Bezier.OfficeBlack);
			source.Add("Dark 9", SkinSvgPalette.Bezier.VSDark);
			source.Add("Dark 10", SkinSvgPalette.Bezier.TwentyGold);
			source.Add("Light 1", SkinSvgPalette.Bezier.OfficeColorful);
			source.Add("Light 2", SkinSvgPalette.Bezier.OfficeWhite);
			source.Add("Light 3", SkinSvgPalette.Bezier.OfficeDarkGray);
			source.Add("Light 4", SkinSvgPalette.Bezier.VS2019Blue);
			source.Add("Light 5", SkinSvgPalette.Bezier.VSBlue);
			source.Add("Light 6", SkinSvgPalette.Bezier.VSLight);
			source.Add("Light 7", SkinSvgPalette.Bezier.Vacuum);
			source.Add("Light 8", SkinSvgPalette.Bezier.GloomGloom);
			source.Add("Light 9", SkinSvgPalette.Bezier.PlasticSpace);
			source.Add("Light 10", SkinSvgPalette.Bezier.Grasshopper);
			highlightColor = Color.FromArgb(60, 113, 168, 243);
		}
	}
}
