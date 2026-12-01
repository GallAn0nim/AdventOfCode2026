namespace AdventOfCode2026.Api.Ai;

public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddAiAdvent(this IServiceCollection services)
    {
        var puzzleTypes = typeof(IAiPuzzle).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(IAiPuzzle)));

        foreach (var puzzleType in puzzleTypes)
            services.AddSingleton(typeof(IAiPuzzle), puzzleType);

        return services.AddSingleton<AiPuzzleRunner>();
    }
}
