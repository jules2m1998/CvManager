using System;

namespace CvManager.Domain.Models;

public class Project
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public Period Period { get; set; } = new();
    public string Summary { get; set; } = "";
    public List<string> Contributions { get; set; } = [];     // bullets
    public List<Tool> Tools { get; set; } = [];
    public string? Link { get; set; } = null;                // repo/demo
    public Company Company { get; set; } = new();    // entreprises liées au projet
    public ProjectType Type { get; set; } = ProjectType.Company;

    public IDictionary<ToolType, List<string>> ToolsByType =>
        Tools.GroupBy(t => t.Type)
            .ToDictionary(g => g.Key, g => g.OrderBy(t => t.Name)
            .Select(t => t.Name)
            .Distinct()
            .ToList());
}

public enum ProjectType
{
    Personal,
    Company,
    CompanyClient,
    OpenSource,
    Other
}