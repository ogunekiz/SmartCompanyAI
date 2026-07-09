using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using OpenAI.Chat;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.Entity.Request;

namespace SmartCompanyAI.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CustomerController : BaseApiController
	{
		private readonly ICustomerToolService _customerService;

		public CustomerController(IConfiguration configuration, ICustomerToolService customerService) : base(configuration)
		{
			_customerService = customerService;
		}

		[HttpPost("chat")]
		public async Task<IActionResult> Chat([FromBody] ChatRequestDto request)
		{

			try
			{
				IChatClient chatClient = GetChatClient();
				AIAgent agent = chatClient.AsAIAgent(
							instructions: """
              Sen sadece müşteri ilişkileri ve sipariş durumlarıyla ilgilenen uzman bir müşteri asistanısın. Kullanıcıların sorularına yanıt verirsin.
              Sana verilen araçları (tools) kullanarak sistemdeki canlı verileri sorgula.
              Sorulan soru şirket birimleriyle ilgili değilse genel cevap ver ama her zaman kibar ve kısa ol. Gereksiz cümleler kurma; Sizin için bu bilgileri sağladım! gibi. Sadece Türkçe yanıt ver.
              """,
						name: "CustomerAgent",
						tools: [
						AIFunctionFactory.Create(_customerService.GetCustomerOrderSummaryToday)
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
