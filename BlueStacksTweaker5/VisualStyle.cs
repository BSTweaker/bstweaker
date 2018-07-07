using System.Drawing;
using System.Windows.Forms;

namespace BlueStacksTweaker5
{
	internal class VisualStyle
	{
		public static void Buttons(Control controlList)
		{
			foreach (Control control in controlList.Controls)
			{
				Buttons(control);
				if (control.GetType().Equals(typeof(Button)))
				{
					(control as Button).FlatAppearance.BorderColor = Color.LightGray;
					(control as Button).FlatAppearance.BorderSize = 0;
					(control as Button).BackColor = Color.LightGray;
					(control as Button).FlatStyle = FlatStyle.Flat;
					(control as Button).UseVisualStyleBackColor = false;
				}
			}
		}
	}
}
