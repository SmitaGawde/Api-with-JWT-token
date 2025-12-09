namespace EmployeeApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string username { get; set; }
        public string PasswordHadh { get; set; }
        public string role { get; set; }
        public string refreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
    }
}
