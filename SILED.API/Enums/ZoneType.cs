using System;

namespace SILED.API.Enums
{
    [Flags]
    public enum ZoneType
    {
        Unspecified = 0,
        LightContainment = 1,
        HeavyContainment = 2,
        Entrance = 4,
        Surface = 8,
        Pocket = 16,
        Other = 32
    }
}