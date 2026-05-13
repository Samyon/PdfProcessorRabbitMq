using SharedLib.Models;

namespace Api.Services.Interfaces
{
    public interface IDocumentService
    {
        Task<Guid> UploadAsync(IFormFile file);
        Task<string?> GetTextByIdAsync(Guid id);

        Task<List<Document>> GetAllPdfs();
    }
}
