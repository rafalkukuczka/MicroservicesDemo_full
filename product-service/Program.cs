using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ProductsDb")));

string rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
builder.Services.AddHostedService(sp => new RabbitMqListener(rabbitHost));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    db.Database.EnsureCreated();
    if (!db.Products.Any())
    {
        db.Products.Add(new ProductService.Models.Product { Name = "Sample Product", Price = 9.99M });
        db.SaveChanges();
    }
}

app.MapControllers();
app.Run();
