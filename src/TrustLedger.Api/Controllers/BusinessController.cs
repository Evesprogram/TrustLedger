using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrustLedger.Api.Dtos;
using TrustLedger.Core.Entities;
using TrustLedger.Infrastructure.Data;

namespace TrustLedger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessesController : ControllerBase
{
    private readonly TrustLedgerDbContext _db;

    public BusinessesController(TrustLedgerDbContext db) => _db = db;

    [HttpPost]
    public async Task<ActionResult<BusinessResponse>> Create(CreateBusinessRequest request)
    {
        var business = new Business
        {
            Name = request.Name.Trim(),
            Type = request.Type,
            Area = request.Area.Trim(),
            OwnerName = request.OwnerName.Trim()
        };

        _db.Businesses.Add(business);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = business.Id }, ToResponse(business));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BusinessResponse>> GetById(Guid id)
    {
        var business = await _db.Businesses.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        return business is null ? NotFound() : ToResponse(business);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BusinessResponse>>> GetAll([FromQuery] string? area)
    {
        var query = _db.Businesses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(area))
            query = query.Where(b => b.Area == area);

        var businesses = await query.OrderBy(b => b.Name).ToListAsync();
        return Ok(businesses.Select(ToResponse));
    }

    private static BusinessResponse ToResponse(Business b) =>
        new(b.Id, b.Name, b.Type.ToString(), b.Area, b.OwnerName, b.CreatedAt);
}