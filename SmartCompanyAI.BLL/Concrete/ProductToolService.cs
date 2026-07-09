using Microsoft.EntityFrameworkCore;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.DAL.DataContext;
using System.ComponentModel;

namespace SmartCompanyAI.BLL.Concrete
{
	public class ProductToolService : IProductToolService
	{
		private readonly CompanyDbContext _context;

		public ProductToolService(CompanyDbContext context)
		{
			_context = context;
		}

		[Description("İsmi verilen bir ürünün depodaki güncel stok durumunu ve fiyatını döndürür.")]
		public async Task<string> GetProductStockAndPrice([Description("Stoku sorgulanan ürünün adı")] string productName)
		{
			var product = await _context.Products.FirstOrDefaultAsync(p => p.Name.ToLower().Contains(productName.ToLower()));

			if (product == null) return "Ürün sistemde bulunamadı.";

			return $"{product.Name} ürünü için güncel stok: {product.StockQuantity} adet, Birim Fiyatı: {product.Price} TL.";
		}
	}
}