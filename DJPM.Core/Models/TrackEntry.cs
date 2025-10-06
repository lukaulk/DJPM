using System.Text.Json.Serialization;

namespace DJPM.Core.Models;

public sealed class TrackEntry
{
    public required string Title { get; set; }
    public required string Artist { get; set; }
    public TimeSpan Duration { get; set; }
    public double? Bpm { get; set; }
    public string? MusicalKey { get; set; } // e.g., Camelot code or key
    public required string FilePath { get; set; }

    // Optional tagging
    public HashSet<string> Tags { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public EnergyLevel Energy { get; set; } = EnergyLevel.Unknown;

    [JsonIgnore]
    public string Display => string.IsNullOrWhiteSpace(Artist) ? Title : $"{Artist} - {Title}";
}


