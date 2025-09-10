using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using Food_Nutrition_Detector.Models;
using System.Text.Json;

namespace Food_Nutrition_Detector.Services
{
	public class OpenAiNutritionService
	{
		private readonly AzureOpenAIClient _client;
		private readonly string _deployment;

		public OpenAiNutritionService(IConfiguration config)
		{
			var endpoint = new Uri(config["AzureOpenAI:Endpoint"]!);
			var key = new AzureKeyCredential(config["AzureOpenAI:ApiKey"]!);
			_client = new AzureOpenAIClient(endpoint, key);
			_deployment = config["AzureOpenAI:Deployment"]!;
		}

		public async Task<NutritionInfo?> AnalyzeFoodImageAsync(byte[] imageBytes, string contentType)
		{
			var chatClient = _client.GetChatClient(_deployment);

			var chat = new List<ChatMessage>
			{
				new UserChatMessage(
					ChatMessageContentPart.CreateTextPart(
						"You are a nutritionist AI. Identify the food in this image and estimate nutritional values (FoodName, Calories, Carbs, Protein, Fat). Respond in JSON format."),
					ChatMessageContentPart.CreateImagePart(new BinaryData(imageBytes), contentType, null)
				)
			};

			var response = await chatClient.CompleteChatAsync(chat);

			var raw = response.Value.Content[0].Text;
			try
			{
				return JsonSerializer.Deserialize<NutritionInfo>(raw!);
			}
			catch
			{
				return new NutritionInfo { Notes = "Could not parse AI response: " + raw };
			}
		}
	}
}
