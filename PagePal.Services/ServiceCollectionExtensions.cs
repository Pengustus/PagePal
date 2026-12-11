using Microsoft.Extensions.DependencyInjection;
using PagePal.Services.Books;

namespace PagePal.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the business logic services of the application.
    /// </summary>
    public static IServiceCollection AddPagePalServices(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();

        return services;
    }
}
