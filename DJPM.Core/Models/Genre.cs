using System.Text.Json.Serialization;

namespace DJPM.Core.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Genre
{
    Unknown = 0,
    AfroHouse,
    Amapiano,
    Trap,
    House,
    Techno,
    HipHop,
    Pop,
}


