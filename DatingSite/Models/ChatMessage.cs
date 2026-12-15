namespace DatingSite.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public UserProfile? Sender { get; set; }

        public int ReceiverId { get; set; }
        public UserProfile? Receiver { get; set; }

        public string Text { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
