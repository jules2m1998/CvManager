namespace CvManager.Domain.Models;

public class Certification
{
    public string Name { get; set; } = "";
    public string Issuer { get; set; } = "";
    public DateOnly Date { get; set; }
    public string CredentialId { get; set; } = "";
    public string Url { get; set; } = "";
}