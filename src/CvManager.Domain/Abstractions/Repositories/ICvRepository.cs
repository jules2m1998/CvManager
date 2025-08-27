using CvManager.Domain.Models;

namespace CvManager.Domain.Abstractions.Repositories;

public interface ICvRepository
{
    Task<Cv> GetActiveCv();
}
