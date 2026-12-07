using Microsoft.Extensions.DependencyInjection;
using TennisScoreBoard.BLL.Services;
using TennisScoreBoard.BLL.Validators;

namespace TennisScoreBoard.BLL.Extensions;

public static class BusinessLogicExtensions
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddSingleton<IMatchValidator, MatchValidator>();
        services.AddSingleton<IMatchService, MatchService>();

        return services;
    }
}
