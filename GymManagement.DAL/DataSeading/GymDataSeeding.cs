using GymManagement.DAL.DBContext;
using Microsoft.Extensions.Logging;
using Project_MVC__GYM_.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.DAL.DataSeading;

public static class GymDataSeeding
{
    public static List<T> LoadDataFromJsonFile<T>(string FolderPath, string fileName)
    {
        var filePath = Path.Combine(FolderPath, fileName);
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Seed data file not found: {filePath}");

        var data = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };
        options.Converters.Add(new JsonStringEnumConverter());

        return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];

    }

    public static async Task SeedAsync(AppDBContext dbContext, string seedDataFolderPath)
    {
        if (!await dbContext.Plans.AnyAsync())
        {
            var path = Path.Combine(seedDataFolderPath, "plans.json");
            if (!File.Exists(path))
            {
                Console.WriteLine($"Seed file missing: {path}");
                return;
            }

            var plans = LoadDataFromJsonFile<Plan>(seedDataFolderPath, "plans.json");
            await dbContext.Plans.AddRangeAsync(plans);
            await dbContext.SaveChangesAsync();
        }
    }
}
