namespace SquaresBackend.DTO;

public sealed class AppUserDto
{
    public Guid Id { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public bool IsGuest { get; set; } = true;
}
