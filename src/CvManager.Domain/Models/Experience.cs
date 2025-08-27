namespace CvManager.Domain.Models;

public class Experience
{
    public Company Company { get; set; } = new();
    public string Position { get; set; } = "";
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public Period Period { get; set; } = new();
    public string Location { get; set; } = "";
    public List<string> Responsibilities { get; set; } = [];  // tâches
    public List<string> Achievements { get; set; } = [];      // résultats chiffrés (STAR)
    public List<Tool> Tools { get; set; } = [];          // outils/technos structurés (pour calcul des skills)
}


public enum EmploymentType { FullTime, PartTime, Contract, Internship, Freelance }
