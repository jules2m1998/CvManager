using CvManager.Domain.Abstractions.Services;
using CvManager.Domain.Models;
using Scriban;
using Scriban.Runtime;

namespace CvManager.Infrastructure.Services.ScribanWay;

public class ScribanCvGenerator(Domain.Abstractions.Services.ITemplateLoader loader) : ICvGenerator
{
    public async Task<IDictionary<string, string>> Generate(Cv cv, string? template = null, CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var directories = Directory.EnumerateFiles(loader.Root, "main.tex.sbn", SearchOption.AllDirectories);
        if (!string.IsNullOrWhiteSpace(template))
        {
            directories = directories.Where(d => d.Contains(template, StringComparison.OrdinalIgnoreCase));
        }
        foreach (var item in directories)
        {
            var source = File.ReadAllText(item);
            var tpl = Template.Parse(source);
            var dir = Path.GetDirectoryName(item);
            if (tpl.HasErrors)
            {
                var errors = string.Join(Environment.NewLine, tpl.Messages.Select(m => m.ToString()));
                throw new InvalidOperationException($"Erreur lors du parsing du template {item}:{Environment.NewLine}{errors}");
            }
            var context = new TemplateContext
            {
                EnableRelaxedMemberAccess = true,
                TemplateLoader = new FolderTemplateLoader(dir ?? string.Empty)
            };

            var globals = new ScriptObject();

            globals.Import(typeof(Scriban.Functions.ArrayFunctions));
            globals.Import(typeof(Scriban.Functions.StringFunctions));
            globals["model"] = cv;
            context.PushGlobal(globals);

            var rendered = await tpl.RenderAsync(context);
            var templateName = Path.ChangeExtension(new DirectoryInfo(dir ?? string.Empty).Name, ".tex");

            result[templateName] = rendered;
        }
        return result;
    }
}
