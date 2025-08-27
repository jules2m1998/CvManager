using CvManager.Domain.Abstractions.Repositories;
using CvManager.Domain.Abstractions.Services;
using MediatR;

namespace CvManager.Application.Features.CVs.Commands.GenerateCvs;

public class GenerateCvsCommandHandler(
    ICvGenerator cvGenerator,
    ICvRepository repository,
    ITemplateLoader templateLoader
)
    : IRequestHandler<GenerateCvsCommand, GenerateCvsCommandResult>
{
    public async Task<GenerateCvsCommandResult> Handle(GenerateCvsCommand request, CancellationToken cancellationToken)
    {
        var cv = await repository.GetActiveCv();
        if (cv == null)
        {
            return new GenerateCvsCommandResult(ErrorOr.Error.Failure("CV_NOT_FOUND", "No active CV found."));
        }
        var outDir = request.OutDir;
        var generatedCvs = new List<string>();
        var generated = await cvGenerator.Generate(cv, request.TemplateName, cancellationToken);
        if (Path.IsPathRooted(outDir))
        {
            Directory.CreateDirectory(outDir);
        }
        else
        {
            outDir = Path.Combine(templateLoader.Root, outDir);
            Directory.CreateDirectory(outDir);
        }
        foreach (var (relativePath, content) in generated)
        {
            var fullPath = Path.Combine(outDir, relativePath);
            var dir = Path.GetDirectoryName(fullPath);
            if (dir != null)
            {
                Directory.CreateDirectory(dir);
            }
            var utf8NoBom = new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

            await File.WriteAllTextAsync(fullPath, content, utf8NoBom, cancellationToken);
            generatedCvs.Add(fullPath);
        }
        return new GenerateCvsCommandResult(generatedCvs);
    }
}
