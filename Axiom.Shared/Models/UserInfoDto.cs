namespace Axiom.Shared.Models;

public class UserInfoDto
{
    public long Id { get; set; }
    public string? UserEmail { get; set; }
    public string? UserFullName { get; set; }
    public string? UserPictureUrl { get; set; }
    public LookupDto? DefaultCompany { get; set; }
    public bool IsSystemAdmin { get; set; }
    public bool IsCompanyAdmin { get; set; }
    public string Initials => GetInitials();

    private string GetInitials()
    {
        var name = UserFullName;
        if (name is null)
            return string.Empty;

        var parts = name.Split(' ');

        return parts.Length == 1
            ? parts[0][0].ToString()
            : $"{parts[0][0]}{parts[^1][0]}";
    }
}