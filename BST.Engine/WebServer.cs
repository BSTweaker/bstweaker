using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Engine.Properties;
using Engine.Sub;
using NLog;

namespace Engine
{
	public class WebServer : IDisposable
	{
		private enum ApiActions
		{
			Reload
		}

		[DataContract]
		private class Info
		{
			[DataMember]
			internal string name;

			[DataMember(EmitDefaultValue = false)]
			internal string error;

			[DataMember(EmitDefaultValue = false)]
			internal string result;

			public Info(string name)
			{
				this.name = name;
			}
		}

		private enum CommandAny
		{
			StartVM,
			StopVM,
			CreateVM,
			DeleteVM
		}

		private enum CommandBstkMemu
		{
			DeviceSetIMEI,
			DeviceSetAndroidId,
			DeviceSetGps
		}

		private enum CommandMemuLdplayer
		{
			DeviceSetIMSI,
			DeviceSetSimSerial,
			DeviceSetPhoneNumber
		}

		private enum CommandMemuLdplayerNox
		{

		}

		private enum CommandMemu
		{
			DeviceSetWiFiName
		}

		private enum CommandBstk
		{
			BstkPremiumEnable,
			BstkPremiumDisable,
			BstkPromoEnable,
			BstkPromoDisable,
			BstkRootLock,
			BstkRootUnlock,
			BstkRootPatch,
			BstkRootUnPatch,
			BstkRootInstallSuperSu,
			BstkRootUpdateSuperSu,
			DriveCompress,
			DriveZeroFill
		}

		private const string ALL = "All";

		private const string ALL_RUNNING = "AllRunning";

		private const string MAIN = "Main";

		private Logger log = LogManager.GetCurrentClassLogger();

		private AnyVMCollection anyVMCollection;

		private string _apiKey;

		private string _apiAddress;

		private int _apiPort;

		private readonly object lockDictListener = new object();

		private Dictionary<string, HttpListener> dictHttpListener { get; set; }

		public string LinkTitle => string.Format("http://{0}:{1}/api/{2}/", _apiAddress, _apiPort, anyVMCollection.GetPrimaryVmName);

		public bool IsRunning
		{
			get
			{
				lock (lockDictListener)
				{
					return dictHttpListener.Any((KeyValuePair<string, HttpListener> d) => d.Value.IsListening);
				}
			}
		}

		public WebServer(AnyVMCollection anyVMCollection)
		{
			this.anyVMCollection = anyVMCollection;
			dictHttpListener = new Dictionary<string, HttpListener>();
		}

		public void StopAll()
		{
			foreach (KeyValuePair<string, HttpListener> item in dictHttpListener)
			{
				StopListener(item.Key);
			}
		}

		private void StopListener(string name)
		{
			if (!dictHttpListener.ContainsKey(name) || dictHttpListener[name].IsListening)
			{
				dictHttpListener[name].Stop();
				anyVMCollection.SetIsListening(name, dictHttpListener[name].IsListening);
			}
		}

		private void ReloadList()
		{
			anyVMCollection.LoadDataNoAsync();
			RunAll(_apiKey, _apiAddress, _apiPort);
			lock (lockDictListener)
			{
				string[] array = dictHttpListener.Keys.Where((string k) => k != "All" && k != "AllRunning" && k != "Main").ToArray();
				foreach (string name in array)
				{
					if (!anyVMCollection.AnyVmsList.Any((AnyVMDataSet vmds) => vmds.VmName == name))
					{
						StopListener(name);
						lock (lockDictListener)
						{
							dictHttpListener.Remove(name);
						}
					}
				}
			}
		}

		public void RunAll(string apiKey, string address, int port)
		{
			_apiKey = apiKey;
			_apiAddress = address;
			_apiPort = port;
			if (!dictHttpListener.ContainsKey("All") || !dictHttpListener["All"].IsListening)
			{
				Task.Factory.StartNew(() =>
				{
					StartListener("All");
				});
			}
			if (!dictHttpListener.ContainsKey("AllRunning") || !dictHttpListener["AllRunning"].IsListening)
			{
				Task.Factory.StartNew(() =>
				{
					StartListener("AllRunning");
				});
			}
			if (!dictHttpListener.ContainsKey("Main") || !dictHttpListener["Main"].IsListening)
			{
				Task.Factory.StartNew(() =>
				{
					StartListener("Main");
				});
			}
			foreach (AnyVMDataSet vmds in anyVMCollection.AnyVmsList)
			{
				if (!dictHttpListener.ContainsKey(vmds.VmName) || !dictHttpListener[vmds.VmName].IsListening)
				{
					Task.Factory.StartNew(() =>
					{
						new Regex("[^a-zA-Z0-9 -]");
						StartListener(vmds.VmName);
					});
				}
			}
		}

		private async void StartListener(string name)
		{
			if (dictHttpListener.ContainsKey(name) && dictHttpListener[name].IsListening)
			{
				return;
			}
			try
			{
				lock (lockDictListener)
				{
					dictHttpListener[name] = new HttpListener();
				}
				string text = string.Format("http://{0}:{1}/api/{2}/", _apiAddress, _apiPort, name);
				dictHttpListener[name].Prefixes.Add(text);
				dictHttpListener[name].Start();
				if (name != "All" && name != "AllRunning")
				{
					anyVMCollection.SetIsListening(name, dictHttpListener[name].IsListening);
				}
				log.Info("Listen to:{0}:{1}", name, text);
				while (dictHttpListener[name].IsListening)
				{
					HttpListenerContext obj = await dictHttpListener[name].GetContextAsync();
					HttpListenerRequest request = obj.Request;
					HttpListenerResponse response = obj.Response;
					NameValueCollection collection = HttpUtility.ParseQueryString(HttpUtility.UrlDecode(request.Url.Query, Encoding.UTF8), Encoding.UTF8);
					string result = "";
					if (name == "All" || name == "AllRunning")
					{
						result = infoToJson(new Info(name)
						{
							error = "not implemented yet"
						});
					}
					else
					{
						Convert(collection, name, out result);
					}
					string s = result;
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					response.ContentLength64 = bytes.Length;
					Stream outputStream = response.OutputStream;
					outputStream.Write(bytes, 0, bytes.Length);
					outputStream.Close();
				}
			}
			catch (HttpListenerException)
			{
				log.Info("Stop Listener " + name);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
		}

		private string infoToJson(params Info[] infos)
		{
			MemoryStream memoryStream = new MemoryStream();
			new DataContractJsonSerializer(typeof(Info[])).WriteObject((Stream)memoryStream, (object)infos);
			memoryStream.Position = 0L;
			return Regex.Unescape(new StreamReader(memoryStream).ReadToEnd());
		}

		private bool Convert(NameValueCollection collection, string name, out string result)
		{
			if (!string.IsNullOrEmpty(_apiKey) && collection.Get("apiKey") != _apiKey)
			{
				result = infoToJson(new Info(name)
				{
					error = "apiKey Error"
				});
				return false;
			}
			string value = collection.Get("command");
			if (Enum.TryParse<ApiActions>(value, out var result2) && result2 == ApiActions.Reload)
			{
				ReloadList();
				result = infoToJson(new Info(name)
				{
					name = "Reload",
					result = "true"
				});
				return true;
			}
			bool flag = anyVMCollection.GetPrimaryVmName.StartsWith("Android", StringComparison.OrdinalIgnoreCase);
			flag = anyVMCollection.GetPrimaryVmName.StartsWith("Nougat32", StringComparison.OrdinalIgnoreCase);
			bool flag2 = anyVMCollection.GetPrimaryVmName.StartsWith("Memu", StringComparison.OrdinalIgnoreCase);
			bool flag3 = anyVMCollection.GetPrimaryVmName.StartsWith("LdPlayer", StringComparison.OrdinalIgnoreCase);
			bool flag4 = anyVMCollection.GetPrimaryVmName.StartsWith("Nox", StringComparison.OrdinalIgnoreCase);
			bool flag5 = flag || flag2;
			bool flag6 = flag2 || flag3;
			bool flag7 = flag6 || flag4;
			dynamic val;
			CommandBstk result4;
			CommandMemu result5;
			CommandBstkMemu result6;
			CommandMemuLdplayer result7;
			if (Enum.TryParse<CommandAny>(value, true, out var result3))
			{
				val = result3;
			}
			else if (flag && Enum.TryParse<CommandBstk>(value, true, out result4))
			{
				val = result4;
			}
			else if (flag2 && Enum.TryParse<CommandMemu>(value, true, out result5))
			{
				val = result5;
			}
			else if (flag5 && Enum.TryParse<CommandBstkMemu>(value, true, out result6))
			{
				val = result6;
			}
			else if (flag6 && Enum.TryParse<CommandMemuLdplayer>(value, true, out result7))
			{
				val = result7;
			}
			else
			{
				if (!flag7 || !Enum.TryParse<CommandMemuLdplayerNox>(value, true, out var result8))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("<html><head></head><body><div><h3>Commands:</h3>");
					stringBuilder.AppendLine("<b>All emulators commands: </b>" + string.Join(", ", Enum.GetNames(typeof(CommandAny))));
					stringBuilder.Append("<br><br>");
					stringBuilder.AppendLine("<b>BlueStacks only commands: </b>" + string.Join(", ", Enum.GetNames(typeof(CommandBstk))));
					stringBuilder.Append("<br><br>");
					stringBuilder.AppendLine("<b>Memu only commands: </b>" + string.Join(", ", Enum.GetNames(typeof(CommandMemu))));
					stringBuilder.Append("<br><br>");
					stringBuilder.AppendLine("<b>BlueStacks & MEmu commands: </b>" + string.Join(", ", Enum.GetNames(typeof(CommandBstkMemu))));
					stringBuilder.Append("<br><br>");
					stringBuilder.AppendLine("<b>MEmu & LDPlayer commands: </b>" + string.Join(", ", Enum.GetNames(typeof(CommandMemuLdplayer))));
					stringBuilder.Append("<br><br>");
					stringBuilder.AppendLine("<b>Service commands: </b>" + string.Join(", ", Enum.GetNames(typeof(ApiActions))));
					stringBuilder.Append("<br>");
					stringBuilder.AppendLine(Resources.example.Replace("&", "&amp;"));
					stringBuilder.Append("</div></body></html>");
					result = stringBuilder.ToString();
					return false;
				}
				val = result8;
			}
			string text = collection.Get("param1");
			string text2 = collection.Get("param2");
			string answer = "Something wrong";
			Action<string> action = (string c) =>
			{
				answer = c;
			};
			MyWebServer_EventHandlerScriptItemApi(action, name, val, text, text2);
			result = infoToJson(new Info(name)
			{
				result = answer
			});
			return true;
		}

		private void MyWebServer_EventHandlerScriptItemApi(Action<string> callback, string name, dynamic cmd, string param1 = null, string param2 = null)
		{
			string obj = "";
			try
			{
				obj = DoAction(name, cmd, param1, param2);
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			callback(obj);
		}

		private string DoAction(string name, CommandMemuLdplayerNox cmd, string param1 = null, string param2 = null)
		{
			return false.ToString();
		}

		private string DoAction(string name, CommandMemuLdplayer cmd, string param1 = null, string param2 = null)
		{
			bool flag = false;
			switch (cmd)
			{
			case CommandMemuLdplayer.DeviceSetIMSI:
				flag = MainEngine.Instance.AnyVMDevice.SetIMSI(name, param1);
				break;
			case CommandMemuLdplayer.DeviceSetSimSerial:
				flag = MainEngine.Instance.AnyVMDevice.SetSimSerial(name, param1);
				break;
			case CommandMemuLdplayer.DeviceSetPhoneNumber:
				flag = MainEngine.Instance.AnyVMDevice.SetPhoneNumber(name, param1);
				break;
			}
			return flag.ToString();
		}

		private string DoAction(string name, CommandAny cmd, string param1 = null, string param2 = null)
		{
			bool flag = false;
			switch (cmd)
			{
			case CommandAny.StartVM:
				flag = MainEngine.Instance.AnyVMActions.StartVM(name);
				break;
			case CommandAny.StopVM:
				flag = MainEngine.Instance.AnyVMActions.StopVM(name);
				break;
			case CommandAny.CreateVM:
				flag = MainEngine.Instance.AnyVMMainDevice.CreateVM(param1, param2);
				if (flag)
				{
					ReloadList();
				}
				break;
			case CommandAny.DeleteVM:
				flag = MainEngine.Instance.AnyVMMainDevice.DeleteVM(param1);
				if (flag)
				{
					ReloadList();
				}
				break;
			}
			return flag.ToString();
		}

		private string DoAction(string name, CommandMemu cmd, string param1 = null, string param2 = null)
		{
			bool flag = false;
			if (cmd == CommandMemu.DeviceSetWiFiName)
			{
				flag = MainEngine.Instance.AnyVMDevice.SetWifiName(name, param1);
			}
			return flag.ToString();
		}

		private string DoAction(string name, CommandBstkMemu cmd, string param1 = null, string param2 = null)
		{
			bool flag = false;
			switch (cmd)
			{
			case CommandBstkMemu.DeviceSetIMEI:
				flag = MainEngine.Instance.AnyVMDevice.SetIMEI(name, param1);
				break;
			case CommandBstkMemu.DeviceSetAndroidId:
				flag = MainEngine.Instance.AnyVMDevice.SetAndroidId(name, param1);
				break;
			case CommandBstkMemu.DeviceSetGps:
				flag = MainEngine.Instance.AnyVMDevice.SetGps(name, param1, param2);
				break;
			}
			return flag.ToString();
		}

		private string DoAction(string name, CommandBstk cmd, string param1 = null, string param2 = null)
		{
			bool flag = false;
			switch (cmd)
			{
			case CommandBstk.BstkRootLock:
				flag = MainEngine.Instance.SpecificVMBSRoot.RootLock(name);
				break;
			case CommandBstk.BstkRootUnlock:
				flag = MainEngine.Instance.SpecificVMBSRoot.RootUnlock(name);
				break;
			case CommandBstk.BstkRootPatch:
				flag = MainEngine.Instance.SpecificVMBSRoot.RootPatch(name);
				break;
			case CommandBstk.BstkRootUnPatch:
				flag = MainEngine.Instance.SpecificVMBSRoot.RootUnPatch(name);
				break;
			case CommandBstk.BstkRootInstallSuperSu:
				flag = MainEngine.Instance.SpecificVMBSRoot.RootInstallSuperSu(name);
				break;
			case CommandBstk.BstkRootUpdateSuperSu:
				flag = MainEngine.Instance.SpecificVMBSRoot.RootUpdateSuperSu(name);
				break;
			case CommandBstk.BstkPremiumEnable:
				flag = MainEngine.Instance.SpecificVMBSHelper.PremiumEnable();
				break;
			case CommandBstk.BstkPremiumDisable:
				flag = MainEngine.Instance.SpecificVMBSHelper.PremiumDisable();
				break;
			case CommandBstk.BstkPromoEnable:
				flag = MainEngine.Instance.SpecificVMBSHelper.PromoEnable();
				break;
			case CommandBstk.BstkPromoDisable:
				flag = MainEngine.Instance.SpecificVMBSHelper.PromoDisable();
				break;
			case CommandBstk.DriveCompress:
				flag = MainEngine.Instance.AnyVMCompressor.DriveCompress(name);
				break;
			case CommandBstk.DriveZeroFill:
				flag = MainEngine.Instance.AnyVMCompressor.DriveZeroFill(name);
				break;
			}
			return flag.ToString();
		}

		public void Dispose()
		{
			StopAll();
		}
	}
}
