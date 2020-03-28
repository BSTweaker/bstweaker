namespace CustomControls
{
	internal static class FilePermissions
	{
		internal static bool IsSet(this Permissions flags, Permissions flag)
		{
			return (flags & flag) == flag;
		}

		internal static Permissions Set(this Permissions flags, Permissions flag)
		{
			return flags | flag;
		}

		internal static Permissions Remove(this Permissions flags, Permissions flag)
		{
			return flags & ~flag;
		}
	}
}
