namespace Engine
{
	public class EventArgsTotalFileProgress : EventArgsProgress
	{
		public string FileName { get; }

		public int CurrentIndex { get; }

		public int TotalCount { get; }

		public EventArgsTotalFileProgress(int percent, string fileName, int currentIndex, int totalCount)
			: base(percent)
		{
			FileName = fileName;
			CurrentIndex = currentIndex;
			TotalCount = totalCount;
		}
	}
}
