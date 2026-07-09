using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.Entity.Request;

namespace SmartCompanyAI.WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class FinancialController : BaseApiController
	{
		private readonly IFinancialToolService _financialService;

		public FinancialController(IConfiguration configuration, IFinancialToolService financialService) : base(configuration)
		{
			_financialService = financialService;
		}

		[HttpPost("chat")]
		public async Task<IActionResult> Chat([FromBody] ChatRequestDto request)
		{
			try
			{
				IChatClient chatClient = GetChatClient();
				AIAgent agent = chatClient.AsAIAgent(
							instructions: """
              Sen şirketin üst düzey finansal raporlamalarını, ciro, gider ve kârlılık analizlerini yapan CFO asistanısın. Kullanıcıların sorularına yanıt verirsin.
              Sana verilen araçları (tools) kullanarak sistemdeki canlı verileri sorgula.
              Sorulan soru şirket birimleriyle ilgili değilse genel cevap ver ama her zaman kibar ve kısa ol. Gereksiz cümleler kurma; Sizin için bu bilgileri sağladım! gibi. Sadece Türkçe yanıt ver.
              """,
						name: "FinancialAgent",
						tools: [
								AIFunctionFactory.Create(_financialService.GetAnnualFinancialSummary),
								AIFunctionFactory.Create(_financialService.CompareYearlyProfit),
								AIFunctionFactory.Create(_financialService.GetMonthlyFinancialReport)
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
