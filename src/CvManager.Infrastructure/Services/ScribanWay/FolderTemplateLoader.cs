using Scriban;
using Scriban.Parsing;

namespace CvManager.Infrastructure.Services.ScribanWay;

public class FolderTemplateLoader(string root) : Scriban.Runtime.ITemplateLoader
{
    public string GetPath(TemplateContext context, SourceSpan callerSpan, string templateName)
        => Path.GetFullPath(Path.Combine(root, templateName));

    public string Load(TemplateContext context, SourceSpan callerSpan, string templatePath)
        => File.ReadAllText(GetPath(context, callerSpan, templatePath));

    public ValueTask<string> LoadAsync(TemplateContext context, SourceSpan callerSpan, string templatePath)
        => new(Load(context, callerSpan, templatePath));
}
