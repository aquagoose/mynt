namespace mynt;

/// <summary>
/// Records, saves, and executes commands.
/// </summary>
public abstract class CommandList : IDisposable
{
    /// <summary>
    /// Gets if this <see cref="CommandList"/> is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }

    /// <summary>
    /// Resets the command list.
    /// </summary>
    public abstract void Reset();

    /// <summary>
    /// Begins the command list recording.
    /// </summary>
    /// <param name="reusable">If <see langword="true"/>, the command list will be reusable and can be executed many times.
    /// As a minor optimization, command lists are not reusable by default, and only be executed once before you must
    /// call <see cref="Begin"/> again.</param>
    public abstract void Begin(bool reusable = false);

    /// <summary>
    /// Ends the command list recording. Commands cannot be submitted once ended.
    /// </summary>
    public abstract void End();

    /// <summary>
    /// Dispose of this <see cref="CommandList"/>.
    /// </summary>
    public abstract void Dispose();
}