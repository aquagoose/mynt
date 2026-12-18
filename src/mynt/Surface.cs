namespace mynt;

/// <summary>
/// Represents a window surface that can be used with a <see cref="Swapchain"/>.
/// </summary>
public abstract class Surface : IDisposable
{
    /// <summary>
    /// Gets if this <see cref="Surface"/> is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }

    /// <summary>
    /// This surface's type.
    /// </summary>
    public abstract SurfaceType Type { get; }

    /// <summary>
    /// Dispose of this <see cref="Surface"/>.
    /// </summary>
    public abstract void Dispose();
}