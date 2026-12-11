using System.ComponentModel.DataAnnotations;
namespace DatingSite.Models
{
    public class UserProfilecs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; set; } = string.Empty;

        [Range(18, 99, ErrorMessage = "Возраст должен быть от 18 до 99 лет")]
        public int Age { get; set; } = 20;

        [Required(ErrorMessage = "Укажите город")]
        public string City { get; set; } = string.Empty;

        public string Bio { get; set; } = string.Empty;

        public List<Interest> Interests { get; set; } = new();
    }
}
