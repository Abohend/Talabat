using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure;

public class DataSeeder
{
    private readonly static DbContext _db;

    public DataSeeder(DbContext db)
    {
        _db = db;
    }

    public static async Task SeedCategoriesAsync()
    {
        var categoriesJson = File.ReadAllText("./DefaultData/categories.json");
        var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesJson);
        await _db.AddRangeAsync(categories);
    }

}
