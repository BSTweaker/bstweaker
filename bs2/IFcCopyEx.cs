namespace bs2
{
	internal interface IFcCopyEx
	{
		ReturnCode CopyDirectoryToAndroidTo(FileInfoEx_Android to);

		ReturnCode CopyDirectoryToWindowsTo(FileInfoEx_Windows to);

		ReturnCode CopyFileToAndroidTo(FileInfoEx_Android to);

		ReturnCode CopyFileToWindowsTo(FileInfoEx_Windows to);
	}
}
