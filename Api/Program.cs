using Api;
using Api.Infrastructure;
using Api.Services;
using Api.Services.Interfaces;
using DbLib;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);


builder.Configuration.AddSharedConfiguration(
    builder.Environment.ContentRootPath,
    builder.Environment.EnvironmentName);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile =
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

//document
builder.Services.AddScoped<IDocumentService, DocumentService>();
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
builder.Services.AddSingleton<RabbitConnectionHolder>();
builder.Services.AddSingleton<IRabbitPublisher, RabbitPublisher>();
builder.Services.AddHostedService<RabbitInitializer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();

    app.MapGet("/", () => Results.Redirect("/swagger"));
}



app.MapControllers();

app.Run();

























