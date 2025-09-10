using Food_Nutrition_Detector.Models;
using Food_Nutrition_Detector.Services;
using Microsoft.AspNetCore.Mvc;

namespace Food_Nutrition_Detector.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NutritionController : ControllerBase
    {
		private readonly OpenAiNutritionService _nutritionService;

        public NutritionController(ILogger<NutritionController> logger, OpenAiNutritionService service)
        {
            _nutritionService = service;
		}

		[HttpPost("analyze")]
		public async Task<IActionResult> Analyze([FromForm] ImageRequest request)
		{
			var file = request.file;
			if (file == null || file.Length == 0)
				return BadRequest("No file uploaded");

			byte[] imageBytes;
			using (var memoryStream = new MemoryStream())
			{
				await file.CopyToAsync(memoryStream);
				imageBytes = memoryStream.ToArray();
			}
			string contentType = file.ContentType;
			var result = await _nutritionService.AnalyzeFoodImageAsync(imageBytes, contentType);

			if (result == null)
				return StatusCode(500, "Failed to analyze image");

			return Ok(result);
		}
	}
}
