using DbLib;
using PdfProcessingWorker;
using PdfProcessingWorker.Infrastructure;
using PdfProcessingWorker.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddSharedConfiguration(
    builder.Environment.ContentRootPath,
    builder.Environment.EnvironmentName);

builder.Services.AddSingleton<PdfTextExtractor>();

//builder.Services.AddHostedService<Worker>();

//db
builder.Services.AddScoped<IDapperServise>(_ =>
{
    var connectionString =
        builder.Configuration.GetConnectionString("Postgres")!;

    return new DapperServise(connectionString);
});
DapperConfiguration.Configure();
//rabbitMq
builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMq"));
//builder.Services.AddSingleton<RabbitConnectionHolder>();
//builder.Services.AddSingleton<IRabbitPublisher, RabbitPublisher>();
builder.Services.AddHostedService<PdfProcessingWorkerBg>();

//builder.Services.AddHostedService<RabbitInitializer>();

var host = builder.Build();
host.Run();
