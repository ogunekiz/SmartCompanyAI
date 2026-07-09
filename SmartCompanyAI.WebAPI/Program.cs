using Microsoft.EntityFrameworkCore;
using SmartCompanyAI.BLL.Abstract;
using SmartCompanyAI.BLL.Concrete;
using SmartCompanyAI.DAL;
using SmartCompanyAI.DAL.DataContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CompanyDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICustomerToolService, CustomerToolService>();
builder.Services.AddScoped<IProductToolService, ProductToolService>();
builder.Services.AddScoped<IFinancialToolService, FinancialToolService>();

builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAngular",
			policy => policy.WithOrigins("http://localhost:4200")
											.AllowAnyMethod()
											.AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;
	try
	{
		var context = services.GetRequiredService<CompanyDbContext>();

		var created = context.Database.EnsureCreated();

		if (created)
		{
			Console.WriteLine("Veritabaný baþarýyla oluþturuldu.");
		}

		DbInitializer.Initialize(context);
		Console.WriteLine("Veriler baþarýyla seed edildi.");
	}
	catch (Exception ex)
	{
		var logger = services.GetRequiredService<ILogger<Program>>();
		logger.LogError(ex, "Veritabaný oluþturulurken veya seed edilirken bir hata oluþtu.");
	}
}

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
