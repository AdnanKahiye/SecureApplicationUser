namespace SecureApplicationUser.Models
{
    public class SecretItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
        public int OwnerUserId { get; set; }
    }
}
