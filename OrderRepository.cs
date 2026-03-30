using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public interface IOrderRepository
{
    Task CheckoutAsync(int cartId);
}

public class OrderRepository : IOrderRepository
{
    private readonly OnlineShopContext _context;
    public OrderRepository(OnlineShopContext context) => _context = context;

    public async Task CheckoutAsync(int cartId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cart == null || !cart.Items.Any())
                throw new Exception("Cart is empty");

            var order = new Order
            {
                UserId = cart.UserId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = cart.Items.Sum(i => i.Quantity * i.Product.Price),
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.Price
                }).ToList()
            };

            await _context.Orders.AddAsync(order);
            
            _context.CartItems.RemoveRange(cart.Items);
            _context.ShoppingCarts.Remove(cart); 

            await _context.SaveChangesAsync();
            await transaction.CommitAsync(); 
        }
        catch
        {
            await transaction.RollbackAsync(); 
            throw;
        }
    }
}