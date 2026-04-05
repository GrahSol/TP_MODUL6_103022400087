using System;
using System.Diagnostics;

class Program
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            Debug.Assert(title != null, "Judul track tidak boleh null.");
            Debug.Assert(title.Length <= 100, "Judul track maksimal 100 karakter.");

            this.title = title;
            Random rnd = new Random();
            this.id = rnd.Next(10000, 99999);
            this.playCount = 0;
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 10000000, "Batas maksimal penambahan play count adalah 10.000.000");

            try
            {
                checked
                {
                    this.playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("\nGagal nambahin angka, Play Count telah mencapai batas maksimal (Overflow)!");
            }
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
            track1.PrintTrackDetails();

            for (int i = 0; i < 300; i++)
            {
                track1.IncreasePlayCount(10000000);
            }

            Console.WriteLine("\nKondisi Akhir:");
            track1.PrintTrackDetails();
        }
    }
}