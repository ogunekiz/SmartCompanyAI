namespace SmartCompanyAI.Entity.Entities
{
	public class HistoricalSale
	{
		public int Id { get; set; }
		public DateTime SaleDate { get; set; }
		public decimal Amount { get; set; }
		public string Region { get; set; } = "Marmara";
	}
}
