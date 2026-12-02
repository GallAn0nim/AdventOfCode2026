using System.ComponentModel.DataAnnotations;

namespace AdventOfCode2026.Api.Shared;

public class DayTwoConfig
{
    public const string SectionName = "DayTwoConfig";

    [Required]
    [MinLength(1)]
    public string Colors { get; init; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string ColorOrder { get; init; } = string.Empty;
}
