using System.Threading.Tasks;

public interface IUserRepository
{
    Task AddAsync(User user);
}

public class UserRepository : IUserRepository
{
    private readonly OnlineShopContext _context;
    public UserRepository(OnlineShopContext context) => _context = context;

    public async Task AddAsync(User user) => await _context.Users.AddAsync(user);
}