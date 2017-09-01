namespace bs
{
	public class Gps
	{
		public int Source { get; set; }

		public string Latitude { get; set; }

		public string Longitude { get; set; }

		public Gps()
		{
		}

		public Gps(string Latitude, string Longitude)
		{
			this.Latitude = Latitude;
			this.Longitude = Longitude;
			Source = 8;
		}
	}
}
