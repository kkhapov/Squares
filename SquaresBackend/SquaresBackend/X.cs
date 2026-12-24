using System.Text.Json;

namespace SquaresBackend;

public static class X
{
    public static JsonDocument GetInitialState()
    {
        return JsonDocument.Parse("{}");
    }
}
