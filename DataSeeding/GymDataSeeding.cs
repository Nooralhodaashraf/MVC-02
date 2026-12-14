using MVC_02.Context;
using MVC_02.Entites;
using System.Text.Json;

namespace MVC_02.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDBContext dBContext, string SeedPath, CancellationToken ct = default)
        {
            if (!dBContext.Plans.Any())
            {


                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("Plans.json", SeedPath);
                    var trainers = LoadDataFromJsonFile<Trainer>("Trainers.json", SeedPath);
                    var members = LoadDataFromJsonFile<Member>("Members.json", SeedPath);
                    var memberships = LoadDataFromJsonFile<Membership>("Memberships.json", SeedPath);
                    dBContext.Plans.AddRange(plans);
                    dBContext.Trainers.AddRange(trainers);
                    dBContext.Members.AddRange(members);
                    dBContext.Memberships.AddRange(memberships);
                    await dBContext.SaveChangesAsync(ct);


                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Seeding Fail: {ex.Message}");
                }
            }
        }

        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName,string FolderPath)
        {
            var filePath = Path.Combine(FolderPath, fileName);
            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seeding Fail");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
