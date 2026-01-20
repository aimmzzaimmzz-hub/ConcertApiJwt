namespace ConcertApiJwt.Models
{
    public class Concert
    {
        public int ConcertId { get; set; }   // PK
        public string Title { get; set; } = null!;
        public DateTime Date { get; set; }
        public decimal TicketPrice { get; set; }

        // FK
        public int BandId { get; set; }
        public int LocationId { get; set; }

        // Navigation
        public Band? Band { get; set; }
        public Location? Location { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
