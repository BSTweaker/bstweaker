using System;
using System.Collections;
using System.Linq;
using System.Resources;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using NLog;

namespace CustomControls
{
	public static class ControlHelper
	{
		private static Logger log = LogManager.GetCurrentClassLogger();

		public static void LanguageTranslator(this Control control, ResXResourceSet set)
		{
			foreach (DictionaryEntry item in set)
			{
				if (item.Key == null || !item.Key.ToString().Contains("."))
				{
					continue;
				}
				string[] array = item.Key.ToString().Split('.');
				string text = array[0];
				if (text.StartsWith("Static"))
				{
					continue;
				}
				if (text.StartsWith("bbi"))
				{
					string property = ((array.Length > 1) ? array[1] : "Caption");
					GetFilePanel(control, 1)?.barManager1?.Items[text]?.SetTranslate(item.Value.ToString(), property);
					GetFilePanel(control, 2)?.barManager1?.Items[text]?.SetTranslate(item.Value.ToString(), property);
					GetAnyVmPanel(control, 1)?.barManager1?.Items[text]?.SetTranslate(item.Value.ToString(), property);
					continue;
				}
				if (text.StartsWith("rGroupUpdate"))
				{
					if (control.Controls.Find("rGroupUpdate", true).FirstOrDefault() is RadioGroup radioGroup && array.Length > 1)
					{
						int.TryParse(array[1], out var result);
						if (result >= 0 && result < radioGroup.Properties.Items.Count)
						{
							string property2 = ((array.Length > 2) ? array[2] : "Description");
							radioGroup.Properties.Items[result].SetTranslate(item.Value.ToString(), property2);
						}
					}
					continue;
				}
				if (text.StartsWith("Column"))
				{
					if (array.Length >= 2)
					{
						string fieldName = array[1];
						string property3 = ((array.Length > 2) ? array[2] : "Caption");
						GetFilePanel(control, 1)?.gridView1?.Columns[fieldName]?.SetTranslate(item.Value.ToString(), property3);
						GetFilePanel(control, 2)?.gridView1.Columns[fieldName]?.SetTranslate(item.Value.ToString(), property3);
					}
					continue;
				}
				Control[] array2 = control.Controls.Find(text, true);
				foreach (Control control2 in array2)
				{
					string property4 = ((array.Length > 1) ? array[1] : "Text");
					if (item.Value != null)
					{
						control2.SetTranslate(item.Value.ToString(), property4);
					}
				}
			}
		}

		private static FilePanelControl GetFilePanel(Control control, int index)
		{
			return control.Controls.Find("filePanelControl" + index.ToString(), true).FirstOrDefault() as FilePanelControl;
		}

		private static AnyVMControl GetAnyVmPanel(Control control, int index)
		{
			return control.Controls.Find("anyVMControl" + index.ToString(), true).FirstOrDefault() as AnyVMControl;
		}

		public static void SetTranslate(this GridColumn column, string value, string property)
		{
			if (property.Equals("Caption", StringComparison.OrdinalIgnoreCase))
			{
				column.Caption = value;
			}
		}

		public static void SetTranslate(this RadioGroupItem rgi, string value, string property)
		{
			if (!string.IsNullOrEmpty(value) && property.Equals("Description", StringComparison.OrdinalIgnoreCase))
			{
				rgi.Description = value;
			}
		}

		public static void SetTranslate(this BarItem bi, string value, string property)
		{
			if (!string.IsNullOrEmpty(value) && property.Equals("Caption", StringComparison.OrdinalIgnoreCase))
			{
				bi.Caption = value;
			}
		}

		public static void SetTranslate(this Control control, string value, string property)
		{
			if (!string.IsNullOrEmpty(value))
			{
				if (property.Equals("NullValuePrompt", StringComparison.OrdinalIgnoreCase) && control is TextEdit textEdit)
				{
					textEdit.Properties.NullValuePrompt = value;
				}
				if (property.Equals("Text", StringComparison.OrdinalIgnoreCase))
				{
					control.Text = value;
				}
				else if (control is BaseControl baseControl && property.Equals("ToolTip", StringComparison.OrdinalIgnoreCase))
				{
					baseControl.ToolTip = value;
				}
			}
		}

		public static void InvokeEx(this Control control, Action action)
		{
			try
			{
				if (control != null && action != null && control.InvokeRequired)
				{
					control.Invoke(action);
				}
				else
				{
					action();
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
