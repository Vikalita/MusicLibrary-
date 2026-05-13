using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicLibrary_
{
    public class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public TimeSpan Duration { get; set; }
        public Song(string title, string artist, DateTime releaseDate, string genre, TimeSpan duration)
        {
            Title = title;
            Artist = artist;
            Genre = genre;
            ReleaseDate = releaseDate;
            Duration = duration;
        }
        public override string ToString()
        {
            return $"{Title} - {Artist} ({ReleaseDate.Year}, {Genre}, {Duration.Minutes}:{Duration.Seconds:D2})";
        }
        public int CompareTo(Song other)
        {
            if (other == null) return 1;
            return string.Compare(this.Title, other.Title, StringComparison.OrdinalIgnoreCase);
        }
    }
}