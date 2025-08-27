namespace CvManager.Domain.Models;

public class Person
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Title { get; set; } = "";            // ex: Senior .NET Engineer
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Location { get; set; } = "";         // ex: Mauritius (Remote)
    public string Website { get; set; } = "";
    public string PhotoPath { get; set; } = "";        // optionnel pour certains templates
    public List<Link> Links { get; set; } = [];
    public string Description { get; set; } = "";      // tagline si besoin

    public string FullName => $"{FirstName} {LastName}";
}
