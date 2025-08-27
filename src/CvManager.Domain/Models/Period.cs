namespace CvManager.Domain.Models;

public class Period
{
    public DateOnly Start { get; set; }
    public DateOnly? End { get; set; }
    public bool IsCurrent => End is null;
}