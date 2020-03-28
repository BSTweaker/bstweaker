// An outline of the library that comes with BlueStacks (its copy of VirtualBox's interface): only the parts that
// BSTweaker uses, made from those uses. It's here to build against. The program loads the real one from BlueStacks.
namespace BstkTypeLib
{
	public enum AccessMode { }

	public enum DeviceType { }

	public interface IConsole
	{
		IMachine Machine { get; }
	}

	public interface IMachine
	{
		ISharedFolder[] SharedFolders { get; }
		int Accessible { get; }
		string Name { get; }
		uint SessionPID { get; }
		IMedium GetMedium(string p0, int p1, int p2);
		IMediumAttachment[] GetMediumAttachmentsOfController(string p0);
		void AttachDevice(string p0, int p1, int p2, DeviceType p3, IMedium p4);
		void DetachDevice(string p0, int p1, int p2);
		void LockMachine(Session p0, LockType p1);
		void SaveSettings();
	}

	public interface IMedium
	{
		IMedium Parent { get; }
		IMedium[] Children { get; }
		long LogicalSize { get; }
		long Size { get; }
		string Id { get; }
		string Location { get; }
		string Name { get; }
		MediumType Type { set; }
		IProgress CloneToBase(IMedium p0, MediumVariant[] p1);
		IProgress Compact();
		IProgress CreateBaseStorage(long p0, MediumVariant[] p1);
		IProgress MergeTo(IMedium p0);
		IProgress SetLocation(string p0);
		void Close();
	}

	public interface IMediumAttachment
	{
		IMedium Medium { get; }
		int Device { get; }
		int Port { get; }
	}

	public interface IProgress
	{
		int Completed { get; }
		uint Percent { get; }
	}

	public interface ISession
	{
		IConsole Console { get; }
		SessionState State { get; }
		void UnlockMachine();
	}

	public interface ISharedFolder
	{
		string HostPath { get; }
		string Name { get; }
	}

	public interface IVirtualBox
	{
		IMachine[] Machines { get; }
		IMedium[] HardDisks { get; }
		IMachine FindMachine(string p0);
		IMedium CreateMedium(string p0, string p1, AccessMode p2, DeviceType p3);
		IMedium OpenMedium(string p0, DeviceType p1, AccessMode p2, int p3);
	}

	public interface IVirtualBoxClient
	{
		Session Session { get; }
		VirtualBox VirtualBox { get; }
	}

	public enum LockType { }

	public enum MediumType { }

	public enum MediumVariant { }

	public interface Session : ISession
	{
	}

	public enum SessionState { }

	public interface VirtualBox : IVirtualBox
	{
	}

	public class VirtualBoxClientClass : IVirtualBoxClient
	{
		public Session Session { get { return null; } }
		public VirtualBox VirtualBox { get { return null; } }
	}
}
