using System;
using System.Collections.Generic;
using System.Linq;
using VirtualMachines;

namespace VmLDPlayerBase
{
	public abstract class LDPlayerVMBaseMain : AnyVMMain
	{
		public LDPlayerVMBaseMain()
		{
		}

		public override List<string> GetList()
		{
			List<string> list = new List<string>();
			try
			{
				foreach (string item in new LDPlayerC().Run("list2").Split('\r', '\n').Where((string i) => !string.IsNullOrEmpty(i) && i.Contains(",")))
				{
					if (int.TryParse(item.Split(',')[0], out var result))
					{
						list.Add("LDPlayer-" + result.ToString());
					}
				}
				list.Sort();
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return list;
		}
	}
}
