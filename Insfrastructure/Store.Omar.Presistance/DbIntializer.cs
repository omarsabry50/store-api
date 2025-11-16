using Microsoft.EntityFrameworkCore;
using Store.Omar.Domain.Cotracts;
using Store.Omar.Domain.Entities.Products;
using Store.Omar.Presistance.Data.Contexts;
using System.Text.Json;

namespace Store.Omar.Presentation
{

    public class DbIntializer(StoreDbContext _context) : IDbIntializer
    {
        //private readonly StroreDbContext _context;

        //public DbIntializer(StroreDbContext context)
        //{
        //    _context = context;
        //}
        public async Task IntializeAsync()
        {
            if (_context.Database.GetPendingMigrationsAsync().GetAwaiter().GetResult().Any())
            {
                await _context.Database.MigrateAsync();
            }

            if (!_context.ProductBrands.Any())
            {
                //D:\C# projects\Store.Omar\Insfrastructure\Store.Omar.Presistance\Data\DataSeeding\
                var brandData = await File.ReadAllTextAsync(@"..\Insfrastructure\Store.Omar.Presistance\Data\DataSeeding\brands.json");

                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);

                if (brands is not null && brands.Count > 0)
                {
                    await _context.ProductBrands.AddRangeAsync(brands);
                }
            }


            if (!_context.ProductTypes.Any())
            {
                //D:\C# projects\Store.Omar\Insfrastructure\Store.Omar.Presistance\Data\DataSeeding\
                var typesData = await File.ReadAllTextAsync(@"..\Insfrastructure\Store.Omar.Presistance\Data\DataSeeding\types.json");

                var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);

                if (types is not null && types.Count > 0)
                {
                    await _context.ProductTypes.AddRangeAsync(types);
                }
            }

            if (!_context.Products.Any())
            {
                //D:\C# projects\Store.Omar\Insfrastructure\Store.Omar.Presistance\Data\DataSeeding\
                var productsData = await File.ReadAllTextAsync(@"..\Insfrastructure\Store.Omar.Presistance\Data\DataSeeding\products.json");

                var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                if (products is not null && products.Count > 0)
                {
                    await _context.Products.AddRangeAsync(products);
                }
            }


            await _context.SaveChangesAsync();
        }
    }
}
