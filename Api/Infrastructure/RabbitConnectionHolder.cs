using RabbitMQ.Client;

namespace Api.Infrastructure;

public class RabbitConnectionHolder
{
    public IConnection? Connection { get; private set; }
    public IChannel? Channel { get; private set; }

    public void Set(IConnection connection, IChannel channel)
    {
        Connection = connection;
        Channel = channel;
    }
}
