using SharedLib.Contracts;

namespace PdfProcessingWorker.Infrastructure
{
    public interface IRabbitPublisher
    {
        Task PublishPdfUploadedAsync(PdfUploadedMessage message);
    }
}
