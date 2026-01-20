namespace ConcertApiJwt.Models
{
    public class Band
    {
        public int BandId { get; set; }   // PK
        public string Name { get; set; } = null!;
        public string Genre { get; set; } = null!;

        public ICollection<Concert>? Concerts { get; set; }
    }
}
