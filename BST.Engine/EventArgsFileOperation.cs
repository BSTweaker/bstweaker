using System;
using FileEx;

namespace Engine
{
	public class EventArgsFileOperation : EventArgs
	{
		public IFileDirInfoEx[] Paths { get; private set; }

		public string InOut { get; private set; }

		public EventArgsFileOperation(string inOut, params IFileDirInfoEx[] paths)
		{
			InOut = inOut;
			Paths = paths;
		}
	}
}
