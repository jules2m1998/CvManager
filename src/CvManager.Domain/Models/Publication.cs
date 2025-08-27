namespace CvManager.Domain.Models;

public class Publication
{
    public string Title { get; set; } = "";
    public string Venue { get; set; } = "";           // conf/journal
    public DateOnly Date { get; set; }
    public List<string> Authors { get; set; } = [];
    public string Url { get; set; } = "";
}
