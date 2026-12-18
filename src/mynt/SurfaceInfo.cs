namespace mynt;

public record struct SurfaceInfo
{
    public SurfaceType Type;

    public nint Display;

    public nint Window;

    public SurfaceInfo(SurfaceType type, nint display, nint window)
    {
        Type = type;
        Display = display;
        Window = window;
    }
}