using AdventOfCode2026.Api.Human.Services;

namespace AdventOfCode2026.Api.Human;

public static class HumanServiceCollectionExtensions
{
    public static IServiceCollection AddHumanAdvent(this IServiceCollection services)
    {
        services.AddSingleton<DayOneService>();
        services.AddSingleton<DayTwoService>();
        services.AddSingleton<DayThreeService>();
        services.AddSingleton<DayFourService>();
        services.AddSingleton<DayFiveService>();
        services.AddSingleton<DaySixService>();
        services.AddSingleton<DaySevenService>();
        services.AddSingleton<DayEightService>();
        services.AddSingleton<DayNineService>();
        services.AddSingleton<DayTenService>();
        services.AddSingleton<DayElevenService>();
        services.AddSingleton<DayTwelveService>();
        services.AddSingleton<DayThirteenService>();
        services.AddSingleton<DayFourteenService>();
        services.AddSingleton<DayFifteenService>();
        services.AddSingleton<DaySixteenService>();
        services.AddSingleton<DaySeventeenService>();
        services.AddSingleton<DayEighteenService>();
        services.AddSingleton<DayNineteenService>();
        services.AddSingleton<DayTwentyService>();
        services.AddSingleton<DayTwentyOneService>();
        services.AddSingleton<DayTwentyTwoService>();
        services.AddSingleton<DayTwentyThreeService>();
        services.AddSingleton<DayTwentyFourService>();

        return services;
    }
}
