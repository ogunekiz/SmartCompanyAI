namespace SmartCompanyAI.BLL.Abstract
{
	public interface IFinancialToolService
	{
		Task<string> GetAnnualFinancialSummary(int year);
		Task<string> GetMonthlyFinancialReport(int year, int month);
		Task<string> CompareYearlyProfit(int firstYear, int secondYear);
	}
}
