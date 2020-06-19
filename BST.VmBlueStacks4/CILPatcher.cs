using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using FileEx;
using Helpers;
using Mono.Cecil;
using Mono.Cecil.Cil;
using NLog;
using VmBlueStacks4.Internal;

namespace VmBlueStacks4
{
	internal class CILPatcher
	{
		private readonly Logger log = LogManager.GetCurrentClassLogger();

		public bool PromoPatch(string path)
		{
			bool flag = false;
			if (!File.Exists(path))
			{
				return false;
			}
			AssemblyDefinition assemblyDefinition = null;
			try
			{
				string text = path + "." + Utils.Random09(6) + ".bak";
				File.Copy(path, text, true);
				assemblyDefinition = AssemblyDefinition.ReadAssembly(text);
				MethodDefinition methodDefinition = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "BlueStacksUIUtils").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "GetHtmlHomeUrl");
				Instruction instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("&firstLaunchedVmName="));
				if (instruction != null)
				{
					instruction.Operand = "#Library#&firstLaunchedVmName=";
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
			string text = path + "." + Utils.Random09(6) + ".tmp";
			try
			{
				File.Copy(path, text, true);
				using (assemblyDefinition = AssemblyDefinition.ReadAssembly(text))
				{
					MethodDefinition methodDefinition = assemblyDefinition.MainModule.GetTypes().FirstOrDefault((TypeDefinition n) => n.Name == "BlueStacksUIUtils").Methods.FirstOrDefault((MethodDefinition n) => n.Name == "GetHtmlHomeUrl");
					Instruction instruction = methodDefinition.Body.Instructions.FirstOrDefault((Instruction i) => i.OpCode == OpCodes.Ldstr && i.Operand != null && i.Operand.ToString().Equals("#Library#&firstLaunchedVmName="));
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
	}
}
