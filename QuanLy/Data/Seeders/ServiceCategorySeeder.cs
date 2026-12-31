
using Microsoft.EntityFrameworkCore;
using QuanLy.Models;

namespace QuanLy.Data.Seeders
{
    public static class ServiceCategorySeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            var categories = new List<ServiceCategory>
            {
                new ServiceCategory
                {
                    CategoryName = "Grooming",
                    Description = "Bathing, drying and haircut"
                },

                new ServiceCategory
                {
                    CategoryName = "Hygiene",
                    Description = "Nail, ear and dental cleaning"
                },

                new ServiceCategory
                {
                    CategoryName = "Healthcare",
                    Description = "Pet health care services"
                },

                new ServiceCategory
                {
                    CategoryName = "Package",
                    Description = "Complete pet grooming packages"
                }
            };

            foreach (var category in categories)
            {
                bool exists = await context.ServiceCategories
                    .AnyAsync(c =>
                        c.CategoryName == category.CategoryName);

                if (!exists)
                {
                    context.ServiceCategories.Add(category);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
