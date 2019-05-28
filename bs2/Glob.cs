using System;
using System.IO;
using bs;

namespace bs2
{
	public class Glob
	{
		private static readonly Lazy<Glob> _lazy = new Lazy<Glob>(() => new Glob());

		public App AppSuperSu = new App("eu.chainfire.supersu")
		{
			ActivityName = ".MainActivity",
			Name = "SuperSu",
			FullPath = Path.Combine(P.DIR.Tweaker.Utils, "SuperSU_v2.79.apk")
		};

		public static Glob Instance
		{
			get
			{
				return _lazy.Value;
			}
		}

		private Glob()
		{
		}
	}
}
