namespace VmBlueStacksBase.Internal
{
	public class InstanceRegistry : WinRegistry
	{
		public static string Oem = RegistryManager.Oem;

		private string mAndroidKeyPath;

		private string mBaseKeyPath;

		private string mBlockDevice0KeyPath;

		private string mBlockDevice1KeyPath;

		private string mBlockDevice2KeyPath;

		private string mBlockDevice3KeyPath;

		private string mBlockDevice4KeyPath;

		private string mBlockDeviceKeyPath;

		private string mFrameBuffer0KeyPath;

		private string mFrameBufferKeyPath;

		private string mNetwork0KeyPath;

		private string mNetworkKeyPath;

		private string mNetworkRedirectKeyPath;

		private string mSharedFolder0KeyPath;

		private string mSharedFolder1KeyPath;

		private string mSharedFolder2KeyPath;

		private string mSharedFolder3KeyPath;

		private string mSharedFolder4KeyPath;

		private string mSharedFolder5KeyPath;

		private string mSharedFolderKeyPath;

		private string mVmConfigKeyPath;

		private string mVmId;

		private string displayName;

		private int guestWidth;

		private int guestHeight;

		private int bstAdbPort;

		private int bstAndroidPort;

		private int frontendServerPort;

		public int GuestWidth
		{
			get
			{
				if (guestWidth == 0)
				{
					guestWidth = Read(mFrameBuffer0KeyPath, "GuestWidth", 0);
				}
				return guestWidth;
			}
		}

		public int GuestHeight
		{
			get
			{
				if (guestHeight == 0)
				{
					guestHeight = Read(mFrameBuffer0KeyPath, "GuestHeight", 0);
				}
				return guestHeight;
			}
		}

		public int BstAdbPort
		{
			get
			{
				if (bstAdbPort == 0)
				{
					bstAdbPort = Read(mVmConfigKeyPath, "BstAdbPort", 5555);
				}
				return bstAdbPort;
			}
		}

		public int BstAndroidPort
		{
			get
			{
				if (bstAndroidPort == 0)
				{
					bstAndroidPort = Read(mVmConfigKeyPath, "BstAndroidPort", 9999);
				}
				return bstAndroidPort;
			}
		}

		public int FrontendServerPort
		{
			get
			{
				if (frontendServerPort == 0)
				{
					frontendServerPort = Read(mVmConfigKeyPath, "FrontendServerPort", 2881);
				}
				return frontendServerPort;
			}
		}

		public string DisplayName => displayName ?? (displayName = Read(mVmConfigKeyPath, "DisplayName", "BlueStacks"));

		public InstanceRegistry(string vmId)
		{
			mBaseKeyPath = "";
			mAndroidKeyPath = "";
			mBlockDeviceKeyPath = "";
			mBlockDevice0KeyPath = "";
			mBlockDevice1KeyPath = "";
			mBlockDevice2KeyPath = "";
			mBlockDevice3KeyPath = "";
			mBlockDevice4KeyPath = "";
			mVmConfigKeyPath = "";
			mFrameBufferKeyPath = "";
			mFrameBuffer0KeyPath = "";
			mNetworkKeyPath = "";
			mNetwork0KeyPath = "";
			mNetworkRedirectKeyPath = "";
			mSharedFolderKeyPath = "";
			mSharedFolder0KeyPath = "";
			mSharedFolder1KeyPath = "";
			mSharedFolder2KeyPath = "";
			mSharedFolder3KeyPath = "";
			mSharedFolder4KeyPath = "";
			mSharedFolder5KeyPath = "";
			mVmId = vmId;
			Init();
		}

		private void Init()
		{
			mBaseKeyPath = "Software\\BlueStacks" + Oem;
			mAndroidKeyPath = mBaseKeyPath + "\\Guests\\" + mVmId;
			mBlockDeviceKeyPath = mAndroidKeyPath + "\\BlockDevice";
			mBlockDevice0KeyPath = mAndroidKeyPath + "\\BlockDevice\\0";
			mBlockDevice1KeyPath = mAndroidKeyPath + "\\BlockDevice\\1";
			mBlockDevice2KeyPath = mAndroidKeyPath + "\\BlockDevice\\2";
			mBlockDevice3KeyPath = mAndroidKeyPath + "\\BlockDevice\\3";
			mBlockDevice4KeyPath = mAndroidKeyPath + "\\BlockDevice\\4";
			mVmConfigKeyPath = mAndroidKeyPath + "\\Config";
			mFrameBufferKeyPath = mAndroidKeyPath + "\\FrameBuffer";
			mFrameBuffer0KeyPath = mAndroidKeyPath + "\\FrameBuffer\\0";
			mNetworkKeyPath = mAndroidKeyPath + "\\Network";
			mNetwork0KeyPath = mAndroidKeyPath + "\\Network\\0";
			mNetworkRedirectKeyPath = mAndroidKeyPath + "\\Network\\Redirect";
			mSharedFolderKeyPath = mAndroidKeyPath + "\\SharedFolder";
			mSharedFolder0KeyPath = mAndroidKeyPath + "\\SharedFolder\\0";
			mSharedFolder1KeyPath = mAndroidKeyPath + "\\SharedFolder\\1";
			mSharedFolder2KeyPath = mAndroidKeyPath + "\\SharedFolder\\2";
			mSharedFolder3KeyPath = mAndroidKeyPath + "\\SharedFolder\\3";
			mSharedFolder4KeyPath = mAndroidKeyPath + "\\SharedFolder\\4";
			mSharedFolder5KeyPath = mAndroidKeyPath + "\\SharedFolder\\5";
		}
	}
}
