using DatingSite.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DatingSite.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<UserProfile> Profiles => Set<UserProfile>();
        public DbSet<Interest> Interests => Set<Interest>();
        public DbSet<ChatMessage> Messages => Set<ChatMessage>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Заполняем таблицу интересов
            builder.Entity<Interest>().HasData(
                new Interest { Id = 1, Name = "Программирование" },
                new Interest { Id = 2, Name = "Спорт" },
                new Interest { Id = 3, Name = "Кино" },
                new Interest { Id = 4, Name = "Путешествия" },
                new Interest { Id = 5, Name = "Музыка" },
                new Interest { Id = 6, Name = "Книги" }
            );

            // Заполняем начальные анкеты
            builder.Entity<UserProfile>().HasData(
                new UserProfile { Id = 1, Name = "Анна", Age = 22, City = "Тюмень", Bio = "Люблю прогулки по набережной и хорошие фильмы." },
                new UserProfile { Id = 2, Name = "Максим", Age = 25, City = "Москва", Bio = "Разрабатываю на C#, по выходным бегаю в парке." },
                new UserProfile { Id = 3, Name = "Елена", Age = 21, City = "Тюмень", Bio = "Ищу компанию для походов на концерты и занятий спортом." },
                new UserProfile { Id = 4, Name = "София", Age = 23, City = "Санкт-Петербург", Bio = "Играю на гитаре, изучаю фронтенд и обожаю авторское кино."},
                new UserProfile { Id = 5, Name = "Дмитрий", Age = 27, City = "Екатеринбург", Bio = "Обожаю походы с палатками, настольные игры и научную фантастику." },
                new UserProfile { Id = 6, Name = "Артем", Age = 25, City = "Екатеринбург", Bio = "Хожу в тренажерный зал, по вечерам смотрю триллеры и читаю биографии." }
            );

            // Привязываем интересы к анкетам в промежуточной таблице БД
            builder.Entity<UserProfile>().HasMany(u => u.Interests).WithMany(i => i.Users).UsingEntity(j => j.HasData(
                new { UsersId = 1, InterestsId = 3 },
                new { UsersId = 1, InterestsId = 4 },
                new { UsersId = 1, InterestsId = 6 },
                    
                new { UsersId = 2, InterestsId = 1 },
                new { UsersId = 2, InterestsId = 2 },
                new { UsersId = 2, InterestsId = 5 },

                new { UsersId = 3, InterestsId = 2 },
                new { UsersId = 3, InterestsId = 5 },
                    
                new { UsersId = 4, InterestsId = 4 },
                new { UsersId = 4, InterestsId = 6 },
                   
                new { UsersId = 5, InterestsId = 1 },
                new { UsersId = 5, InterestsId = 3 },
                new { UsersId = 5, InterestsId = 5 },
                   
                new { UsersId = 6, InterestsId = 2 },
                new { UsersId = 6, InterestsId = 3 },
                new { UsersId = 6, InterestsId = 6 }
                ));


            // Настраиваем связи сообщений 
            builder.Entity<ChatMessage>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ChatMessage>()
                .HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
