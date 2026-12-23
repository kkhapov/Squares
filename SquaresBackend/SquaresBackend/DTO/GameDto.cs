namespace SquaresBackend.DTO;

public sealed class GameDto
{
    public string Id { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public short MinPlayers { get; set; } = 1;

    public short MaxPlayers { get; set; } = 2;

    public bool IsActive { get; set; } = false;
}
