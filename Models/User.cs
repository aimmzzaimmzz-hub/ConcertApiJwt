namespace ConcertApiJwt.Models
{
    public class User
    {
        public int UserId { get; set; }   // PK
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
         public string Role { get; set; } = "User";
    }
}
