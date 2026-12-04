using WashTrack.Domain;
namespace WashTrack.Application;

public interface IAuthService
{
    Task<string?> SignInAsync(string email, string password);

    Task<string?> SignUpAsync(
        string fullName,
        string email,
        string password,
        string? phoneNumber = null,
        string? defaultAddress = null
    );

    Task SignOutAsync();

    UserProfile? CurrentProfile { get; }
}