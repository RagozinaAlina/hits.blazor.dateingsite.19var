using DatingSite.Data;
using DatingSite.Models;
using Microsoft.EntityFrameworkCore;

namespace DatingSite.Services
{
    public class DatingService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
        private readonly ChatNotificationService _chatNotifier;

        public UserProfile? CurrentUser { get; set; }

        public DatingService(IDbContextFactory<ApplicationDbContext> dbFactory, ChatNotificationService chatNotifier)
        {
            _dbFactory = dbFactory;
            _chatNotifier = chatNotifier;
        }

        public async Task<List<Interest>> GetAllInterestsAsync()
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            return await db.Interests.ToListAsync();
        }

        public async Task RegisterUserAsync(UserProfile profile, List<int> selectedInterestIds)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            profile.Interests = await db.Interests
                .Where(i => selectedInterestIds.Contains(i.Id))
                .ToListAsync();

            db.Profiles.Add(profile);
            await db.SaveChangesAsync();

            CurrentUser = profile;
        }

        public async Task<List<UserProfile>> SearchProfilesAsync(string searchQuery, int? interestId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            var query = db.Profiles
                .Include(p => p.Interests)
                .AsQueryable();

            if (CurrentUser != null)
            {
                query = query.Where(p => p.Id != CurrentUser.Id);
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(p =>
                    EF.Functions.Like(p.Name, $"%{searchQuery}%") ||
                    EF.Functions.Like(p.City, $"%{searchQuery}%"));
            }

            if (interestId.HasValue && interestId.Value > 0)
            {
                query = query.Where(p => p.Interests.Any(i => i.Id == interestId.Value));
            }

            return await query.ToListAsync();
        }

        public async Task<UserProfile?> GetProfileByIdAsync(int id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            return await db.Profiles
                .Include(p => p.Interests)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task SendMessageAsync(int senderId, int receiverId, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            using var db = await _dbFactory.CreateDbContextAsync();
            db.Messages.Add(new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Text = text,
                SentAt = DateTime.Now
            });

            await db.SaveChangesAsync();
            _chatNotifier.NotifyMessageSent();
        }

        public async Task<List<ChatMessage>> GetConversationAsync(int user1Id, int user2Id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            return await db.Messages
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                            (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task ClearConversationAsync(int user1Id, int user2Id)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            await db.Messages
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                            (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .ExecuteDeleteAsync();

            _chatNotifier.NotifyMessageSent();
        }

        public async Task<List<UserProfile>> GetChatPartnersAsync(int currentUserId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            var partnerIds = await db.Messages
                .Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId)
                .Select(m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToListAsync();

            return await db.Profiles
                .Where(p => partnerIds.Contains(p.Id))
                .ToListAsync();
        }


        public async Task LoginAsGuestAsync()
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            var guest = await db.Profiles
                .Include(p => p.Interests)
                .FirstOrDefaultAsync(p => p.Name == "Гость");

            if (guest == null)
            {
                guest = new UserProfile
                {
                    Name = "Гость",
                    Age = 20,
                    City = "Тюмень",
                    Bio = "Гостевой аккаунт для просмотра анкет и общения."
                };
                db.Profiles.Add(guest);
                await db.SaveChangesAsync();
            }

            CurrentUser = guest;
        }
        public async Task DeleteProfileAsync(int profileId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();

            await db.Messages
                .Where(m => m.SenderId == profileId || m.ReceiverId == profileId)
                .ExecuteDeleteAsync();

            var profile = await db.Profiles
                .Include(p => p.Interests)
                .FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile != null)
            {
                db.Profiles.Remove(profile);
                await db.SaveChangesAsync();
            }

            if (CurrentUser?.Id == profileId)
            {
                CurrentUser = null;
            }
        }
    }
}
