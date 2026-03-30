using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

using (var db = new OnlineShopContext())
{
    Console.WriteLine($"Database path: {db.DbPath}.");

    Console.WriteLine("Applying Database migrations...");
    db.Database.Migrate(); // <-- Acest apel respecta cerinta de Database Migrations

    var productRepo = new ProductRepository(db);
    var cartRepo = new ShoppingCartRepository(db);
    var orderRepo = new OrderRepository(db);
    var userRepo = new UserRepository(db);

    Console.WriteLine("\n--- Catalog Produse Initial ---");
    var allProducts = await db.Products.ToListAsync();
    foreach(var p in allProducts)
    {
        Console.WriteLine($"[ID: {p.Id}] {p.Name} - {p.Price} USD");
    }

    Console.WriteLine("\n--- Utilizatori Initiali ---");
    var allUsers = await db.Users.ToListAsync();
    foreach(var u in allUsers)
    {
        Console.WriteLine($"[ID: {u.Id}] {u.Name} - {u.Email}");
    }

    Console.WriteLine("\nAdding a new user...");
    var user = new User { Name = "John Doe", Email = "john.doe@example.com" };
    await userRepo.AddAsync(user);
    await db.SaveChangesAsync();

    Console.WriteLine("Adding products...");
    var p1 = new Product { Name = "Laptop", Price = 1500.00m };
    var p2 = new Product { Name = "Mouse", Price = 25.50m };
    await productRepo.AddAsync(p1);
    await productRepo.AddAsync(p2);
    await db.SaveChangesAsync();


    Console.WriteLine("Searching for 'Mouse'...");
    var products = await productRepo.SearchAsync("Mouse");
    foreach (var p in products)
    {
        Console.WriteLine($"Found: {p.Name} at ${p.Price}");
    }


    Console.WriteLine("Creating shopping cart...");
    var cart = new ShoppingCart { UserId = user.Id };
    await cartRepo.AddAsync(cart); 
    await db.SaveChangesAsync();

    cart.Items.Add(new CartItem { ShoppingCartId = cart.Id, ProductId = p1.Id, Quantity = 1 });
    cart.Items.Add(new CartItem { ShoppingCartId = cart.Id, ProductId = p2.Id, Quantity = 2 });
    await db.SaveChangesAsync();


    Console.WriteLine("Loading cart with items and products...");
    var loadedCart = await cartRepo.GetCartWithItemsAsync(cart.Id);
    Console.WriteLine($"Cart details: {loadedCart.Items.Count} items.");
    foreach (var item in loadedCart.Items)
    {
        Console.WriteLine($"- Product: {item.Product.Name}, Quantity: {item.Quantity}");
    }


    Console.WriteLine("Checking out...");
    await orderRepo.CheckoutAsync(loadedCart.Id);

    Console.WriteLine("Checkout complete. Order placed successfully!");
}
