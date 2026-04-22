using Microsoft.EntityFrameworkCore;
using OnlineStoreManagementSystem.Models;

namespace OnlineStoreManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using StoreDbContext dbcontext = new();
            #region Added
            //var customer1 = new Customer()
            //{
            //    Name = "John Doe"
            //};
            //dbcontext.Customers.Add(customer1);
            //dbcontext.SaveChanges();

            //var order1 = new Order()
            //{
            //    CustomerId = 1,
            //    OrderDate = DateTime.Now.AddDays(-3),
            //    OrderItems = new List<OrderItem>()
            //    {
            //        new OrderItem(){ProductId=1,Quantity=2,UnitPrice=100},
            //        new OrderItem(){ProductId=2,Quantity=1,UnitPrice=50},
            //        new OrderItem(){ProductId=3,Quantity=5,UnitPrice=40}
            //    }
            //};
            //dbcontext.Orders.Add(order1);
            //dbcontext.SaveChanges();
            #endregion
            #region Eager Loading
            //var result = dbcontext.Orders.Include(o => o.Customer)
            //    .Include(o => o.OrderItems)
            //    .ThenInclude(oi => oi.Product)
            //    .ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Order Id: {item.Id}, Customer: {item.Customer.Name}, Order Date: {item.OrderDate}");
            //    foreach (var orderItem in item.OrderItems)
            //    {
            //        Console.WriteLine($"\tProduct: {orderItem.Product.Name}, Quantity: {orderItem.Quantity}, Unit Price: {orderItem.UnitPrice}");
            //    }

            //}
            #endregion
            #region Update
            //var item = dbcontext.OrderItems.FirstOrDefault();
            //if (item!=null)
            //{
            //    Console.WriteLine($"Status Before Update : {dbcontext.Entry(item).State}");
            //    item.Quantity = 10;
            //    Console.WriteLine($"Status After Update : {dbcontext.Entry(item).State}");
            //    dbcontext.SaveChanges();
            //    Console.WriteLine($"Status After SaveChange : {dbcontext.Entry(item).State}");


            //}
            #endregion
            #region Delete
            //var itemToDelete = dbcontext.OrderItems.FirstOrDefault();
            //if (itemToDelete != null)
            //{
            //    Console.WriteLine($"State Before Delete : {dbcontext.Entry(itemToDelete).State}");
            //    dbcontext.OrderItems.Remove(itemToDelete);
            //    Console.WriteLine($"State After Delete : {dbcontext.Entry(itemToDelete).State}");

            //    dbcontext.SaveChanges();
            //    Console.WriteLine($"State After SaveChange : {dbcontext.Entry(itemToDelete).State}");

            //}
            #endregion
            #region 1
            //var specialCategories=dbcontext.Categories
            //    .Include(c=>c.Products.Where(p=>p.Price>50 && p.IsActive))
            //    .ToList();
            //    foreach (var category in specialCategories)
            //    {
            //        Console.WriteLine($"Category: {category.Name}");
            //        foreach (var product in category.Products)
            //        {
            //            Console.WriteLine($"\tProduct: {product.Name}, Price: {product.Price}");
            //        }
            //    }
            #endregion
            #region Explicit Loading
            //var product = dbcontext.Products.FirstOrDefault();
            //if (product!=null)
            //{
            //    dbcontext.Entry(product).Reference(p=>p.Category).Load();
            //    Console.WriteLine($"Product : {product.Name}  ::Category :{product.Category.Name}");
            //}

            #endregion
        }
    }
}
