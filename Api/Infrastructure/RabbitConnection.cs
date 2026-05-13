using RabbitMQ.Client;

namespace Api.Infrastructure;

public class RabbitConnection : IAsyncDisposable
{
    public IConnection Connection { get; }
    public IChannel Channel { get; }

    public RabbitConnection(IConnection connection, IChannel channel)
    {
        Connection = connection;
        Channel = channel;
    }

    public async ValueTask DisposeAsync()
    {
        await Channel.DisposeAsync();
        await Connection.DisposeAsync();
    }
}
