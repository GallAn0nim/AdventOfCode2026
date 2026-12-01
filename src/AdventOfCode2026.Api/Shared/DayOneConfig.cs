using System.ComponentModel.DataAnnotations;

namespace AdventOfCode2026.Api.Shared;

public class DayOneConfig
{
    public const string SectionName = "DayOneConfig";

    [Range(1, int.MaxValue)]
    public int IdsToMultiply { get; init; }
}
