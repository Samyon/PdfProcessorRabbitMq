using Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static Api.Services.DocumentService;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/documents")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _service;

        public DocumentsController(IDocumentService service)
        {
            _service = service;
        }

        /// <summary>
        /// Загрузка PDF
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var id = await _service.UploadAsync(file);
            return Ok(new { id });
        }

        /// <summary>
        /// Получение текстового содержимого PDF
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTextById(Guid id)
        {
            var doc = await _service.GetTextByIdAsync(id);
            return Ok(doc);
        }

        /// <summary>
        /// Получение списка PDF (Нужное поле фильтруем на фронте)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllPdfs()
        {
            var doc = await _service.GetAllPdfs();
            return Ok(doc);
        }
    }
}
