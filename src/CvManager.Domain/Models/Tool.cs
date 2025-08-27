using System;

namespace CvManager.Domain.Models;

public class Tool
{
    public string Name { get; set; } = "";
    public ToolType Type { get; set; } = ToolType.Language;
    public bool IsMastered { get; set; } = true;
    public string Group { get; set; } = string.Empty; // ex: Frontend, Backend, DevOps
}

public enum ToolType { Language, Framework, Library, Tool, Platform, Other }
