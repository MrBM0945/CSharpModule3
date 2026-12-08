using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace C_Module3.Variants
{
    [Table("customers")]
    public class Customer
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("name")] public string Name { get; set; } = string.Empty;
        [Column("city")] public string City { get; set; } = string.Empty;

    }

    [Table("products")]
    public class Product
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("name")] public string Name { get; set; } = string.Empty;
        [Column("category")] public string Category { get; set; } = string.Empty;
        [Column("price")] public decimal Price { get; set; }
    }

    [Table("orders")]
    public class Order
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("customer_id")] public int CustomerId { get; set; }
        [Column("order_date")] public DateTime OrderDate { get; set; }

    }

    [Table("order_items")]
    public class OrderItem
    {
        [Key, Column("id")] public int Id { get; set; }
        [Column("order_id")] public int OrderId { get; set; }
        [Column("product_id")] public int ProductId { get; set; }
        [Column("qty")] public int Qty { get; set; }
    }

    public class ShopContext : DbContext
    {
        private readonly string _connStr;
        public ShopContext(string connStr) => _connStr = connStr;

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseNpgsql(_connStr);
    }
}
