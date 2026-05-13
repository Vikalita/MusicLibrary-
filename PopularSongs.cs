using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicLibrary_
{
    public static class PopularSongs
    {
        private static List<Song> songs = new List<Song>();
        public static IEnumerable<Song> GetSongs() => songs;
        public static void AddSong(Song song) => songs.Add(song);
        public static void RemoveSong(Song song)
        {
            if (!songs.Contains(song))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: такой песни не существует.");
                Console.ResetColor();
            }
            else
            {
                songs.Remove(song);
            }
        }
        public static Song FindSong(string title)
        {
            return songs.FirstOrDefault(s => s.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }
        public static void SortByTitle()
        {
            songs.Sort((s1, s2) => string.Compare(s1.Title, s2.Title, StringComparison.OrdinalIgnoreCase));
        }
        public static void SortByDate()
        {
            songs.Sort((s1, s2) => s1.ReleaseDate.CompareTo(s2.ReleaseDate));
        }
        public static void SortByDuration()
        {
            songs.Sort((s1, s2) => s1.Duration.CompareTo(s2.Duration));
        }
        public static int CountMusic()
        {
            return songs.Count;
        }
    }
}