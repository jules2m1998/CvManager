using System;

namespace CvManager.Domain.Models;

public class LanguageSkill
{
    public string Language { get; set; } = "French";
    public CefrLevel Level { get; set; } = CefrLevel.C1;
}
public enum CefrLevel { A1, A2, B1, B2, C1, C2 }
