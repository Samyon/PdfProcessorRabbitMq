using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedLib.Contracts;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace PdfProcessingWorker.Infrastructure;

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
