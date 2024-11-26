using System;

namespace NiDebugger
{
    [Flags]
    public enum KeyModifier
    {
        None = 0,
        Alt = 1,
        Ctrl = 1 << 1,
        Shift = 1 << 2,
    }
}