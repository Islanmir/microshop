using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MassTransit;
using Sales.Data;
using Sales.Models;
using Shared.Messages;
using Microsoft.AspNetCore.Authorization;


namespace Sales.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly SalesDb _db;
    private readonly IPublishEndpoint _publisher;

    public OrdersController(SalesDb db, IPublishEndpoint publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll()
        => Ok(await _db.Orders.Include(o => o.Items).AsNoTracking().ToListAsync());

    // GET: api/orders/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(Guid id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();
        return Ok(order);
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<Order>> Create(Order order)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Publica mensagem no RabbitMQ
        var message = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CreatedAt = order.CreatedAt,
            Items = order.Items.Select(i => new OrderItemMessage
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity
            }).ToList()
        };

        await _publisher.Publish(message);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    // PUT: api/orders/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Order updated)
    {
        if (id != updated.Id) return BadRequest();

        var existing = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (existing == null) return NotFound();

        existing.Status = updated.Status;
        existing.Items = updated.Items;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/orders/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}


