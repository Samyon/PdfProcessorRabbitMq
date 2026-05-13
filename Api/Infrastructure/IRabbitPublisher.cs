using SharedLib.Contracts;

namespace Api.Infrastructure
{
    public interface IRabbitPublisher
    {
        Task PublishPdfUploadedAsync(PdfUploadedMessage message);
    }
}
