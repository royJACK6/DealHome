using DealHome.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DealHome.PL.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AzureBlobController : ControllerBase
    {
        private readonly IAzureBlobService _azureBlobService;

        public AzureBlobController(IAzureBlobService azureBlobService)
        {
            _azureBlobService = azureBlobService;
        }

        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> UploadAsync(IFormFile file)
        {
            try
            {
                await _azureBlobService.UploadAsync(file.FileName, file.OpenReadStream());
                return Ok(new { message = "File caricato con successo", fileName = file.FileName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore durante il caricamento: {ex.Message}");
            }
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<string>>> GetAllBlobsAsync()
        {
            try
            {
                var blobs = await _azureBlobService.GetAllBlobsAsync();

                if (blobs == null || blobs.Count == 0)
                    return Ok(new List<string>());

                return Ok(blobs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore: {ex.Message}");
            }
        }

        [HttpGet("Download")]
        public async Task<ActionResult> GetBlobAsync(string blobName)
        {
            try
            {
                var blobStream = await _azureBlobService.GetBlobAsync(blobName);

                if (blobStream == null)
                    return NotFound();

                return File(blobStream, "application/octet-stream", blobName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<ActionResult> DeleteBlobAsync(string blobName)
        {
            try
            {
                var result = await _azureBlobService.DeleteBlobAsync(blobName);

                if (result)
                {
                    return Ok($"Blob {blobName} eliminato con successo");
                }
                else
                {
                    return NotFound($"Blob {blobName} non trovato");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore durante l'eliminazione: {ex.Message}");
            }
        }

        [HttpPut("Update")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> UpdateBlobAsync(string blobName, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("File non valido");

                using var stream = file.OpenReadStream();
                var result = await _azureBlobService.UpdateBlobAsync(blobName, stream);

                if (result)
                {
                    return Ok($"Blob {blobName} aggiornato con successo");
                }
                else
                {
                    return StatusCode(500, "Errore durante l'aggiornamento");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore interno: {ex.Message}");
            }
        }
    }
}