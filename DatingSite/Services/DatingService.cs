using DatingSite.Models;
using DatingSite.Models;
namespace DatingSite.Services
{
    public class DatingService
    {
        public List<Interest> AllInterests { get; } = new()
        {
            new Interest { Id = 1, Name = "Программирование" },
            new Interest { Id = 2, Name = "Спорт" },
            new Interest { Id = 3, Name = "Кино" },
            new Interest { Id = 4, Name = "Путешествия" },
            new Interest { Id = 5, Name = "Музыка" },
            new Interest { Id = 6, Name = "Книги" }
        };

        public List<UserProfile> Profiles { get; } = new();
        public List<ChatMessage> Messages { get; } = new();

        // Текущий авторизованный пользователь
        public UserProfile? CurrentUser { get; set; }

        // Событие для мгновенного обновления чата
        public event Action? OnMessageSent;
        public DatingService()
        {
            SeedData();
        }

        private void SeedData()
        {
            Profiles.Add(new UserProfile
            {
                Id = 1,
                Name = "Анна",
                Age = 22,
                City = "Тюмень",
                Bio = "Люблю прогулки по набережной и хорошие фильмы.",
                Interests = new List<Interest> { AllInterests[2], AllInterests[3], AllInterests[5] }
            });

            Profiles.Add(new UserProfile
            {
                Id = 2,
                Name = "Максим",
                Age = 25,
                City = "Москва",
                Bio = "Разрабатываю на C#, по выходным бегаю в парке.",
                Interests = new List<Interest> { AllInterests[0], AllInterests[1], AllInterests[4] }
            });

            Profiles.Add(new UserProfile
            {
                Id = 3,
                Name = "Елена",
                Age = 21,
                City = "Тюмень",
                Bio = "Ищу компанию для походов на концерты и занятий спортом.",
                Interests = new List<Interest> { AllInterests[1], AllInterests[4] }
            });

            Profiles.Add(new UserProfile
            {
                Id = 4,
                Name = "Дмитрий",
                Age = 27,
                City = "Санкт-Петербург",
                Bio = "Обожаю походы с палатками, настольные игры и фантастику.",
                Interests = new List<Interest> { AllInterests[3], AllInterests[5] } 
            });

            Profiles.Add(new UserProfile
            {
                Id = 5,
                Name = "София",
                Age = 23,
                City = "Екатеринбург",
                Bio = "Играю на гитаре, изучаю фронтенд и обожаю авторское кино.",
                Interests = new List<Interest> { AllInterests[0], AllInterests[2], AllInterests[4] } 
            });

            Profiles.Add(new UserProfile
            {
                Id = 6,
                Name = "Артём",
                Age = 24,
                City = "Тюмень",
                Bio = "Хожу в тренажерный зал, по вечерам смотрю триллеры и читаю биографии.",
                Interests = new List<Interest> { AllInterests[1], AllInterests[2], AllInterests[5] } 
            });

            Profiles.Add(new UserProfile
            {
                Id = 7,
                Name = "Виктория",
                Age = 26,
                City = "Казань",
                Bio = "Мечтаю объехать всю Азию, коллекционирую виниловые пластинки.",
                Interests = new List<Interest> { AllInterests[3], AllInterests[4] } 
            });

            Profiles.Add(new UserProfile
            {
                Id = 8,
                Name = "Илья",
                Age = 29,
                City = "Новосибирск",
                Bio = "Бэкенд-разработчик, в свободное время катаюсь на сноуборде и хожу на квизы.",
                Interests = new List<Interest> { AllInterests[0], AllInterests[1], AllInterests[3] }
            });
        }

        // Регистрация нового профиля
        public void RegisterUser(UserProfile profile)
        {
            profile.Id = Profiles.Any() ? Profiles.Max(p => p.Id) + 1 : 1;
            Profiles.Add(profile);
            CurrentUser = profile;
        }

        // Поиск и фильтрация профилей
        public IEnumerable<UserProfile> SearchProfiles(string searchQuery, int? interestId)
        {
            var query = Profiles.AsEnumerable();

            if (CurrentUser != null)
            {
                query = query.Where(p => p.Id != CurrentUser.Id);
            }

            // Поиск по имени или городу
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(p =>
                    p.Name.Contains(searchQuery, StringComparison.OrdinalIgnoreCase) ||
                    p.City.Contains(searchQuery, StringComparison.OrdinalIgnoreCase));
            }

            // Фильтр по интересу
            if (interestId.HasValue && interestId.Value > 0)
            {
                query = query.Where(p => p.Interests.Any(i => i.Id == interestId.Value));
            }

            return query.ToList();
        }

        // Отправка сообщения
        public void SendMessage(int senderId, int receiverId, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;

            Messages.Add(new ChatMessage
            {
                Id = Messages.Count + 1,
                SenderId = senderId,
                ReceiverId = receiverId,
                Text = text,
                SentAt = DateTime.Now
            });

            OnMessageSent?.Invoke();
        }

        // Получение истории переписки между двумя пользователями
        public List<ChatMessage> GetConversation(int user1Id, int user2Id)
        {
            return Messages
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                            (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .OrderBy(m => m.SentAt)
                .ToList();
        }
    };
}
