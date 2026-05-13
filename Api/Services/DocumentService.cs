using SharedLib.Contracts;
using Api.Infrastructure;
using Api.Services.Interfaces;
using DbLib;
using SharedLib.Models;
using static Api.Services.DocumentService;
using SharedLib;

namespace Api.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IRabbitPublisher _publisher;
        private readonly IDapperServise _db;
        private readonly string _contentRoot;

        public DocumentService(IRabbitPublisher publisher, IDapperServise db, IHostEnvironment env)
        {
            _publisher = publisher;
            _db = db;
            _contentRoot = env.ContentRootPath;
        }
        public async Task<Guid> UploadAsync(IFormFile file)
        {
            var id = Guid.NewGuid();

            var sharedConfig = Path.GetFullPath(Path.Combine(
                                      _contentRoot,
                                      "..",
                                      "SharedLib",
                                      "Files"));

            var path = Path.Combine(sharedConfig, $"{id}.pdf");

            using (var stream = File.Create(path))
            {
                await file.CopyToAsync(stream);
            }

            var doc = new Document
            {
                Id = id,
                FileName = file.FileName,
                Status = DocumentStatus.Pending.ToString(),
                CreatedAt = DateTime.UtcNow
            };

            //await _repo.InsertAsync(doc);
            var sql = @"
                        INSERT INTO documents
                        (id, file_name, status, created_at)
                        VALUES
                        (@Id, @FileName, @Status, @CreatedAt)";

            //await DbLib.GetDb.ExecuteNonQueryParamAsync(sql);
            await _db.ExecuteAsync(sql, doc);
            //await _db.ExecuteAsync(sql, doc);

            await _publisher.PublishPdfUploadedAsync(new PdfUploadedMessage
            {
                DocumentId = id,
                FilePath = path
            });

            return id;
        }


        public async Task<string?> GetTextByIdAsync(Guid id)
        {
           var list =   (await _db.QueryAsync<Document>("SELECT extracted_text, status FROM documents WHERE id=@id", new { id })).ToList();
            if (list.Count == 0) return "документа с таким ИД нет";
            if (list[0].Status == "Pending") return "Документ только выложен, ещё не обрабатывается, ждите";
            if (list[0].Status == "Processing") return "Документ обрабатывается";
            if (list[0].Status == "Failed") return "При обработке документа возникла ошибка";
            return list[0].ExtractedText;
        }



        public async Task<List<Document>> GetAllPdfs()
        {
            return (await _db.QueryAsync<Document>("SELECT * FROM documents")).ToList();
        }
    }


}
