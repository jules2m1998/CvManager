using CvManager.Domain.Abstractions.Repositories;
using CvManager.Domain.Abstractions.Services;
using CvManager.Infrastructure.Repositories;
using CvManager.Infrastructure.Services;
using CvManager.Infrastructure.Services.RazorLightWay;
using CvManager.Infrastructure.Services.ScribanWay;
using Microsoft.Extensions.DependencyInjection;

namespace CvManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITemplateLoader>(sp =>
        {
            var cwd = AppContext.BaseDirectory;
            var templatesDir = Path.Combine(cwd, "Templates");
            return new FileSystemTemplateLoader(templatesDir);
        });
        // services.AddSingleton<ICvGenerator, ScribanCvGenerator>();
        services.AddSingleton<ICvGenerator, RazorLightCvGenerator>();
        services.AddSingleton<ICvRepository, CvRepository>();

        return services;
    }
}
