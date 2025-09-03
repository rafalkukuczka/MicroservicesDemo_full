using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using OrderService.Messaging;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly RabbitMqPublisher _publisher;

    public OrdersController(OrdersDbContext db, IHttpClientFactory httpClientFactory, RabbitMqPublisher publisher)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _publisher = publisher;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _db.Orders.Include(o => o.Items).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Order order)
    {
        if (order.Items == null || order.Items.Count == 0)
            return BadRequest("Zamówienie musi mieć co najmniej 1 pozycję");

        var firstItem = order.Items.First();

        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync($"http://productservice:8080/api/products/{firstItem.ProductId}");
        if (!response.IsSuccessStatusCode)
            return BadRequest("Produkt nie istnieje (sprawdź ProductId)");

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        _publisher.Publish("order-created", new { order.Id, order.Customer, order.CreatedAt });

        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }
}
