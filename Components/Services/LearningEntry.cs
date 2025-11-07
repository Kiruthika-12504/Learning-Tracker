using BlazorApp3.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlazorApp3.Services
{
    public class LearningService
    {
        private readonly string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Components", "Data");

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Converters = { new DateOnlyJsonConverter() }
        };

        public async Task SaveEntryAsync(LearningEntry entry)
        {
            var filePath = Path.Combine(basePath, $"learning-{entry.Username}.json");

            List<LearningEntry> entries = new();

            if (File.Exists(filePath))
            {
                var json = await File.ReadAllTextAsync(filePath);
                entries = JsonSerializer.Deserialize<List<LearningEntry>>(json, _jsonOptions) ?? new();
            }

            // Prevent duplicate entry for the same date
            var existing = entries.FirstOrDefault(e => e.Date == entry.Date);
            if (existing != null)
            {
                entries.Remove(existing);
            }

            entries.Add(entry);

            var jsonData = JsonSerializer.Serialize(entries, _jsonOptions);

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            await File.WriteAllTextAsync(filePath, jsonData);
        }

        public async Task<List<LearningEntry>> GetEntriesAsync(string username)
        {
            var filePath = Path.Combine(basePath, $"learning-{username}.json");

            if (!File.Exists(filePath))
            {
                return new List<LearningEntry>();
            }

            var json = await File.ReadAllTextAsync(filePath);
            var entries = JsonSerializer.Deserialize<List<LearningEntry>>(json, _jsonOptions) ?? new();
            return entries.OrderByDescending(e => e.Date).ToList();
        }

        public async Task<List<LearningEntry>> GetEntriesForUserAsync(string username)
        {
            var filePath = GetFilePathForUser(username);

            if (!File.Exists(filePath))
                return new List<LearningEntry>();

            var json = await File.ReadAllTextAsync(filePath);
            var entries = JsonSerializer.Deserialize<List<LearningEntry>>(json, _jsonOptions);
            return entries ?? new List<LearningEntry>();
        }

        private string GetFilePathForUser(string username)
        {
            return Path.Combine("Components", "Data", $"learning-{username}.json");
        }
    }

    // Custom JSON converter for DateOnly
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        private const string Format = "yyyy-MM-dd";

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();
            return DateOnly.ParseExact(value!, Format);
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }
}
