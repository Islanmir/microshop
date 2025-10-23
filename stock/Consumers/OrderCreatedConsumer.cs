using MassTransit;
using Stock.Data;
using Stock.Models;
using Shared.Messages;

namespace Stock.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly StockDb _db;

    public OrderCreatedConsumer(StockDb db)
    {
        _db = db;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var message = context.Message;

        foreach (var item in message.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.Quantidade -= item.Quantity;
            }
        }

        await _db.SaveChangesAsync();
        Console.WriteLine($"✅ Estoque atualizado para pedido {message.OrderId}");
    }
}

