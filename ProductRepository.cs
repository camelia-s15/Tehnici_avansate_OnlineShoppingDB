using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task<List<Product>> SearchAsync(string name);
}

public class ProductRepository : IProductRepository
{
    private readonly OnlineShopContext _context;
    public ProductRepository(OnlineShopContext context) => _context = context;

    public async Task AddAsync(Product product) => await _context.Products.AddAsync(product);
    
    public async Task<List<Product>> SearchAsync(string name)
    {
        return await _context.Products
            .Where(p => p.Name.Contains(name))
            .ToListAsync();
    }
}