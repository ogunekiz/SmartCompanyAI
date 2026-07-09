using Microsoft.EntityFrameworkCore;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.DAL.DataContext;
using System.ComponentModel;

namespace SmartCompanyAI.BLL.Concrete
{
	public class FinancialToolService : IFinancialToolService
	{
		private readonly CompanyDbContext _context;

		public FinancialToolService(CompanyDbContext context)
		{
			_context = context;
		}

		[Description("Belirtilen yılın şirkete ait toplam cirosunu, giderini ve net kârını döndürür.")]
		public async Task<string> GetAnnualFinancialSummary([Description("Sorgulanan yıl (Örn: 2023, 2024, 2025)")] int year)
		{
			var reports = await _context.FinancialReports.Where(r => r.Year == year).ToListAsync();
			if (!reports.Any()) return $"{year} yılına ait finansal veri bulunamadı.";

			var totalRevenue = reports.Sum(r => r.TotalRevenue);
			var totalExpense = reports.Sum(r => r.TotalExpense);
			var netProfit = totalRevenue - totalExpense;

			return $"{year} Yılı Finans Raporu:\n" +
						 $"- Toplam Ciro: {totalRevenue:N2} TL\n" +
						 $"- Toplam Gider: {totalExpense:N2} TL\n" +
						 $"- Net Kâr: {netProfit:N2} TL";
		}

		[Description("Belirtilen yıl ve ay için şirketin finansal performansını ve en başarılı departmanını döndürür.")]
		public async Task<string> GetMonthlyFinancialReport([Description("Yıl bilgisi (Örn: 2024)")] int year, [Description("Ay bilgisi (1-12 arası sayı)")] int month)
		{
			var report = await _context.FinancialReports.FirstOrDefaultAsync(r => r.Year == year && r.Month == month);
			if (report == null) return $"{year} yılı {month}. aya ait veri bulunamadı.";

			return $"{year} Yılı {month}. Ay Özeti:\n" +
						 $"- Ciro: {report.TotalRevenue:N2} TL\n" +
						 $"- Net Kâr: {report.NetProfit:N2} TL\n" +
						 $"- En Başarılı Departman: {report.TopPerformingDepartment}";
		}

		[Description("Belirtilen iki yıl arasındaki kârlılık oranını kıyaslar ve büyüme trendini gösterir.")]
		public async Task<string> CompareYearlyProfit([Description("İlk kıyaslanacak yıl (Örn: 2022)")] int firstYear, [Description("İkinci kıyaslanacak yıl (Örn: 2025)")] int secondYear)
		{
			var firstYearProfit = (await _context.FinancialReports.Where(r => r.Year == firstYear).ToListAsync()).Sum(r => r.TotalRevenue - r.TotalExpense);
			var secondYearProfit = (await _context.FinancialReports.Where(r => r.Year == secondYear).ToListAsync()).Sum(r => r.TotalRevenue - r.TotalExpense);

			if (firstYearProfit == 0) return "Kıyaslama için yeterli veri oluşmadı.";

			decimal growthRate = ((secondYearProfit - firstYearProfit) / firstYearProfit) * 100;
			string direction = growthRate >= 0 ? "artış" : "azalış";

			return $"{firstYear} yılı net kârı: {firstYearProfit:N2} TL. " +
						 $"{secondYear} yılı net kârı: {secondYearProfit:N2} TL. " +
						 $"İki yıl arasında kârlılıkta %{Math.Abs(growthRate):F2} oranında bir {direction} gerçekleşmiştir.";
		}
	}
}