using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedLib.Contracts;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace PdfProcessingWorker.Infrastructure;

public class RabbitPublisher : IRabbitPublisher
{
    private readonly RabbitConnectionHolder _holder;
    private readonly RabbitMqSettings _settings;

    public RabbitPublisher(
        RabbitConnectionHolder holder,
        IOptions<RabbitMqSettings> options)
    {
        _holder = holder;
        _settings = options.Value;
    }

    public async Task PublishPdfUploadedAsync(PdfUploadedMessage message)
    {
        if (_holder.Channel is null)
            throw new InvalidOperationException("RabbitMQ channel not initialized");

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        await _holder.Channel.BasicPublishAsync(
            exchange: _settings.Exchange,
            routingKey: _settings.RoutingKey,
            body: body);
    }

   

}
