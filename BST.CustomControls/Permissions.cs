using System;

namespace CustomControls
{
	[Flags]
	internal enum Permissions
	{
		None = 0,
		OtherExecute = 1,
		OtherWrite = 2,
		OtherRead = 4,
		GroupExecute = 8,
		GroupWrite = 0x10,
		GroupRead = 0x20,
		OwnerExecute = 0x40,
		OwnerWrite = 0x80,
		OwnerRead = 0x100,
		StickyBit = 0x200,
		SetGid = 0x400,
		SetUid = 0x800
	}
}
