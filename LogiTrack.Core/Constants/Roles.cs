namespace LogiTrack.Core.Constants;

public static class Roles
{
    public const string Manager = nameof(UserRole.Manager);
    public const string Staff   = nameof(UserRole.Staff);

    public static bool IsValid(string? role) =>
        role is not null && System.Enum.TryParse<UserRole>(role, out _);

    public static IEnumerable<string> GetRoles()
    {
        return Enum.GetNames<UserRole>();
    }
}
