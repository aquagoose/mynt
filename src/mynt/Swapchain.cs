namespace mynt;

/// <summary>
/// A swapchain is created from a <see cref="Surface"/> and contains a chain of <see cref="Texture"/>s that are swapped
/// between each frame.
/// </summary>
public abstract class Swapchain : IDisposable
{
    /// <summary>
    /// Gets if this <see cref="Swapchain"/> is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }

    /// <summary>
    /// Dispose of this <see cref="Swapchain"/>.
    /// </summary>
    public abstract void Dispose();
}