namespace Auth.Api.Dtos;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEnUtc { get; set; }
    public List<string> Roles { get; set; } = new();
}