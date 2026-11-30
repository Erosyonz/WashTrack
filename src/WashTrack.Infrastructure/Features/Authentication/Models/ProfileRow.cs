
using Postgrest.Attributes;
using Postgrest.Models;

namespace WashTrack.Infrastructure.Models;

[Table("profiles")]
public class ProfileRow : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = "";

    [Column("email")]
    public string Email { get; set; } = "";

    [Column("phone_number")]
    public string? PhoneNumber { get; set; }

    [Column("role")]
    public string Role { get; set; } = "User";

    [Column("default_address")]
    public string? DefaultAddress { get; set; }

    [Column("latitude")]
    public double? Latitude { get; set; }

    [Column("longitude")]
    public double? Longitude { get; set; }
}
