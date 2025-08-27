namespace CvManager.Domain.Models;

public class Education
{
    public string Institution { get; set; } = "";
    public string Degree { get; set; } = "";          // ex: MSc
    public string FieldOfStudy { get; set; } = "";
    public DateOnly Date { get; set; } = new();
    public string Location { get; set; } = "";
    public string Grade { get; set; } = "";           // GPA / mention (optionnel)
    public string Description { get; set; } = "";
}
