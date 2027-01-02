using Microsoft.EntityFrameworkCore;
using QuanLy.Models;

namespace QuanLy.Data.Seeders
{
    public static class PetTypeSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            string[] typeNames = ["Dog", "Cat", "Other"];
            foreach (string typeName in typeNames)
            {
                bool exists = await context.PetTypes
                    .AnyAsync(type => type.TypeName == typeName);
                if (!exists)
                    context.PetTypes.Add(new PetType { TypeName = typeName });
            }

            await context.SaveChangesAsync();
        }
    }
}
