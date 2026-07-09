using Microsoft.EntityFrameworkCore;
using SmartCompanyAI.Entity.Entities;

namespace SmartCompanyAI.DAL.DataContext
{
	public class CompanyDbContext : DbContext
	{
		public CompanyDbContext(DbContextOptions<CompanyDbContext> options) : base(options) { }

		public DbSet<Customer> Customers { get; set; }
		public DbSet<Order> Orders { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<FinancialReport> FinancialReports { get; set; }
		public DbSet<HistoricalSale> HistoricalSales { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
