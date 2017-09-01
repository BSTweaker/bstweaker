using System.Windows.Forms;

namespace bs
{
	public class Check
	{
		private static bool IsButton(KeyPressEventArgs e)
		{
			return (e.KeyChar == '\r') | (e.KeyChar == '\b') | (e.KeyChar == '.') | (e.KeyChar >= '#' && e.KeyChar <= '(');
		}

		public static void IsDigits(KeyPressEventArgs e)
		{
			if (IsButton(e) | (e.KeyChar >= '0' && e.KeyChar <= '9'))
			{
				e.Handled = true;
			}
			else
			{
				e.KeyChar = '\b';
			}
		}

		public static void IsHex(KeyPressEventArgs e)
		{
			if (IsButton(e) | (e.KeyChar >= '0' && e.KeyChar <= '9') | (e.KeyChar >= 'A' && e.KeyChar <= 'F') | (e.KeyChar >= 'a' && e.KeyChar <= 'f'))
			{
				e.Handled = true;
			}
			else
			{
				e.KeyChar = '\b';
			}
		}
	}
}
