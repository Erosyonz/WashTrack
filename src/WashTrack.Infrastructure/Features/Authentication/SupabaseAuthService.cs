using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using WashTrack.Application;
using WashTrack.Domain;
using WashTrack.Infrastructure.Models;

namespace WashTrack.Infrastructure.Services;

// Also acts as the Blazor AuthenticationStateProvider, so [Authorize(Roles = "Admin")] uses the role stored in public.profiles.
public class SupabaseAuthService : AuthenticationStateProvider, IAuthService
{
    private readonly Supabase.Client _db;
    private ClaimsPrincipal _principal = new(new ClaimsIdentity());
    public UserProfile? CurrentProfile { get; private set; }
    public SupabaseAuthService(Supabase.Client db) => _db = db;
    public override Task<AuthenticationState> GetAuthenticationStateAsync() => Task.FromResult(new AuthenticationState(_principal));

    
public async Task<string?> SignInAsync(string email, string password)
{
    try
    {
        var session = await _db.Auth.SignIn(email, password);

        if (session?.User?.Id == null)
            return "Sign-in failed. No authenticated user was returned.";

        // Parse the UUID before using it in the Supabase query.
        var userId = Guid.Parse(session.User.Id);

        var row = await _db.From<ProfileRow>()
            .Where(p => p.Id == userId)
            .Single();

        if (row == null)
            return "Profile not found.";

        CurrentProfile = new UserProfile
        {
            Id = row.Id,
            FullName = row.FullName,
            Email = row.Email,
            PhoneNumber = row.PhoneNumber,
            DefaultAddress = row.DefaultAddress,
            Role = Enum.Parse<UserRole>(row.Role)
        };

        _principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, row.Id.ToString()),
                    new Claim(ClaimTypes.Name, row.Email),
                    new Claim(ClaimTypes.Role, row.Role)
                },
                "supabase"
            )
        );

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

        return null;
    }
    catch (Exception ex)
    {
        return "Could not sign in: " + ex.Message;
    }
}


public async Task<string?> SignUpAsync(
    string fullName,
    string email,
    string password,
    string? phoneNumber = null,
    string? defaultAddress = null)
{
    try
    {
        await _db.Auth.SignUp(
            email,
            password,
            new Supabase.Gotrue.SignUpOptions
            {
                Data = new()
                {
                    ["full_name"] = fullName,
                    ["phone_number"] = phoneNumber ?? "",
                    ["default_address"] = defaultAddress ?? ""
                }
            }
        );

        return null;
    }
    catch (Exception ex)
    {
        return "Could not sign up: " + ex.Message;
    }
}


    public async Task SignOutAsync()
    {
        await _db.Auth.SignOut(); CurrentProfile = null; _principal = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
