namespace Aims.Application.DTO.Auth
{
    public class RegisterRequest
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
        public string? Email { get; set; } 
        public string Name { get; set; } = null!;
        public RegisterRequest(string username, string password, string confirmPassword, string email, string name)
        {
            Username = username;
            Password = password;
            ConfirmPassword = confirmPassword;
            Email = email;
            Name = name;
        }
    }
}
