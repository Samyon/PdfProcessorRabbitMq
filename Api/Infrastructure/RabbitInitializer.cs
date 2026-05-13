using Microsoft.Extensions.Options;
using RabbitMQ.Client;


namespace Api.Infrastructure;

public class RabbitInitializer : IHostedService
{
    private readonly RabbitMqSettings _settings;
    private readonly IServiceProvider _provider;

    public RabbitInitializer(
        IOptions<RabbitMqSettings> options,
        IServiceProvider provider)
    {
        _settings = options.Value;
        _provider = provider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password
        };

        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            _settings.Exchange,
            ExchangeType.Direct,
            durable: true);

        await channel.QueueDeclareAsync(
            _settings.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            _settings.Queue,
            _settings.Exchange,
            _settings.RoutingKey);

        // регистрируем singleton вручную
        var holder = _provider.GetRequiredService<RabbitConnectionHolder>();
        holder.Set(connection, channel);
    }

    public Task StopAsync(CancellationToken cancellationToken)
        => Task.CompletedTask;
}