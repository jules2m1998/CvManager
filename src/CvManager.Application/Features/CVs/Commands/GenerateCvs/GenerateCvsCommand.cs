using ErrorOr;
using MediatR;

namespace CvManager.Application.Features.CVs.Commands.GenerateCvs;

public record GenerateCvsCommand(
    string OutDir,
    string? TemplateName = null
) : IRequest<GenerateCvsCommandResult>;

public record GenerateCvsCommandResult(ErrorOr<ICollection<string>> Status);
