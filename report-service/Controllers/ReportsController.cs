using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportService.Data;

namespace ReportService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportDbContext _db;
    public ReportsController(ReportDbContext db) => _db = db;

    [HttpGet("sales")]
    public async Task<IActionResult> GetSales() =>
        Ok(await _db.ProductSales.ToListAsync());
}
