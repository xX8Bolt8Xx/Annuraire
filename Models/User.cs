namespace indiv_wpf.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string TelephoneFixe { get; set; } = null!;
        public string TelephonePortable { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int SiteId { get; set; }
        public int ServiceId { get; set; }
        public string Password { get; set; } = null!;
        public Site? Site { get; set; }
        public Service? Service { get; set; }
    }
}
