using SmartCompanyAI.DAL.DataContext;
using SmartCompanyAI.Entity.Entities;

namespace SmartCompanyAI.DAL
{
	public static class DbInitializer
	{
		public static void Initialize(CompanyDbContext context)
		{
			// Veritabanı yoksa oluşturur. Varsa hiçbir şey yapmaz.
			context.Database.EnsureCreated();

			// Eğer tabloda zaten müşteri varsa, sistem önceden beslenmiştir. İşlemi durdur.
			if (context.Customers.Any())
			{
				return; // Tekrar veri eklemesini engeller.
			}

			var firstNames = new[] { "Ahmet", "Mehmet", "Ali", "Veli", "Ayşe", "Fatma", "Mustafa", "Can", "Ece", "Murat" };
			var lastNames = new[] { "Yılmaz", "Demir", "Kaya", "Şahin", "Çelik", "Yıldız", "Öztürk", "Arslan", "Aydın" };
			var segments = new[] { "Standard", "Premium", "VIP" };

			var productsList = new List<Product>
						{
								new Product { Name = "Laptop X1", StockQuantity = 25, Price = 45000 },
								new Product { Name = "Oyuncu Faresi", StockQuantity = 150, Price = 1500 },
								new Product { Name = "27 Inç Monitör", StockQuantity = 40, Price = 8500 },
								new Product { Name = "Mekanik Klavye", StockQuantity = 85, Price = 3200 },
								new Product { Name = "Kablosuz Kulaklık", StockQuantity = 200, Price = 2100 },
								new Product { Name = "Ofis Koltuğu", StockQuantity = 12, Price = 6500 }
						};
			context.Products.AddRange(productsList);
			context.SaveChanges();

			var random = new Random();
			var customers = new List<Customer>();

			for (int i = 1; i <= 100; i++)
			{
				var name = $"{firstNames[random.Next(firstNames.Length)]} {lastNames[random.Next(lastNames.Length)]} {i}";
				customers.Add(new Customer
				{
					Name = name,
					Segment = segments[random.Next(segments.Length)]
				});
			}
			context.Customers.AddRange(customers);
			context.SaveChanges();

			var orderStatuses = new[] { "Shipped", "Pending", "Cancelled" };
			var orders = new List<Order>();

			for (int i = 0; i < 300; i++)
			{
				var randomCustomer = customers[random.Next(customers.Count)];
				var randomDate = DateTime.UtcNow.AddDays(-random.Next(0, 30)).AddHours(-random.Next(0, 24));

				orders.Add(new Order
				{
					CustomerId = randomCustomer.Id,
					OrderDate = randomDate,
					TotalAmount = random.Next(1000, 75000),
					Status = orderStatuses[random.Next(orderStatuses.Length)]
				});
			}
			context.Orders.AddRange(orders);
			context.SaveChanges();

			if (!context.FinancialReports.Any())
			{
				var rand = new Random();
				var regions = new[] { "Marmara", "Ege", "İç Anadolu", "Akdeniz", "Karadeniz" };
				var departments = new[] { "Teknoloji", "E-Ticaret", "Lojistik", "Kurumsal Satış" };

				var financialReports = new List<FinancialReport>();
				var historicalSales = new List<HistoricalSale>();

				int currentYear = 2026;
				int currentMonth = 7;

				for (int year = 2020; year <= currentYear; year++)
				{
					int endMonth = (year == currentYear) ? currentMonth : 12;

					for (int month = 1; month <= endMonth; month++)
					{
						decimal baseMultiplier = 1 + ((year - 2020) * 0.25m);
						decimal revenue = rand.Next(500000, 1500000) * baseMultiplier;
						decimal expense = revenue * (decimal)rand.NextDouble() * 0.3m + (revenue * 0.5m);

						financialReports.Add(new FinancialReport
						{
							Year = year,
							Month = month,
							TotalRevenue = Math.Round(revenue, 2),
							TotalExpense = Math.Round(expense, 2),
							TopPerformingDepartment = departments[rand.Next(departments.Length)]
						});

						for (int k = 0; k < 5; k++)
						{
							historicalSales.Add(new HistoricalSale
							{
								SaleDate = new DateTime(year, month, rand.Next(1, 28)),
								Amount = Math.Round((decimal)rand.Next(50000, 200000) * baseMultiplier, 2),
								Region = regions[rand.Next(regions.Length)]
							});
						}
					}
				}

				context.FinancialReports.AddRange(financialReports);
				context.HistoricalSales.AddRange(historicalSales);
				context.SaveChanges();
			}

		}
	}
}