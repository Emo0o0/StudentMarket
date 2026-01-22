using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Models;

namespace StudentMarket.Data
{
    public class DbInitialiser
    {
        public static async Task Initialise(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Ensure Database Exists
            context.Database.EnsureCreated();

            // 2. Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            // 3. Faculties (Lookups)
            if (!context.Faculties.Any())
            {
                context.Faculties.AddRange(
                    new Faculty { Name = "Computer Science (FMI)" },
                    new Faculty { Name = "Economics" },
                    new Faculty { Name = "Law" },
                    new Faculty { Name = "Engineering" },
                    new Faculty { Name = "Medicine" }
                );
                await context.SaveChangesAsync(); // Save to generate IDs
            }

            // 4. Categories (Lookups)
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Textbooks" },
                    new Category { Name = "Laptops & Tech" },
                    new Category { Name = "Dorm Essentials" },
                    new Category { Name = "Clothing" },
                    new Category { Name = "Notes & Materials" }
                );
                await context.SaveChangesAsync();
            }

            // 5. Tags (Lookups - NEW)
            if (!context.Tags.Any())
            {
                context.Tags.AddRange(
                    new Tag { Name = "New" },
                    new Tag { Name = "Used - Like New" },
                    new Tag { Name = "Used - Good" },
                    new Tag { Name = "Negotiable" },
                    new Tag { Name = "Urgent" },
                    new Tag { Name = "Free" }
                );
                await context.SaveChangesAsync();
            }

            // --- FETCH LOOKUPS FOR USER/ITEM CREATION ---
            // We fetch these from DB to ensure we have the correct real IDs
            var fmi = await context.Faculties.FirstAsync(f => f.Name == "Computer Science (FMI)");
            var econ = await context.Faculties.FirstAsync(f => f.Name == "Economics");
            var law = await context.Faculties.FirstAsync(f => f.Name == "Law");

            var catTech = await context.Categories.FirstAsync(c => c.Name == "Laptops & Tech");
            var catBooks = await context.Categories.FirstAsync(c => c.Name == "Textbooks");
            var catDorm = await context.Categories.FirstAsync(c => c.Name == "Dorm Essentials");

            var tagNew = await context.Tags.FirstAsync(t => t.Name == "New");
            var tagUsed = await context.Tags.FirstAsync(t => t.Name == "Used - Good");
            var tagNego = await context.Tags.FirstAsync(t => t.Name == "Negotiable");

            // 6. Users (Admin + 2 Standard Users)

            // A. Admin User
            var adminEmail = "admin@market.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    FacultyId = fmi.Id
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // B. User 1: Alex (CS Student)
            var user1Email = "alex@market.com";
            if (await userManager.FindByEmailAsync(user1Email) == null)
            {
                var user1 = new ApplicationUser
                {
                    UserName = user1Email,
                    Email = user1Email,
                    FullName = "Alex Johnson",
                    EmailConfirmed = true,
                    FacultyId = fmi.Id
                };
                await userManager.CreateAsync(user1, "User123!"); // Password
                await userManager.AddToRoleAsync(user1, "User");
            }

            // C. User 2: Bella (Economics Student)
            var user2Email = "bella@market.com";
            if (await userManager.FindByEmailAsync(user2Email) == null)
            {
                var user2 = new ApplicationUser
                {
                    UserName = user2Email,
                    Email = user2Email,
                    FullName = "Bella Smith",
                    EmailConfirmed = true,
                    FacultyId = econ.Id
                };
                await userManager.CreateAsync(user2, "User123!");
                await userManager.AddToRoleAsync(user2, "User");
            }

            // Get the User Objects back so we can use their IDs for items
            var alex = await userManager.FindByEmailAsync(user1Email);
            var bella = await userManager.FindByEmailAsync(user2Email);
            var admin = await userManager.FindByEmailAsync(adminEmail);

            // 7. Items (Seeding Products)
            if (!context.Items.Any())
            {
                var items = new List<Item>
                {
                    // Alex's Items
                    new Item
                    {
                        Title = "Gaming Laptop - ASUS ROG",
                        Description = "Bought last year, upgrading to a PC. Great condition.",
                        Price = 1200.00m,
                        SellerId = alex.Id,
                        CategoryId = catTech.Id,
                        CreatedOn = DateTime.UtcNow.AddDays(-5)
                    },
                    new Item
                    {
                        Title = "Introduction to Algorithms (Cormen)",
                        Description = "The 'Bible' of CS. Slightly worn cover but pages are clean.",
                        Price = 45.00m,
                        SellerId = alex.Id,
                        CategoryId = catBooks.Id,
                        CreatedOn = DateTime.UtcNow.AddDays(-2)
                    },

                    // Bella's Items
                    new Item
                    {
                        Title = "Microeconomics Textbook",
                        Description = "Required for 1st year Econ. No highlights.",
                        Price = 30.00m,
                        SellerId = bella.Id,
                        CategoryId = catBooks.Id,
                        CreatedOn = DateTime.UtcNow.AddDays(-10)
                    },
                    new Item
                    {
                        Title = "Desk Lamp",
                        Description = "LED desk lamp, 3 brightness modes. Moving out, must go.",
                        Price = 10.00m,
                        SellerId = bella.Id,
                        CategoryId = catDorm.Id,
                        CreatedOn = DateTime.UtcNow.AddDays(-1)
                    },
                };

                context.Items.AddRange(items);
                await context.SaveChangesAsync(); // Save to generate Item IDs

                // 8. Link Tags to Items (Many-to-Many)
                // We assume the IDs generated are 1, 2, 3, 4, 5 based on insertion order
                var laptop = items[0];
                var algoBook = items[1];
                var econBook = items[2];
                var lamp = items[3];

                context.ItemTags.AddRange(
                    new ItemTag { ItemId = laptop.Id, TagId = tagUsed.Id },
                    new ItemTag { ItemId = laptop.Id, TagId = tagNego.Id },
                    new ItemTag { ItemId = algoBook.Id, TagId = tagUsed.Id },
                    new ItemTag { ItemId = econBook.Id, TagId = tagNew.Id }, // Like new
                    new ItemTag { ItemId = lamp.Id, TagId = tagNego.Id }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}