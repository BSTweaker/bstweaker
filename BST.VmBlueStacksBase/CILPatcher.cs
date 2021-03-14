using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using FileEx;
using Helpers;
using Mono.Cecil;
using Mono.Cecil.Cil;
using NLog;
using VmBlueStacksBase.Internal;

namespace VmBlueStacksBase
{
	internal class CILPatcher
	{
		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public bool PromoPatch(string path)
		{
			bool flag = false;
			string text = string.Empty;
			if (!File.Exists(path))
			{
				return false;
			}
			AssemblyDefinition assemblyDefinition = null;
			try
			{
				text = path + "." + Utils.Random09(6) + ".bak";
				File.Copy(path, text, true);
				assemblyDefinition = AssemblyDefinition.ReadAssembly(text);
				MethodDefinition methodDefinition = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "BlueStacksUIUtils").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "GetHtmlHomeUrl");
				Instruction instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&firstLaunchedVmName="));
				if (instruction != null)
				{
					instruction.Operand = "#Library#&1=1&firstLaunchedVmName=";
					flag = true;
				}
				instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&vmId="));
				if (instruction != null)
				{
					instruction.Operand = "&partner=msi2&vmId=";
					flag = true;
				}
				instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&vmName="));
				if (instruction != null)
				{
					instruction.Operand = "&country=msi2&vmName=";
					flag = true;
				}
				if (methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&oem=msi2")) == null)
				{
					ILProcessor iLProcessor = methodDefinition.Body.GetILProcessor();
					MethodInfo method = Type.GetType("System.String").GetMethod("Replace", new Type[2]
					{
						typeof(string),
						typeof(string)
					});
					MethodReference method2 = assemblyDefinition.MainModule.ImportReference(method);
					string text2 = ((RegistryManager.Oem == "") ? "bgp" : Regex.Replace(RegistryManager.Oem, "^_", ""));
					Instruction instruction2 = iLProcessor.Create(OpCodes.Ldstr, "&oem=" + text2);
					Instruction instruction3 = iLProcessor.Create(OpCodes.Ldstr, "&oem=msi2");
					Instruction instruction4 = iLProcessor.Create(OpCodes.Callvirt, method2);
					Instruction target = methodDefinition.Body.Instructions.Last();
					iLProcessor.InsertBefore(target, instruction2);
					iLProcessor.InsertBefore(target, instruction3);
					iLProcessor.InsertBefore(target, instruction4);
					flag = true;
				}
				if (flag)
				{
					assemblyDefinition.Write(path, new WriterParameters());
					Thread.Sleep(1);
					using (File.OpenRead(path))
					{
					}
				}
				else
				{
					assemblyDefinition.Dispose();
					File.Delete(text);
				}
			}
			catch (Exception value)
			{
				assemblyDefinition?.Dispose();
				Restore(text, path);
				log.Error(value);
				return false;
			}
			finally
			{
				assemblyDefinition?.Dispose();
			}
			return true;
		}

		public bool PromoUnPatch(string path)
		{
			bool flag = false;
			if (!File.Exists(path))
			{
				return false;
			}
			AssemblyDefinition assemblyDefinition = null;
			string text = path + "." + Utils.Random09(6) + ".bak";
			try
			{
				File.Copy(path, text, true);
				using (assemblyDefinition = AssemblyDefinition.ReadAssembly(text))
				{
					MethodDefinition methodDefinition = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "BlueStacksUIUtils").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "GetHtmlHomeUrl");
					Instruction instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("#Library#&1=1&firstLaunchedVmName="));
					if (instruction != null)
					{
						instruction.Operand = "&firstLaunchedVmName=";
						flag = true;
					}
					instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&partner=msi2&vmId="));
					if (instruction != null)
					{
						instruction.Operand = "&vmId=";
						flag = true;
					}
					instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&country=msi2&vmName="));
					if (instruction != null)
					{
						instruction.Operand = "&vmName=";
						flag = true;
					}
					Instruction instruction2 = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&oem=msi2"));
					if (instruction2 != null)
					{
						string bgp = ((RegistryManager.Oem == "") ? "bgp" : Regex.Replace(RegistryManager.Oem, "^_", ""));
						Instruction next = instruction2.Next;
						Instruction instruction3 = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&oem=" + bgp));
						ILProcessor iLProcessor = methodDefinition.Body.GetILProcessor();
						if (instruction3 != null && next != null)
						{
							iLProcessor.Remove(next);
							iLProcessor.Remove(instruction3);
							iLProcessor.Remove(instruction2);
							flag = true;
						}
					}
					if (flag)
					{
						assemblyDefinition.Write(path);
					}
				}
			}
			catch (Exception value)
			{
				assemblyDefinition?.Dispose();
				Restore(text, path);
				log.Error(value);
				return false;
			}
			finally
			{
				assemblyDefinition?.Dispose();
				FileExW.TryToDelete(text);
			}
			return true;
		}

		public bool PremiumPatch(string path)
		{
			bool flag = false;
			string text = string.Empty;
			if (!File.Exists(path))
			{
				return false;
			}
			AssemblyDefinition assemblyDefinition = null;
			try
			{
				text = path + "." + Utils.Random09(6) + ".bak";
				File.Copy(path, text, true);
				assemblyDefinition = AssemblyDefinition.ReadAssembly(text);
				Instruction instruction = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "RegistryManager").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "get_IsPremium").Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ret)?.Previous;
				if (instruction != null && instruction.OpCode == OpCodes.Ldc_I4_0)
				{
					instruction.OpCode = OpCodes.Ldc_I4_1;
					flag = true;
				}
				if (flag)
				{
					assemblyDefinition.Write(path);
					Thread.Sleep(1);
					using (File.OpenRead(path))
					{
					}
				}
				else
				{
					assemblyDefinition.Dispose();
					File.Delete(text);
				}
			}
			catch (Exception value)
			{
				assemblyDefinition?.Dispose();
				Restore(text, path);
				log.Error(value);
				return false;
			}
			finally
			{
				assemblyDefinition?.Dispose();
			}
			return true;
		}

		public bool PremiumUnPatch(string path)
		{
			bool flag = false;
			string text = string.Empty;
			if (!File.Exists(path))
			{
				return false;
			}
			AssemblyDefinition assemblyDefinition = null;
			try
			{
				text = path + "." + Utils.Random09(6) + ".bak";
				File.Copy(path, text, true);
				assemblyDefinition = AssemblyDefinition.ReadAssembly(text);
				Instruction instruction = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "RegistryManager").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "get_IsPremium").Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ret)?.Previous;
				if (instruction != null && instruction.OpCode == OpCodes.Ldc_I4_1)
				{
					instruction.OpCode = OpCodes.Ldc_I4_0;
					flag = true;
				}
				if (flag)
				{
					assemblyDefinition.Write(path);
				}
				else
				{
					assemblyDefinition.Dispose();
					File.Delete(text);
				}
			}
			catch (Exception value)
			{
				assemblyDefinition?.Dispose();
				Restore(text, path);
				log.Error(value);
				return false;
			}
			finally
			{
				assemblyDefinition?.Dispose();
			}
			return true;
		}

		public BlueStacksVMBaseMainHelpersBase.PatternStateEnum PremiumGetState(string path)
		{
			BlueStacksVMBaseMainHelpersBase.PatternStateEnum result = BlueStacksVMBaseMainHelpersBase.PatternStateEnum.Error;
			if (!File.Exists(path))
			{
				return result;
			}
			AssemblyDefinition assemblyDefinition = null;
			try
			{
				assemblyDefinition = AssemblyDefinition.ReadAssembly(path);
				Instruction instruction = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "RegistryManager").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "get_IsPremium").Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ret)?.Previous;
				if (instruction != null)
				{
					result = ((instruction.OpCode == OpCodes.Ldc_I4_1) ? BlueStacksVMBaseMainHelpersBase.PatternStateEnum.Patched : ((!(instruction.OpCode == OpCodes.Ldc_I4_0)) ? BlueStacksVMBaseMainHelpersBase.PatternStateEnum.PatternNotFound : BlueStacksVMBaseMainHelpersBase.PatternStateEnum.NotPatched));
				}
			}
			catch (Exception value)
			{
				log.Error(value);
			}
			finally
			{
				assemblyDefinition?.Dispose();
			}
			return result;
		}

		private void Restore(string pathBak, string pathOriginal)
		{
			try
			{
				if (File.Exists(pathBak) && new FileInfoExW(pathBak).Length > 0)
				{
					File.Copy(pathBak, pathOriginal, true);
					if (new FileInfoExW(pathBak).Length == new FileInfoExW(pathOriginal).Length)
					{
						FileExW.TryToDelete(pathBak);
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
