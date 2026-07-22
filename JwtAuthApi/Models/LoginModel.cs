namespace JwtAuthApi.Entities;

public class LoginModel
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string FName { get; set; } = "";
    public string LName { get; set; } = "";
}