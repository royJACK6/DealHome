using DealHome.BLL.Interfaces;
using DealHome.DAL.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DealHome.PL.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PictureController : ControllerBase
    {
        private readonly IPictureService _pictureService;

        public PictureController(IPictureService pictureService)
        {
            _pictureService = pictureService;
        }

        [HttpPost("Upload/{productId}")]
        public async Task<ActionResult<Picture>> UploadProductPicture(int productId, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Nessun file selezionato");

                if (!file.ContentType.StartsWith("image/"))
                    return BadRequest("Il file deve essere un'immagine");

                if (file.Length > 10 * 1024 * 1024)
                    return BadRequest("Il file è troppo grande (max 10MB)");

                var picture = await _pictureService.UploadProductPictureAsync(productId, file);
                return Ok(picture);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore durante il caricamento: {ex.Message}");
            }
        }

        [HttpGet("GetAll/{productId}")]
        public async Task<ActionResult<List<Picture>>> GetProductPictures(int productId)
        {
            try
            {
                var pictures = await _pictureService.GetProductPicturesAsync(productId);
                return Ok(pictures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore: {ex.Message}");
            }
        }

        [HttpGet("Download/{pictureId}")]
        public async Task<ActionResult> GetPicture(int pictureId)
        {
            try
            {
                var picture = await _pictureService.GetPictureAsync(pictureId);
                if (picture == null)
                    return NotFound("Immagine non trovata");

                var stream = await _pictureService.GetPictureStreamAsync(pictureId);
                return File(stream, picture.ContentType, picture.UploadName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore: {ex.Message}");
            }
        }

        [HttpGet("GetMetaData/{pictureId}/info")]
        public async Task<ActionResult<Picture>> GetPictureInfo(int pictureId)
        {
            try
            {
                var picture = await _pictureService.GetPictureAsync(pictureId);
                if (picture == null)
                    return NotFound("Immagine non trovata");

                return Ok(picture);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore: {ex.Message}");
            }
        }

        [HttpDelete("Delete/{pictureId}")]
        public async Task<ActionResult> DeletePicture(int pictureId)
        {
            try
            {
                var result = await _pictureService.DeletePictureAsync(pictureId);
                if (!result)
                    return NotFound("Immagine non trovata");

                return Ok("Immagine eliminata con successo");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Errore durante l'eliminazione: {ex.Message}");
            }
        }
    }
}