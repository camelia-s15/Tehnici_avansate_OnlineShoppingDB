using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public interface IShoppingCartRepository
{
    Task AddAsync(ShoppingCart cart);
    Task<ShoppingCart> GetCartWithItemsAsync(int cartId);
}

public class ShoppingCartRepository : IShoppingCartRepository
{
    private readonly OnlineShopContext _context;
    public ShoppingCartRepository(OnlineShopContext context) => _context = context;

    public async Task AddAsync(ShoppingCart cart) => await _context.ShoppingCarts.AddAsync(cart);

    public async Task<ShoppingCart> GetCartWithItemsAsync(int cartId)
    {
        return await _context.ShoppingCarts
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId);
    }
}