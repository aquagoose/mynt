namespace mynt;

/// <summary>
/// The base instance used to create <see cref="Device"/>s and enumerate <see cref="Adapter"/>s.
/// </summary>
public abstract class Instance : IDisposable
{
    /// <summary>
    /// Gets if this <see cref="Instance"/> is disposed.
    /// </summary>
    public abstract bool IsDisposed { get; protected set; }
    
    /// <summary>
    /// Dispose of this <see cref="Instance"/>.
    /// </summary>
    public abstract void Dispose();

    public static Instance Create(in InstanceInfo info)
    {
        throw new NotImplementedException();
    }
}