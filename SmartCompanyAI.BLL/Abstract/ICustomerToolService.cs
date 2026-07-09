namespace SmartCompanyAI.BLL.Abstract
{
	public interface ICustomerToolService
	{
	Task<string> GetCustomerOrderSummaryToday(string customerName);
	}
}
