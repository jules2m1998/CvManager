namespace CvManager.Domain.Models;

public class Skill
{
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";     // catégorie à laquelle le skill appartient (ex: Backend, DevOps)
    public bool IsVisible { get; set; } = true;     // contrôle d'affichage dans les vues/templates
    public SkillLevel Level { get; set; } = SkillLevel.Advanced;
    public int? Years { get; set; }                   // optionnel
}
public enum SkillLevel { Beginner, Intermediate, Advanced, Expert }
