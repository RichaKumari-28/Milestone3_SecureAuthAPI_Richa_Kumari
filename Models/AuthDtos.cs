namespace SecureAuthAPI.Models
{
    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class OAuthDto
    {
        public string Provider { get; set; }
        public string Token { get; set; }
    }
}