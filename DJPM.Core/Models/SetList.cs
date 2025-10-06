using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace DJPM.Core.Models;

public sealed class SetList
{
    public const int CurrentSchemaVersion = 1;

    // Schema and identity
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;
    public Guid Id { get; set; } = Guid.NewGuid();

    // Core metadata
    public required string Name { get; set; }
    public string? Description { get; set; }
    public Genre Genre { get; set; } = Genre.Unknown;
    public double? SuggestedAverageBpm { get; set; }

    // Audit
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Ordered tracks
    public ObservableCollection<TrackEntry> Tracks { get; set; } = new();

    // Index helpers
    public HashSet<string> Tags { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // File naming helpers (not persisted)
    [JsonIgnore]
    public string Slug { get; set; } = "";

    [JsonIgnore]
    public TimeSpan TotalDuration => TimeSpan.FromSeconds(Tracks.Sum(t => t.Duration.TotalSeconds));

    [JsonIgnore]
    public int TotalCount => Tracks.Count;
}


