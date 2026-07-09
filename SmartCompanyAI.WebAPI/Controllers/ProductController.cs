using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.Entity.Request;

namespace SmartCompanyAI.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductController : BaseApiController
	{
		private readonly IProductToolService _productService;

		public ProductController(IConfiguration configuration, IProductToolService productService) : base(configuration)
		{
			_productService = productService;
		}

		[HttpPost("chat")]
		public async Task<IActionResult> Chat([FromBody] ChatRequestDto request)
		{
			try
			{
				IChatClient chatClient = GetChatClient();
				AIAgent agent = chatClient.AsAIAgent(
							instructions: """
              Sen şirketin stok, ürün fiyatlandırma ve envanter yönetiminden sorumlu depo/ürün asistanısın. Kullanıcıların sorularına yanıt verirsin.
              Sana verilen araçları (tools) kullanarak sistemdeki canlı verileri sorgula.
              Sorulan soru şirket birimleriyle ilgili değilse genel cevap ver ama her zaman kibar ve kısa ol. Gereksiz cümleler kurma; Sizin için bu bilgileri sağladım! gibi. Sadece Türkçe yanıt ver.
              """,
						name: "ProductAgent",
						tools: [
						AIFunctionFactory.Create(_productService.GetProductStockAndPrice)
						]);

				var result = await agent.RunAsync(request.Message);
				return Ok(new { Response = result.Text });
			}
			catch (Exception ex)
			{
				var innerMessage = ex.InnerException != null ? $" -> {ex.InnerException.Message}" : "";
				return StatusCode(500, new { Error = $"{ex.Message}{innerMessage}" });
			}

		}
	}
}
