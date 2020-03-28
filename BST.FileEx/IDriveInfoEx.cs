namespace FileEx
{
	internal interface IDriveInfoEx
	{
		string Name { get; }

		long AvailableFreeSpace { get; }

		long UsedSpace { get; }

		long TotalSize { get; }
	}
}
