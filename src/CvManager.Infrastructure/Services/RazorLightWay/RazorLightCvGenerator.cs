using CvManager.Domain.Abstractions.Services;
using CvManager.Domain.Models;

namespace CvManager.Infrastructure.Services.RazorLightWay;

public class RazorLightCvGenerator(ITemplateLoader loader) : ICvGenerator
{
    const string PATTERN = "main.tex.cshtml";

    private readonly Lazy<RazorLight.RazorLightEngine> _engine = new(() =>
        new RazorLight.RazorLightEngineBuilder()
            .UseFileSystemProject(loader.Root)
            .UseMemoryCachingProvider()
            .Build()
    );
    public async Task<IDictionary<string, string>> Generate(Cv cv, string? template = null, CancellationToken cancellationToken = default)
    {
        var templateFiles = Directory.GetFiles(loader.Root, PATTERN, SearchOption.AllDirectories);
        if (!string.IsNullOrWhiteSpace(template))
        {
            templateFiles = [.. templateFiles.Where(f => f.Contains(template, StringComparison.OrdinalIgnoreCase))];
        }

        var engine = _engine.Value;

        var results = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var templatePath in templateFiles)
        {
            try
            {
                var relativePath = Path.GetRelativePath(loader.Root, templatePath);
                var templateKey = relativePath.Replace('\\', '/');

                cancellationToken.ThrowIfCancellationRequested();
                var result = await engine.CompileRenderAsync(templateKey, cv);
                var outputFileName = Path.ChangeExtension(new DirectoryInfo(Path.GetDirectoryName(templatePath) ?? string.Empty).Name, ".tex");

                results[outputFileName] = result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error compiling {templatePath}: {ex.Message}");
                results[templatePath] = $"ERROR: {ex.Message}";
            }
        }

        return results;
    }
}
