using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace SmartCompanyAI.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BaseApiController : ControllerBase
	{
		protected readonly IConfiguration _configuration;

		public BaseApiController(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		[NonAction]
		public IChatClient GetChatClient()
		{
			bool useLocal = _configuration.GetValue<bool>("AIConfig:UseLocalLLM");

			if (useLocal)
			{
				var localEndpoint = new Uri(_configuration["AIConfig:LocalLLM:Endpoint"]!);
				var localModel = _configuration["AIConfig:LocalLLM:Model"]!;

				var options = new OpenAIClientOptions { Endpoint = localEndpoint };

				return new ChatClient(localModel, new ApiKeyCredential("ollama"), options).AsIChatClient();
			}
			else
			{
				var token = _configuration["AIConfig:GitHubModels:Token"]!;
				var model = _configuration["AIConfig:GitHubModels:Model"]!;
				var endpoint = new Uri(_configuration["AIConfig:GitHubModels:Endpoint"] ?? "https://models.github.ai/inference/v1");

				return new ChatClient(model, new ApiKeyCredential(token), new OpenAIClientOptions { Endpoint = endpoint }).AsIChatClient();
			}
		}

	}
}
