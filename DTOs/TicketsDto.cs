public class TicketDto
{
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public int ConcertId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string ConcertName { get; set; } = string.Empty;
}
