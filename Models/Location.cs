namespace ConcertApiJwt.Models
{
    public class Location
    {
        public int LocationId { get; set; }   // PK
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public int Capacity { get; set; }

        public ICollection<Concert>? Concerts { get; set; }
    }
}
