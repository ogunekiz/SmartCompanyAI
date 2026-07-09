namespace SmartCompanyAI.BLL.Abstract
{
	public interface IProductToolService
	{
		Task<string> GetProductStockAndPrice(string productName);
	}
}
