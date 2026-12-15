namespace DatingSite.Services
{
    public class ChatNotificationService
    {
        public event Action? OnMessageSent;
        public void NotifyMessageSent() => OnMessageSent?.Invoke();
    }
}
