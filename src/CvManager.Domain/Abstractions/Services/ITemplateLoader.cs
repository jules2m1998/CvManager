namespace CvManager.Domain.Abstractions.Services;

public interface ITemplateLoader
{
    string Read(string relativePath);
    string Root { get; }
}
