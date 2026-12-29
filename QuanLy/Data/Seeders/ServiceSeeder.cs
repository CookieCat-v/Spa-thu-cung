
using Microsoft.EntityFrameworkCore;
using QuanLy.Models;

namespace QuanLy.Data.Seeders
{
    public static class ServiceSeeder
    {

        public static async Task SeedAsync(AppDbContext context)
        {
            var categories = await context.ServiceCategories
                .ToDictionaryAsync(c => c.CategoryName, c => c.CategoryId);

            var services = new List<Service>
    {
        new Service
        {
            ServiceName = "Bath & Dry",
            Description = "Bath and dry pet fur",
            Price = 100000,
            Duration = 45,
            CategoryId = categories["Grooming"],
            IsActive = true
        },

        new Service
        {
            ServiceName = "Haircut",
            Description = "Pet haircut and styling",
            Price = 150000,
            Duration = 60,
            CategoryId = categories["Grooming"],
            IsActive = true
        },

        new Service
        {
            ServiceName = "Nail Trimming",
            Description = "Trim pet nails",
            Price = 50000,
            Duration = 15,
            CategoryId = categories["Hygiene"],
            IsActive = true
        },

        new Service
        {
            ServiceName = "Ear Cleaning",
            Description = "Clean pet ears",
            Price = 50000,
            Duration = 15,
            CategoryId = categories["Hygiene"],
            IsActive = true
        },

        new Service
        {
            ServiceName = "Dental Care",
            Description = "Pet dental cleaning",
            Price = 80000,
            Duration = 20,
            CategoryId = categories["Healthcare"],
            IsActive = true
        },

        new Service
        {
            ServiceName = "Full Grooming",
            Description = "Complete grooming package",
            Price = 300000,
            Duration = 120,
            CategoryId = categories["Package"],
            IsActive = true
        }
    };

            foreach (var service in services)
            {
                bool exists = await context.Services
                    .AnyAsync(s => s.ServiceName == service.ServiceName);

                if (!exists)
                {
                    context.Services.Add(service);
                }
            }

            await context.SaveChangesAsync();
        }

    }
}
