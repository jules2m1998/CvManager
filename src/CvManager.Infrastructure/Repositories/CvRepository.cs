using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using CvManager.Domain.Abstractions.Repositories;
using CvManager.Domain.Models;

namespace CvManager.Infrastructure.Repositories;

public class CvRepository : ICvRepository
{
    public async Task<Cv> GetActiveCv()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "DataSource", "cv.json");
        if (!File.Exists(path))
            throw new FileNotFoundException("CV data source not found.", path);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = false,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        await using var stream = File.OpenRead(path);
        var cv = await JsonSerializer.DeserializeAsync<Cv>(stream, options) ?? throw new InvalidOperationException("Failed to deserialize CV data.");
        return cv;
    }
}
