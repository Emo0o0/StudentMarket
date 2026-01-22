using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;
using System;
using System.Collections.Generic;

namespace StudentMarket.Tests
{
    public static class DbUtils
    {
        public static ApplicationDbContext GetInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .EnableSensitiveDataLogging()
                .Options;

            var context = new ApplicationDbContext(options);

            context.Database.EnsureCreated();

            if (!context.Items.Any())
            {
                var category = new Category { Id = 1, Name = "Textbooks", Items = new List<Item>() };
                var seller = new ApplicationUser
                {
                    Id = "user1",
                    UserName = "seller@test.com",
                    Email = "seller@test.com",
                    FullName = "Test Seller",
                    Faculty = new Faculty { Id = 1, Name = "Test Faculty" }
                };

                context.Categories.Add(category);
                context.Users.Add(seller);

                context.SaveChanges();

                context.Items.AddRange(
                    new Item
                    {
                        Id = 1,
                        Title = "Laptop",
                        Description = "Old Dell",
                        Price = 500,
                        SellerId = "user1",
                        CategoryId = 1,
                        CreatedOn = DateTime.UtcNow
                    },
                    new Item
                    {
                        Id = 2,
                        Title = "Book",
                        Description = "C# Guide",
                        Price = 50,
                        SellerId = "user1",
                        CategoryId = 1,
                        CreatedOn = DateTime.UtcNow
                    }
                );

                context.SaveChanges();
            }

            return context;
        }
    }
}