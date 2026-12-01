using System.Text.Json.Serialization;

namespace AdventOfCode2026.Api.Info;

[JsonConverter(typeof(JsonStringEnumConverter<PartStatus>))]
public enum PartStatus
{
    Passed,
    Failed,
}
