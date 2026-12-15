namespace DatingSite.Models
{
    public class Interest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<UserProfile> Users { get; set; } = new();
    }
}
