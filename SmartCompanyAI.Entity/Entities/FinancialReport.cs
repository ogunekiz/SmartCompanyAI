namespace SmartCompanyAI.Entity.Entities
{
	public class FinancialReport
	{
		public int Id { get; set; }
		public int Year { get; set; }
		public int Month { get; set; }
		public decimal TotalRevenue { get; set; }
		public decimal TotalExpense { get; set; }
		public decimal NetProfit => TotalRevenue - TotalExpense;
		public string TopPerformingDepartment { get; set; } = "Sales";
	}
}
