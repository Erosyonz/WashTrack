namespace WashTrack.Domain;

public class UserProfile
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }
    public string? DefaultAddress { get; set; }
}
