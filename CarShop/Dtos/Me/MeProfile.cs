namespace CarShop.Dtos.Me
{
    public class MeProfile
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? IdentityNumber { get; set; }
        public string AuthProvider { get; set; } = string.Empty;
        public bool IsProfileCompleted { get; set; }
    }
}
