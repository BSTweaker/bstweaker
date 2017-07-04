using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlueStacksTweaker2.Properties
{
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "14.0.0.0")]
	[CompilerGenerated]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

		public static Settings Default
		{
			get
			{
				return defaultInstance;
			}
		}

		[DefaultSettingValue("")]
		[DebuggerNonUserCode]
		[ApplicationScopedSetting]
		public string StopBlueStacksForUse
		{
			get
			{
				return (string)this["StopBlueStacksForUse"];
			}
		}
	}
}
