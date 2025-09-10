namespace Food_Nutrition_Detector.Models
{
	public class NutritionInfo
	{
		public string FoodName { get; set; } = string.Empty;
		public double Calories { get; set; }
		public double Carbs { get; set; }
		public double Protein { get; set; }
		public double Fat { get; set; }
		public string Notes { get; set; } = string.Empty;
	}

	public class ImageRequest
	{
		public IFormFile? file { get; set; }
	}
}

