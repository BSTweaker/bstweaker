using System;

namespace CustomControls
{
	public class DeviceProperty
	{
		public string Name { get; set; }

		public string Value { get; set; }

		public string ValueMask { get; set; }

		public int ValueMaxLength { get; set; }

		public string State { get; set; }

		public Func<string> Random { get; set; }

		public Func<string, string> Read { get; set; }

		public Func<string, string, bool> Apply { get; set; }

		public DeviceProperty(string name, Func<string> random, Func<string, string> read, Func<string, string, bool> apply)
		{
			Name = name;
			Random = random;
			Read = read;
			Apply = apply;
		}
	}
}
