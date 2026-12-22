namespace SquaresBackend.Entities;

public sealed class SessionPlayer
{
    public Guid SessionId { get; set; }

    public Guid UserId { get; set; }

    public short Seat { get; set; }
}
