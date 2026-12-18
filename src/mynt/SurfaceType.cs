namespace mynt;

/// <summary>
/// Defines supported surface types.
/// </summary>
public enum SurfaceType
{
    /// <summary>
    /// Windows/Win32.
    /// </summary>
    Win32,
    
    /// <summary>
    /// Linux/Wayland
    /// </summary>
    Wayland,
    
    /// <summary>
    /// Linux/X Connection Bus
    /// </summary>
    Xcb,
    
    /// <summary>
    /// Linux/XLib
    /// </summary>
    Xlib,
    
    /// <summary>
    /// MacOS/Cocoa
    /// </summary>
    Cocoa
}