using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using releng.Areas.Identity.Data;

namespace releng.Data
{
    public class relengContext : IdentityDbContext//<User>// <--- Добавлено <User>
    {
        public relengContext (DbContextOptions<relengContext> options)
            : base(options)
        {
        }

        //// Добавлено, но не факт, что что-то нужное...
        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);
        //}

        public DbSet<User> User { get; set; } = default!;
        public DbSet<releng.Models.Order> Order { get; set; } = default!;
        public DbSet<releng.Models.Product> Product { get; set; } = default!;
        public DbSet<releng.Models.OrderStatus> OrderStatus { get; set; } = default!;
        public DbSet<releng.Models.Role> Role { get; set; } = default!;
        public DbSet<releng.Models.Category> Category { get; set; } = default!;
        public DbSet<releng.Models.RecipientAddress> RecipientAddress { get; set; } = default!;
        public DbSet<releng.Models.ProductStatus> ProductStatus { get; set; } = default!;
        public DbSet<releng.Models.SecondaryImg> SecondaryImg { get; set; } = default!;
        public DbSet<releng.Models.OrderDetails> OrderDetails { get; set; } = default!;
        public DbSet<releng.Models.Client> Client { get; set; } = default!;
        public DbSet<releng.Models.Session> Session { get; set; } = default!;

    }
}
