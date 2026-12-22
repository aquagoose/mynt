namespace mynt;

/// <summary>
/// A logical device over a physical <see cref="Adapter"/> which can perform graphics and compute operations.
/// </summary>
public abstract class Device : IDisposable
{
    /// <summary>
    /// Gets if this <see cref="Device"/> is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }

    /// <summary>
    /// Creates a <see cref="CommandList"/>.
    /// </summary>
    /// <returns>The created <see cref="CommandList"/>.</returns>
    public abstract CommandList CreateCommandList();

    /// <summary>
    /// Creates a <see cref="Swapchain"/>.
    /// </summary>
    /// <param name="info">The <see cref="SwapchainInfo"/> describing the swapchain.</param>
    /// <returns>The created <see cref="Swapchain"/>.</returns>
    public abstract Swapchain CreateSwapchain(in SwapchainInfo info);

    /// <summary>
    /// Submits a <see cref="CommandList"/> for execution.
    /// </summary>
    /// <param name="cl">The <see cref="CommandList"/> to execute.</param>
    /// <remarks>This operation is asynchronous and may not execute immediately when this is called.
    /// However, command lists will always be executed in order of submission.</remarks>
    public abstract void ExecuteCommandList(CommandList cl);
    
    /// <summary>
    /// Dispose of this <see cref="Device"/>.
    /// </summary>
    public abstract void Dispose();
}