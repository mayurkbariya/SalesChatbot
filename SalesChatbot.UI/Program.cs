using Microsoft.EntityFrameworkCore;
using SalesChatbot.Application.Interfaces;
using SalesChatbot.Application.Services;
using SalesChatbot.Domain.Interfaces;
using SalesChatbot.Infrastructure.Services;
using SalesChatbot.Persistence.Data;
using SalesChatbot.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container (ASP.NET Core MVC)
builder.Services.AddControllersWithViews();
builder.Services.AddControllers(); // Support API controllers like /api/chatbot/ask

// Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register HTTP Client for Groq API integration
builder.Services.AddHttpClient();

// Application Services Dependency Injection
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IChatbotService, ChatbotService>();
builder.Services.AddScoped<ISalesDataService, SalesDataService>();
builder.Services.AddScoped<IQuestionValidationService, QuestionValidationService>();
builder.Services.AddScoped<IGroqService, GroqService>();
builder.Services.AddScoped<IAiService, AiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Route MVC Views
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Route API Controllers
app.MapControllers();

// Automatically seed and initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await DbInitializer.SeedAsync(context);
        Console.WriteLine("Database initialized and seeded successfully.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
