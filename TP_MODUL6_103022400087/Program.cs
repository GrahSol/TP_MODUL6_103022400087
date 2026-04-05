class Program {
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            this.title = title;
            Random rnd = new Random();
            this.id = rnd.Next(10000, 99999);
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            this.playCount += count;
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine($"ID Track    : {this.id}");
            Console.WriteLine($"Judul Lagu  : {this.title}");
            Console.WriteLine($"Play Count  : {this.playCount}");
            Console.WriteLine("-----------------------------------");
        }

        static void Main(string[] args)
        {
            SayaMusicTrack track1 = new SayaMusicTrack("(Just Like) Starting Over - John Lennon");
            track1.IncreasePlayCount(150);
            track1.PrintTrackDetails();
        }
    }

}

