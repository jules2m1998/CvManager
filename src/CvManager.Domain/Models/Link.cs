using System;

namespace CvManager.Domain.Models;

public class Link
{
    public LinkKind Kind { get; set; } = LinkKind.Other;
    public string Label { get; set; } = "";            // affichage (ex: github.com/jules)
    public string Url { get; set; } = "";
}
public enum LinkKind { GitHub, LinkedIn, X, Personal, Email, Other }
