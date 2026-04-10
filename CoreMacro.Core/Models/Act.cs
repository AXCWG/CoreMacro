using Microsoft.EntityFrameworkCore;

namespace CoreMacro.Core.Models;

public record Act
{
    public ActType ActType { get; set; }
    public ActKeyType ActKeyType { get; set; }
    public uint Key { get; set; }
    public TimeSpan Wait { get; set; }
}

public enum ActType
{
    Press,
    Release,
    Stroke,
    None
}

public enum ActKeyType
{
    Keyboard, 
    Mouse,
    None
}