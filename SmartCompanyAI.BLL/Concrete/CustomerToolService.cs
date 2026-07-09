using Microsoft.EntityFrameworkCore;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.DAL.DataContext;
using System.ComponentModel;

namespace SmartCompanyAI.BLL.Concrete
{
	public class CustomerToolService : ICustomerToolService
	{
		private readonly CompanyDbContext _context;

		public CustomerToolService(CompanyDbContext context)
		{
			_context = context;
		}

		[Description("Bir müşterinin ismine göre bugünkü toplam sipariş miktarını ve adedini döndürür.")]
		public async Task<string> GetCustomerOrderSummaryToday([Description("Müşterinin tam adı")] string customerName)
		{
			var customer = await _context.Customers
							.FirstOrDefaultAsync(c => c.Name.ToLower().Contains(customerName.ToLower()));

			if (customer == null) return "Müşteri bulunamadı.";

			var today = DateTime.UtcNow.Date;
			var orders = await _context.Orders
							.Where(o => o.CustomerId == customer.Id && o.OrderDate >= today)
							.ToListAsync();

			return $"{customerName} isimli müşterinin bugün {orders.Count} adet siparişi var. Toplam Tutar: {orders.Sum(o => o.TotalAmount)} TL.";
		}
	}
}