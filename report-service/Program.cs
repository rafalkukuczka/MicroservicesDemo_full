using Microsoft.EntityFrameworkCore;
using ReportService.Data;
using ReportService.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ReportDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ReportDb")));

string rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
//builder.Services.AddHostedService(sp => new ReportListener(rabbitHost));
builder.Services.AddHostedService<ReportListener>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReportDbContext>();
    db.Database.EnsureCreated();
}

app.MapControllers();
app.Run();
