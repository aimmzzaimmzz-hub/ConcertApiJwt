namespace ConcertApiJwt.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }   // PK

        // FK
        public int UserId { get; set; }
        public int ConcertId { get; set; }

        public DateTime PurchaseDate { get; set; }

        // Navigation
        public User? User { get; set; }
        public Concert? Concert { get; set; }
    }
}
