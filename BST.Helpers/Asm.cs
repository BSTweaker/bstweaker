using System;
using System.IO;
using System.Reflection;
using NLog;

namespace Helpers
{
	public class Asm
	{
		public static void InitializeAssembly(string assemblyName, string fileName)
		{
			AppDomain.CurrentDomain.AssemblyResolve += (object sender, ResolveEventArgs args) =>
			{
				if (!args.Name.Contains(assemblyName))
				{
					return (Assembly)null;
				}
				try
				{
					if (!File.Exists(fileName))
					{
						LogManager.GetCurrentClassLogger().Fatal("Critical error! " + fileName + " not found");
					}
					return Assembly.LoadFile(fileName);
				}
				catch (Exception)
				{
					return (Assembly)null;
				}
			};
		}
	}
}
