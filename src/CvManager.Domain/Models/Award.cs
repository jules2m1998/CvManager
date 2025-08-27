using System;

namespace CvManager.Domain.Models;

public class Award
{
    public string Title { get; set; } = "";
    public string Issuer { get; set; } = "";
    public DateOnly Date { get; set; }
    public string Description { get; set; } = "";
}