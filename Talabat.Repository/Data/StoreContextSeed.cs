


using System.Text.Json;
using Talabat.Core.Entity;

namespace Talabat.Repository.Data;

public class StoreContextSeed
{
    public static async Task SeedAsync(StoreContext context)
    {
        if (!context.ProductBrands.Any())
        {
            var brandsData = File.ReadAllText("../Talabat.Repository/Data/SeedData/brands.json");
            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
            if (brands?.Count > 0)
            {
            
                foreach (var brand in brands)
                {
                    context.ProductBrands.Add(brand);
                }
                await context.SaveChangesAsync();
            }
       
        }
        if (!context.ProductCategories.Any())
            {
                var categoriesData = File.ReadAllText("../Talabat.Repository/Data/SeedData/categories.json");
                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);
                if (categories?.Count > 0)
                {
                
                    foreach (var category in categories)
                    {
                        context.ProductCategories.Add(category);
                    }
                    await context.SaveChangesAsync();
                }
        
            }
        if (!context.Products.Any())
            {
                var productsData = File.ReadAllText("../Talabat.Repository/Data/SeedData/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                if (products?.Count > 0)
                {
                
                    foreach (var product in products)
                    {
                        context.Products.Add(product);
                    }
                    await context.SaveChangesAsync();
                }
        
            }
    }

}