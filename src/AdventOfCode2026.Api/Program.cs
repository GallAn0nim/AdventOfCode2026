using AdventOfCode2026.Api.Ai;
using AdventOfCode2026.Api.Challenges;
using AdventOfCode2026.Api.Human;
using AdventOfCode2026.Api.Info;
using AdventOfCode2026.Api.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<NotImplementedExceptionHandler>();

builder.Services.AddOptions<BenchmarkOptions>()
    .BindConfiguration(BenchmarkOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<DayOneConfig>()
    .BindConfiguration(DayOneConfig.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<DayTwoConfig>()
    .BindConfiguration(DayTwoConfig.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<PuzzleBenchmark>();
builder.Services.AddSingleton<ChallengeStore>();
builder.Services.AddSingleton<InfoService>();
builder.Services.AddHumanAdvent();
builder.Services.AddAiAdvent();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "AdventOfCode2026 API");
    });
}

app.MapControllers();

app.Run();
