namespace mynt;

public record struct SwapchainInfo
{
    /// <summary>
    /// The <see cref="mynt.Surface"/> to attach the swapchain to.
    /// </summary>
    public Surface Surface;

    /// <summary>
    /// The size in pixels.
    /// </summary>
    public Size2D Size;
    
    /// <summary>
    /// The pixel format of the swapchain's textures.
    /// </summary>
    public Format Format;

    /// <summary>
    /// The <see cref="mynt.PresentMode"/> to use.
    /// </summary>
    public PresentMode PresentMode;

    /// <summary>
    /// The number of buffers the buffer should contain.
    /// </summary>
    /// <remarks>This value is merely a hint, the current backend may override this value.</remarks>
    public uint NumBuffers;
}