using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Resources;
using DevExpress.XtraEditors;
using Engine;
using NLog;

namespace CustomControls.Helpers
{
	public class LanguageHelper
	{
		private List<ILanguage> mainCtrls;

		private LookUpEdit lookUpEdit;

		private string dirName;

		private string fileName;

		private static Dictionary<string, string> dictStaticText;

		private Logger log = LogManager.GetCurrentClassLogger();

		private static LanguageHelper instance;

		public static LanguageHelper Instance => instance;

		private static Dictionary<string, string> StaticText
		{
			get
			{
				if (dictStaticText == null)
				{
					dictStaticText = new Dictionary<string, string>();
					dictStaticText.Add("Static.ActualVersion", "Actual version");
					dictStaticText.Add("Static.ThereIsNoUpdate", "There is no update");
					dictStaticText.Add("Static.NotSupport", "This version ({0}) is not supported");
					dictStaticText.Add("Static.FMFolder", "Folder");
					dictStaticText.Add("Static.FMCreateFolderTitle", "Create Folder");
					dictStaticText.Add("Static.FMCreateFileTitle", "Create File");
					dictStaticText.Add("Static.FMRenameTitle", "Rename");
					dictStaticText.Add("Static.FMChangeOwnerTitle", "Change Owner");
					dictStaticText.Add("Static.FMChangePermissionsTitle", "Change Permissions");
				}
				return dictStaticText;
			}
		}

		public static void Init(LookUpEdit lookUpEdit, string dirName)
		{
			instance = new LanguageHelper(lookUpEdit, dirName);
		}

		private LanguageHelper(LookUpEdit lookUpEdit, string dirName)
		{
			this.lookUpEdit = lookUpEdit;
			mainCtrls = new List<ILanguage>();
			this.dirName = dirName;
			this.lookUpEdit.Properties.DataSource = GetList(dirName);
			this.lookUpEdit.EditValue = Settings.Instance.Language;
			this.lookUpEdit.EditValueChanged += Lue_EditValueChanged;
			fileName = Path.Combine(dirName, Settings.Instance.Language + ".resx");
			Update();
		}

		private void Lue_EditValueChanged(object sender, EventArgs e)
		{
			Settings.Instance.Language = (string)lookUpEdit.EditValue;
			fileName = Path.Combine(dirName, Settings.Instance.Language + ".resx");
			Update();
			Settings.Instance.Save();
		}

		public void Refresh(ILanguage ctrl)
		{
			try
			{
				ResXResourceSet set = new ResXResourceSet(fileName);
				ctrl?.UpdateLanguage(set);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		public void AddSubscriber(ILanguage ctrl)
		{
			mainCtrls.Add(ctrl);
		}

		public void RemoveSubscriber(ILanguage ctrl)
		{
			mainCtrls.Remove(ctrl);
		}

		private List<string> GetList(string dirName)
		{
			List<string> result = new List<string>();
			try
			{
				result = new DirectoryInfo(dirName).GetFiles("*.resx", SearchOption.TopDirectoryOnly).Select((FileInfo f) => Path.GetFileNameWithoutExtension(f.Name)).ToList();
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			return result;
		}

		public static string GetStaticText(string key)
		{
			if (!StaticText.ContainsKey(key))
			{
				return "";
			}
			return dictStaticText[key];
		}

		private void Update()
		{
			try
			{
				ResXResourceSet resXResourceSet = new ResXResourceSet(fileName);
				foreach (ILanguage mainCtrl in mainCtrls)
				{
					mainCtrl.UpdateLanguage(resXResourceSet);
				}
				foreach (DictionaryEntry item in resXResourceSet)
				{
					if (item.Key != null)
					{
						string text = item.Key.ToString();
						if (text.StartsWith("Static", StringComparison.OrdinalIgnoreCase) && StaticText.ContainsKey(text) && item.Value != null)
						{
							StaticText[text] = item.Value.ToString();
						}
					}
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}
	}
}
