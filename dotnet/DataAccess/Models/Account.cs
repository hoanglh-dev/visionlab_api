namespace DataAccess.Models;

public partial class Account
{
    public Guid Id { get; set; }

    public string? Email { get; set; }

    public byte[]? Password { get; set; }

    public byte[]? Salt { get; set; }

    public string? Name { get; set; }

    public string Role { get; set; } = "Editor";

    public int TokenVersion { get; set; }
}
