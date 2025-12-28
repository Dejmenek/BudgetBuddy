using Budget.DAL.Models;
using Budget.Shared.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Budget.DAL;

public static class DataSeeder
{
    public static async Task SeedAsync(BudgetContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await roleManager.RoleExistsAsync("Administrator"))
        {
            await roleManager.CreateAsync(new IdentityRole("Administrator"));
        }

        if (await context.Users.AnyAsync())
        {
            return;
        }

        var users = await CreateUsersAsync(userManager, roleManager);
        
        var categoriesByUser = await CreateCategoriesAsync(context, users);
        
        await CreateTransactionsAsync(context, users, categoriesByUser);
        
        await CreateMonthlyBudgetsAsync(context, users, categoriesByUser);
        
        await CreateSavingsTargetsAsync(context, users);
        
        await context.SaveChangesAsync();
    }

    private static async Task<List<ApplicationUser>> CreateUsersAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        var users = new List<ApplicationUser>();

        var adminUser = new ApplicationUser
        {
            UserName = "admin@example.com",
            Email = "admin@example.com",
            EmailConfirmed = true
        };

        var adminResult = await userManager.CreateAsync(adminUser, "Admin123!");
        if (adminResult.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Administrator");
            users.Add(adminUser);
        }
        else
        {
            var errors = string.Join(", ", adminResult.Errors.Select(e => e.Description));
            throw new Exception($"Failed to create admin user: {errors}");
        }

        var testUsers = new[]
        {
            new { Email = "john.doe@example.com", Password = "Test123!" },
            new { Email = "jane.smith@example.com", Password = "Test123!" },
            new { Email = "bob.jones@example.com", Password = "Test123!" }
        };

        foreach (var userData in testUsers)
        {
            var user = new ApplicationUser
            {
                UserName = userData.Email,
                Email = userData.Email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, userData.Password);
            if (result.Succeeded)
            {
                users.Add(user);
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to create user {userData.Email}: {errors}");
            }
        }

        return users;
    }

    private static async Task<Dictionary<string, List<Category>>> CreateCategoriesAsync(
        BudgetContext context, 
        List<ApplicationUser> users)
    {
        var categoriesByUser = new Dictionary<string, List<Category>>();

        var categoryTemplates = new[]
        {
            new { Name = "Salary", Description = "Monthly salary income" },
            new { Name = "Freelance", Description = "Freelance work income" },
            new { Name = "Investment", Description = "Investment returns" },
            new { Name = "Groceries", Description = "Food and household items" },
            new { Name = "Transportation", Description = "Gas, public transport, car maintenance" },
            new { Name = "Utilities", Description = "Electricity, water, internet, phone" },
            new { Name = "Entertainment", Description = "Movies, dining out, hobbies" },
            new { Name = "Housing", Description = "Rent, mortgage, property taxes" },
            new { Name = "Healthcare", Description = "Medical expenses, insurance" },
            new { Name = "Shopping", Description = "Clothing, electronics, miscellaneous" }
        };

        foreach (var user in users)
        {
            var userCategories = new List<Category>();
            
            foreach (var template in categoryTemplates)
            {
                var category = new Category
                {
                    Name = template.Name,
                    Description = template.Description,
                    UserId = user.Id
                };
                
                context.Categories.Add(category);
                userCategories.Add(category);
            }
            
            categoriesByUser[user.Id] = userCategories;
        }

        await context.SaveChangesAsync();
        return categoriesByUser;
    }

    private static async Task CreateTransactionsAsync(
        BudgetContext context,
        List<ApplicationUser> users,
        Dictionary<string, List<Category>> categoriesByUser)
    {
        var random = new Random();
        var now = DateTime.Now;

        foreach (var user in users)
        {
            var categories = categoriesByUser[user.Id];
            var incomeCategories = categories.Where(c => 
                c.Name == "Salary" || c.Name == "Freelance" || c.Name == "Investment").ToList();
            var expenseCategories = categories.Where(c => 
                c.Name != "Salary" && c.Name != "Freelance" && c.Name != "Investment").ToList();

            for (int monthOffset = 0; monthOffset < 3; monthOffset++)
            {
                var monthDate = now.AddMonths(-monthOffset);
                
                if (incomeCategories.Any(c => c.Name == "Salary"))
                {
                    var salaryCategory = incomeCategories.First(c => c.Name == "Salary");
                    context.Transactions.Add(new Transaction
                    {
                        Name = "Monthly Salary",
                        Description = $"Salary payment for {monthDate:MMMM yyyy}",
                        Amount = 3500 + random.Next(-200, 200),
                        Date = new DateTime(monthDate.Year, monthDate.Month, 1),
                        Type = TransactionType.Income,
                        CategoryId = salaryCategory.CategoryId,
                        UserId = user.Id
                    });
                }

                if (random.NextDouble() > 0.5 && incomeCategories.Any(c => c.Name == "Freelance"))
                {
                    var freelanceCategory = incomeCategories.First(c => c.Name == "Freelance");
                    context.Transactions.Add(new Transaction
                    {
                        Name = "Freelance Project",
                        Description = "Completed freelance work",
                        Amount = 500 + random.Next(0, 1500),
                        Date = new DateTime(monthDate.Year, monthDate.Month, random.Next(5, 25)),
                        Type = TransactionType.Income,
                        CategoryId = freelanceCategory.CategoryId,
                        UserId = user.Id
                    });
                }
            }

            for (int monthOffset = 0; monthOffset < 3; monthOffset++)
            {
                var monthDate = now.AddMonths(-monthOffset);
                
                if (expenseCategories.Any(c => c.Name == "Groceries"))
                {
                    var groceriesCategory = expenseCategories.First(c => c.Name == "Groceries");
                    for (int week = 0; week < 4; week++)
                    {
                        context.Transactions.Add(new Transaction
                        {
                            Name = "Grocery Shopping",
                            Description = $"Weekly grocery shopping",
                            Amount = 80 + random.Next(-20, 40),
                            Date = new DateTime(monthDate.Year, monthDate.Month, 1 + week * 7),
                            Type = TransactionType.Expense,
                            CategoryId = groceriesCategory.CategoryId,
                            UserId = user.Id
                        });
                    }
                }

                if (expenseCategories.Any(c => c.Name == "Transportation"))
                {
                    var transportCategory = expenseCategories.First(c => c.Name == "Transportation");
                    for (int i = 0; i < 8; i++)
                    {
                        context.Transactions.Add(new Transaction
                        {
                            Name = random.NextDouble() > 0.5 ? "Gas" : "Public Transport",
                            Description = "Transportation expense",
                            Amount = random.NextDouble() > 0.5 ? 40 + random.Next(-10, 20) : 5 + random.Next(0, 10),
                            Date = new DateTime(monthDate.Year, monthDate.Month, random.Next(1, 28)),
                            Type = TransactionType.Expense,
                            CategoryId = transportCategory.CategoryId,
                            UserId = user.Id
                        });
                    }
                }

                if (expenseCategories.Any(c => c.Name == "Utilities"))
                {
                    var utilitiesCategory = expenseCategories.First(c => c.Name == "Utilities");
                    context.Transactions.Add(new Transaction
                    {
                        Name = "Monthly Utilities",
                        Description = "Electricity, water, internet",
                        Amount = 150 + random.Next(-30, 50),
                        Date = new DateTime(monthDate.Year, monthDate.Month, 15),
                        Type = TransactionType.Expense,
                        CategoryId = utilitiesCategory.CategoryId,
                        UserId = user.Id
                    });
                }

                if (expenseCategories.Any(c => c.Name == "Housing"))
                {
                    var housingCategory = expenseCategories.First(c => c.Name == "Housing");
                    context.Transactions.Add(new Transaction
                    {
                        Name = "Rent/Mortgage",
                        Description = "Monthly housing payment",
                        Amount = 1200 + random.Next(-100, 200),
                        Date = new DateTime(monthDate.Year, monthDate.Month, 1),
                        Type = TransactionType.Expense,
                        CategoryId = housingCategory.CategoryId,
                        UserId = user.Id
                    });
                }

                for (int i = 0; i < random.Next(2, 5); i++)
                {
                    if (expenseCategories.Any(c => c.Name == "Entertainment"))
                    {
                        var entertainmentCategory = expenseCategories.First(c => c.Name == "Entertainment");
                        var entertainmentTypes = new[] { "Movie Tickets", "Restaurant", "Concert", "Hobby Supplies" };
                        context.Transactions.Add(new Transaction
                        {
                            Name = entertainmentTypes[random.Next(entertainmentTypes.Length)],
                            Description = "Entertainment expense",
                            Amount = 30 + random.Next(0, 100),
                            Date = new DateTime(monthDate.Year, monthDate.Month, random.Next(1, 28)),
                            Type = TransactionType.Expense,
                            CategoryId = entertainmentCategory.CategoryId,
                            UserId = user.Id
                        });
                    }
                }

                if (random.NextDouble() > 0.6 && expenseCategories.Any(c => c.Name == "Healthcare"))
                {
                    var healthcareCategory = expenseCategories.First(c => c.Name == "Healthcare");
                    context.Transactions.Add(new Transaction
                    {
                        Name = random.NextDouble() > 0.5 ? "Doctor Visit" : "Pharmacy",
                        Description = "Healthcare expense",
                        Amount = 50 + random.Next(0, 200),
                        Date = new DateTime(monthDate.Year, monthDate.Month, random.Next(1, 28)),
                        Type = TransactionType.Expense,
                        CategoryId = healthcareCategory.CategoryId,
                        UserId = user.Id
                    });
                }

                for (int i = 0; i < random.Next(1, 3); i++)
                {
                    if (expenseCategories.Any(c => c.Name == "Shopping"))
                    {
                        var shoppingCategory = expenseCategories.First(c => c.Name == "Shopping");
                        var shoppingTypes = new[] { "Clothing", "Electronics", "Books", "Home Goods" };
                        context.Transactions.Add(new Transaction
                        {
                            Name = shoppingTypes[random.Next(shoppingTypes.Length)],
                            Description = "Shopping purchase",
                            Amount = 50 + random.Next(0, 300),
                            Date = new DateTime(monthDate.Year, monthDate.Month, random.Next(1, 28)),
                            Type = TransactionType.Expense,
                            CategoryId = shoppingCategory.CategoryId,
                            UserId = user.Id
                        });
                    }
                }
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task CreateMonthlyBudgetsAsync(
        BudgetContext context,
        List<ApplicationUser> users,
        Dictionary<string, List<Category>> categoriesByUser)
    {
        var now = DateTime.Now;

        foreach (var user in users)
        {
            var categories = categoriesByUser[user.Id];
            var expenseCategories = categories.Where(c => 
                c.Name != "Salary" && c.Name != "Freelance" && c.Name != "Investment").ToList();

            for (int monthOffset = 0; monthOffset < 2; monthOffset++)
            {
                var monthDate = now.AddMonths(monthOffset);
                
                foreach (var category in expenseCategories)
                {
                    decimal budgetAmount = category.Name switch
                    {
                        "Groceries" => 350,
                        "Transportation" => 200,
                        "Utilities" => 150,
                        "Entertainment" => 200,
                        "Housing" => 1200,
                        "Healthcare" => 100,
                        "Shopping" => 150,
                        _ => 100
                    };

                    context.MonthlyBudgets.Add(new MonthlyBudget
                    {
                        CategoryId = category.CategoryId,
                        Year = monthDate.Year,
                        Month = monthDate.Month,
                        Amount = budgetAmount,
                        UserId = user.Id
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task CreateSavingsTargetsAsync(
        BudgetContext context,
        List<ApplicationUser> users)
    {
        var now = DateTime.Now;
        var savingsTargets = new[]
        {
            new { Name = "Emergency Fund", Description = "Build emergency fund for unexpected expenses", Amount = 10000m, TargetDate = now.AddMonths(12) },
            new { Name = "Vacation", Description = "Save for summer vacation", Amount = 3000m, TargetDate = now.AddMonths(6) },
            new { Name = "New Car", Description = "Down payment for new car", Amount = 5000m, TargetDate = now.AddMonths(18) },
            new { Name = "Home Renovation", Description = "Kitchen renovation project", Amount = 15000m, TargetDate = now.AddMonths(24) }
        };

        foreach (var user in users)
        {
            var random = new Random(user.Id.GetHashCode());
            var selectedTargets = savingsTargets.OrderBy(x => random.Next()).Take(random.Next(2, 4));

            foreach (var target in selectedTargets)
            {
                context.SavingsTargets.Add(new SavingsTarget
                {
                    Name = target.Name,
                    Description = target.Description,
                    TargetAmount = target.Amount,
                    TargetDate = target.TargetDate,
                    UserId = user.Id
                });
            }
        }

        await context.SaveChangesAsync();
    }
}

