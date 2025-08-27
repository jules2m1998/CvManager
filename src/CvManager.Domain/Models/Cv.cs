namespace CvManager.Domain.Models;

public class Cv
{
    public Person Meta { get; set; } = new();
    public string Summary { get; set; } = string.Empty;

    public List<Experience> Experiences { get; set; } = [];
    public List<Project> Projects { get; set; } = [];
    public List<Education> Educations { get; set; } = [];

    public List<Certification> Certifications { get; set; } = [];
    public List<Publication> Publications { get; set; } = [];
    public List<LanguageSkill> Languages { get; set; } = [];
    public List<Award> Awards { get; set; } = [];
    public List<string> Interests { get; set; } = [];

    public IDictionary<string, List<string>> Techmologies => Experiences
        .SelectMany(e => e.Tools)
        .Concat(Projects.SelectMany(p => p.Tools))
        .Where(t => t.IsMastered)
        .GroupBy(t => t.Group)
        .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Type).Select(t => t.Name.Trim()).Distinct().OrderBy(n => n).ToList());

    public ICollection<Project> OrderedProjects => [.. Projects
        .OrderByDescending(p => p.Period.Start)
        .ThenBy(p => p.Company.Name)
    ];
}
