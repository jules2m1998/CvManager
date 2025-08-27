using System;
using CvManager.Domain.Models;

namespace CvManager.Domain.Abstractions.Services;

public interface ICvGenerator
{
    Task<IDictionary<string, string>> Generate(Cv cv, string? template = null, CancellationToken cancellationToken = default);
}
