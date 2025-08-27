using System;
using CvManager.Domain.Abstractions.Services;

namespace CvManager.Infrastructure.Services;

public class FileSystemTemplateLoader(string root) : ITemplateLoader
{
    public string Root => root;

    public string Read(string relativePath)
    {
        var full = Path.Combine(root, relativePath);
        if (!File.Exists(full))
            throw new FileNotFoundException($"Template introuvable: {relativePath}", full);
        return File.ReadAllText(full);
    }
}
