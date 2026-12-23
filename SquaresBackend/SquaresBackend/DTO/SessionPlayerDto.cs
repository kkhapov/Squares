namespace SquaresBackend.DTO;

public sealed class SessionPlayerDto
{
    public Guid SessionId { get; set; }

    public Guid UserId { get; set; }

    public short Seat { get; set; }
}
