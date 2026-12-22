namespace SquaresBackend.Entities;

public sealed class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string DisplayName { get; set; } = string.Empty;

    public bool IsGuest { get; set; } = true;
}
