using System.Text.Json.Serialization;

namespace DJPM.Core.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EnergyLevel
{
    Unknown = 0,
    Low,
    Medium,
    High,
}


