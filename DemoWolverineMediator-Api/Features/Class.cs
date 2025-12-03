namespace DemoWolverineMediator_Api.Features;

public record Ping(string Message);
public record Pong(string Message);

public static class PingHandler
{
    public static Pong Handle(Ping command, TextWriter writer)
    {
        writer.WriteLine($"--- Handleling Ping: {command.Message}");
        return new Pong("Pong");
    }
}

public static class PongHandler
{
    public static async Task Handle(Pong command, TextWriter writer)
    {
        writer.WriteLine($"--- Handled Pong: {command.Message}");
    }
}
