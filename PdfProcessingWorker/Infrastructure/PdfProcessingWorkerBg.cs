using DbLib;
using Microsoft.Extensions.Options;
using PdfProcessingWorker.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SharedLib;
using SharedLib.Contracts;
using SharedLib.Models;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace PdfProcessingWorker.Infrastructure;

public class PdfProcessingWorkerBg : BackgroundService
{
    //private readonly RabbitConnectionHolder _holder;
    private readonly RabbitMqSettings _settings;
    //private readonly IDapperServise _db;
    private readonly string _contentRoot;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly PdfTextExtractor _extractor;

    public PdfProcessingWorkerBg(
        //RabbitConnectionHolder holder,
        IOptions<RabbitMqSettings> options,
        //IDapperServise db,
        IHostEnvironment env,
        IServiceScopeFactory scopeFactory,
        PdfTextExtractor extractor
        )
    {
        //_holder = holder;
        _settings = options.Value;
        //_db = db;
        _scopeFactory = scopeFactory;
        _contentRoot = env.ContentRootPath;
        _extractor = extractor;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.Username,
            Password = _settings.Password
        };

        await using var connection =
            await factory.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(
            exchange: _settings.Exchange,
            type: ExchangeType.Direct,
            durable: true);

        await channel.QueueDeclareAsync(
            queue: _settings.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false);

        await channel.QueueBindAsync(
            queue: _settings.Queue,
            exchange: _settings.Exchange,
            routingKey: _settings.RoutingKey);

        var consumer =
            new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();

                var json = Encoding.UTF8.GetString(body);

                var message =
                    JsonSerializer.Deserialize<PdfUploadedMessage>(json);

                if (message is null)
                    return;

                Console.WriteLine(
                    $"Received document: {message.DocumentId}");
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IDapperServise>();

                // save to PostgreSQL
                var sql = @" UPDATE documents set
                               processed_at = @ProcessedAt,
                               status = @Status
                               WHERE id = @Id";

                await db.ExecuteAsync(sql, new
                {
                    Id = message.DocumentId,
                    ProcessedAt = DateTime.UtcNow,
                    Status = DocumentStatus.Processing.ToString()
                });


                try
                {

                    // PDF parsing
                    var fileNameWithPath = Path.GetFullPath(Path.Combine(
                              _contentRoot,
                              "..",
                              "SharedLib",
                              "Files",
                              message.DocumentId + ".pdf"));
                    var text = _extractor.GetTextFromPdf(fileNameWithPath);
                    // save to PostgreSQL
                    sql = @" UPDATE documents
                               SET extracted_text = @ExtractedText, status = @Status, processed_at = @ProcessedAt
                               WHERE id = @Id";

                    await db.ExecuteAsync(sql, new
                    {
                        Id = message.DocumentId,
                        ProcessedAt = DateTime.UtcNow,
                        Status = DocumentStatus.Completed.ToString(),
                        ExtractedText = text
                    });

                }
                catch (Exception e)
                {
                    // save to PostgreSQL
                    sql = @" UPDATE documents set
                               processed_at = @Processed_at, status = @Status, error_message = @ErrorMessage
                               WHERE id = @Id";

                    await db.ExecuteAsync(sql, new
                    {
                        Id = message.DocumentId,
                        Processed_at = DateTime.UtcNow,
                        Status = DocumentStatus.Failed.ToString(),
                        ErrorMessage = e.ToString()
                    });

                }

                await channel.BasicAckAsync(
                    ea.DeliveryTag,
                    false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                // сообщение вернётся в очередь
            }
        };

        await channel.BasicConsumeAsync(
            queue: _settings.Queue,
            autoAck: false,
            consumerTag: string.Empty,
            noLocal: false,
            exclusive: false,
            arguments: null,
            consumer: consumer);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);





    }
}
