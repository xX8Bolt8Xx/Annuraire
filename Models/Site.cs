namespace indiv_wpf.Models
{
    public class Site
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
